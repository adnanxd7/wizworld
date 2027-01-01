// The look of the game: one flat-colour material with procedural detail, and the light it reads.
// Colours are treated as final screen colours on purpose, so the palette stays exact.
import * as THREE from '../vendor/three.module.js';
THREE.ColorManagement.enabled = false;

export const KIND = { FLAT: 0, ROCK: 1, SAND: 2, PLASTER: 3, PAVE: 4, WOOD: 5, METAL: 6, LEAF: 7, CLOTH: 8, WATER: 9, SKIN: 10, SIGN: 11, GLOW: 12, MESH: 13, LIVE: 14, HUMAN: 15 };
export const MAX_LIGHTS = 8;

// Flow map: which way the water runs in the pool, painted once into a small texture.
function flowMap() {
  const n = 64, d = new Uint8Array(n * n * 4);
  for (let j = 0; j < n; j++) for (let i = 0; i < n; i++) {
    const x = i / (n - 1) * 2 - 1, y = j / (n - 1) * 2 - 1;
    // swirl around the middle, pushed away from the pipe mouth at (0, -0.75)
    const r = Math.hypot(x, y) + .001, px = x, py = y + .75, pr = px * px + py * py + .08;
    let fx = -y / r * .45 * r + px / pr * .22, fy = x / r * .45 * r + py / pr * .22;
    const l = Math.max(1, Math.hypot(fx, fy)); fx /= l; fy /= l;
    const k = (j * n + i) * 4; d[k] = fx * 127 + 128; d[k + 1] = fy * 127 + 128; d[k + 2] = 0; d[k + 3] = 255;
  }
  const t = new THREE.DataTexture(d, n, n); t.minFilter = t.magFilter = THREE.LinearFilter; t.needsUpdate = true; return t;
}

const lights = Array.from({ length: MAX_LIGHTS }, () => new THREE.Vector4(0, -999, 0, 1));
export const U = {
  uTime: { value: 0 }, uPass: { value: 0 }, uClipY: { value: -9999 }, uCam: { value: new THREE.Vector3() },
  uSunDir: { value: new THREE.Vector3(-.6, .75, .45).normalize() }, uSun: { value: new THREE.Color() }, uShade: { value: new THREE.Color() }, uRim: { value: new THREE.Color() },
  uSkyTop: { value: new THREE.Color() }, uSkyLow: { value: new THREE.Color() }, uCloud: { value: new THREE.Color() }, uFog: { value: new THREE.Color() }, uFogFar: { value: new THREE.Color() },
  uStars: { value: 0 }, uLamp: { value: 0 }, uLampCol: { value: new THREE.Color(1, .72, .34) }, uLights: { value: lights }, uCore: { value: new THREE.Vector4(0, 0, 0, 0) },
  uShadowMap: { value: null }, uShadowMat: { value: new THREE.Matrix4() }, uShadowTexel: { value: 1 / 2048 }, uShadowSize: { value: 140 }, uTaps: { value: 14 }, uPenW: { value: 1 }, uPix: { value: .001 },
  uReflect: { value: null }, uReflectMat: { value: new THREE.Matrix4() }, uReflectOn: { value: 0 }, uFlow: { value: flowMap() }, uPool: { value: new THREE.Vector4(0, 0, 3, 0) },
};

export const NOISE = /* glsl */`
float h11(float p){p=fract(p*.1031);p*=p+33.33;p*=p+p;return fract(p);}
float h21(vec2 p){vec3 q=fract(vec3(p.xyx)*.1031);q+=dot(q,q.yzx+33.33);return fract((q.x+q.y)*q.z);}
vec2 h22(vec2 p){vec3 q=fract(vec3(p.xyx)*vec3(.1031,.1030,.0973));q+=dot(q,q.yzx+33.33);return fract((q.xx+q.yz)*q.zy);}
float vn(vec2 p){vec2 i=floor(p),f=fract(p);f=f*f*(3.-2.*f);return mix(mix(h21(i),h21(i+vec2(1,0)),f.x),mix(h21(i+vec2(0,1)),h21(i+vec2(1,1)),f.x),f.y);}
float fbm(vec2 p){float a=.5,s=0.;for(int i=0;i<4;i++){s+=a*vn(p);p=p*2.03+17.1;a*=.5;}return s;}`;

export const SKY = /* glsl */`
uniform vec3 uSkyTop,uSkyLow,uCloud,uSunDir,uSun;uniform float uStars;
vec3 sky(vec3 d,float t){
  float h=clamp(d.y,0.,1.);
  vec3 c=mix(uSkyLow,uSkyTop,smoothstep(.0,.42,h));
  // flat white clouds: long shapes, low under-side, one thin drawn edge
  vec2 q=vec2(atan(d.x,-d.z)*3.2+t*.0015,d.y*15.);
  float band=smoothstep(.05,.10,d.y)*smoothstep(.62,.40,d.y);
  float f=vn(q*vec2(1.,.8)+3.)*.62+vn(q*vec2(2.7,2.)+11.)*.27+vn(q*vec2(6.,3.4))*.11-(1.-band)*.5-.68,w=fwidth(f)+1e-5;
  c=mix(c,uCloud,smoothstep(-w*.5,w*.5,f)*(1.-uStars*.75));
  c=mix(c,vec3(.30,.27,.33),smoothstep(w*1.1,w*.35,abs(f))*.75*(1.-uStars*.6)*step(w,.2));
  float s=dot(d,uSunDir),sw=fwidth(s);c=mix(c,uSun*1.35,smoothstep(.9986-sw,.9986+sw,s)*(1.-uStars));
  if(uStars>.01&&d.y>.02){vec2 g=vec2(atan(d.x,d.z)*60.,asin(d.y)*60.);vec2 id=floor(g);vec2 r=h22(id);float v=step(.93,h21(id+7.))*smoothstep(.13,.04,length(fract(g)-.2-r*.6));c+=v*uStars*(.5+.5*sin(t*2.+r.x*40.));}
  return c;}`;

const VERT = /* glsl */`
#include <skinning_pars_vertex>
attribute vec3 aCol;attribute vec2 aX; // aX: line id, sway in the wind
uniform float uTime;
varying vec3 vW,vN,vC,vVN;varying vec2 vUv;varying float vId;
void main(){
  vec3 transformed=position,objectNormal=normal;
  #ifdef USE_SKINNING
  mat4 bX=getBoneMatrix(skinIndex.x),bY=getBoneMatrix(skinIndex.y),bZ=getBoneMatrix(skinIndex.z),bW=getBoneMatrix(skinIndex.w);
  mat4 sm=bindMatrixInverse*(skinWeight.x*bX+skinWeight.y*bY+skinWeight.z*bZ+skinWeight.w*bW)*bindMatrix;
  transformed=(sm*vec4(position,1.)).xyz;objectNormal=mat3(sm)*normal;
  #endif
  mat4 M=modelMatrix;
  #ifdef USE_INSTANCING
  M=modelMatrix*instanceMatrix;
  #endif
  vec4 w=M*vec4(transformed,1.);
  float s=aX.y;if(s>0.){float t=uTime*2.2+w.x*.55+w.z*.4;w.xyz+=s*vec3(sin(t)*.7+sin(t*2.3)*.25,cos(t*1.3)*.25,cos(t*.9)*.7);}
  vW=w.xyz;vN=normalize(mat3(M)*objectNormal);vVN=mat3(viewMatrix)*vN;
  vC=aCol;
  #ifdef USE_INSTANCING_COLOR
  vC*=instanceColor;
  #endif
  vUv=uv;vId=aX.x;gl_Position=projectionMatrix*viewMatrix*w;
}`;

const FRAG = /* glsl */`
precision highp float;precision highp int;
layout(location=0) out vec4 o0;layout(location=1) out vec4 o1;
in vec3 vW,vN,vC,vVN;in vec2 vUv;in float vId;
uniform int uPass,uTaps;uniform float uTime,uClipY,uLamp,uShadowTexel,uShadowSize,uReflectOn;uniform vec3 uCam,uShade,uRim,uLampCol;
uniform vec4 uCore;uniform vec4 uLights[${MAX_LIGHTS}];uniform sampler2D uShadowMap,uReflect,uFlow;uniform mat4 uShadowMat,uReflectMat;uniform vec4 uPool;
uniform sampler2D map;
${NOISE}${SKY}
// One drawn line where d crosses 0. It keeps a steady width on screen, like a pen, and fades when lines would crowd.
uniform float uPenW,uPix;
// The size of one screen pixel on level ground, worked out from distance and angle. Steadier than fwidth, so lines on the floor do not blink.
vec2 foot(vec3 V,float dist){vec2 h=normalize(V.xz+1e-4);return dist*uPix*(abs(vec2(h.y,h.x))+abs(h)/max(abs(V.y),.05));}
float pen(float d,float fw,float w){float k=w*uPenW;return (1.-smoothstep(max(k*.5-.35,0.)*fw,(k*.5+.55)*fw,abs(d)))*min(1.,k*1.1)*smoothstep(.16,.05,fw);}
float ign(vec2 p){return fract(52.9829189*fract(dot(p,vec2(.06711056,.00583715))));}
// Shadows: one flat tone with one clean edge, like a brush shape. The map is smoothed first, so the edge has no steps.
float shadow(vec3 w,vec3 n){
  float nl=dot(n,uSunDir);vec4 q=uShadowMat*vec4(w+n*uShadowTexel*uShadowSize*(1.9+2.6*(1.-clamp(nl,0.,1.))),1.);vec3 p=q.xyz/q.w*.5+.5;
  vec2 e=min(p.xy,1.-p.xy);if(min(e.x,e.y)<.004||p.z>1.)return 1.;p.z-=.0002;
  vec2 t=p.xy/uShadowTexel-.5,f=fract(t);t=floor(t);float s=0.,k=0.;
  for(int y=-1;y<=2;y++)for(int x=-1;x<=2;x++){vec2 o=vec2(x,y),g=max(vec2(0),1.9-abs(o-f));float a=g.x*g.y;s+=a*step(p.z,texture(uShadowMap,(t+o+.5)*uShadowTexel).r);k+=a;}
  return step(.5,s/k);}
// Small pebbles, drawn as thin rings close by and as dots further away.
float pebbles(vec2 p,float cell,float many,float r0,vec2 ft){vec2 c=p/cell,id=floor(c),r=h22(id+3.);float dt=length((fract(c)-.2-r*.6)*vec2(1.,1.25+r.x*.5)*cell),R=r0*(.45+r.y),fw=max((ft.x+ft.y)*.6,1e-4);
  float ring=1.-smoothstep(fw*.4,fw*1.1,abs(dt-R)),dot_=1.-smoothstep(max(R,fw*.5),max(R,fw*.5)+fw*.6,dt);return step(h21(id+7.),many)*mix(ring,dot_,smoothstep(.28,.5,fw/R))*smoothstep(.40,.22,fw);}
float caustic(vec2 p,float t){mat2 m=mat2(1.6,1.2,-1.2,1.6);float c=1.;p*=.9;for(int i=0;i<3;i++){p=m*p*.72+vec2(sin(p.y*1.7+t),cos(p.x*1.6-t*1.1))*.55;c=min(c,abs(length(fract(p)-.5)-.33));}return smoothstep(.10,.01,c);}
void main(){
  vec2 du=fwidth(vUv);vec3 dw=fwidth(vW);
  #if KIND==7
    { // alpha masking: a leaf spray cut out of a plain card
      vec2 p=vUv*2.-1.;float cut=1.;for(int i=0;i<7;i++){float k=float(i);vec2 r=h22(vec2(k,floor(vId*97.)))*1.5-.75;float a=k*2.4+vId*9.;vec2 q=p-r*.85;q=mat2(cos(a),-sin(a),sin(a),cos(a))*q;cut=min(cut,length(q*vec2(1.,2.4))-.34);}
      if(cut>0.)discard;}
  #endif
  #if KIND==13
    {vec2 g=fract(vec2(vUv.x+vUv.y,vUv.x-vUv.y)*5.);if(min(min(g.x,g.y),min(1.-g.x,1.-g.y))>.09)discard;}
  #endif
  #if KIND==11
    vec4 tx=texture(map,vUv,-.8);if(tx.a<.5)discard;tx.rgb/=tx.a;
  #endif
  if(uPass==1){o0=vec4(0);o1=vec4(0);return;}
  if(vW.y<uClipY)discard;
  vec3 n=normalize(vN);if(!gl_FrontFacing)n=-n;vec3 ng=n,V=normalize(uCam-vW);
  vec3 alb=vC,emi=vec3(0);float ink=1.,ln=0.,sss=0.,spec=0.,rough=1.,dist=length(uCam-vW);
  float region=0.;
  #if KIND==1
    // sandstone: waving bands of colour, each with a drawn edge (the edge pass finds it through region)
    {float bs=max(vUv.x,.2);vec2 q=vW.xz/bs;float v=vW.y/bs+(vn(q*.23+vId*40.)-.5)*1.5+(vn(q*.9+7.)-.5)*.34+(vn(q*3.1)-.5)*.10;float fw=fwidth(v);
      float r=floor(v),k=h11(r+vId*90.),fv=fract(v),cut_=.28+.5*h11(r+5.),b=step(cut_+(vn(q*.55+r*7.3)-.5)*1.1,fv),t=h11(r*2.+b+31.*vId);
      vec3 pale=mix(alb,vec3(.95,.76,.66),.62),deep=alb*vec3(.88,.76,.80);vec3 cc=t<.20?pale:(t>.66?deep:alb);if(b>.5&&k>.4)cc=alb;if(vUv.y>.5){cc=alb;}
      float far_=smoothstep(.16,.34,fw);alb=mix(cc,alb,far_);region=far_<.5&&vUv.y<.5?mod(r*2.+b,4.)*.1:0.;
      vec2 sp=abs(n.y)>.72?vW.xz:vec2(abs(n.x)>abs(n.z)?vW.z:vW.x,vW.y);ln=pebbles(sp,.55*bs+.4,.34,.05+.018*bs,vec2(dist*uPix*1.3));}
  #elif KIND==2
    // sand: one flat colour with a few pebbles
    {float slope=step(n.y,.66);alb=mix(alb,vec3(.80,.47,.43),slope);region=slope*.1;vec2 ft=foot(V,dist);ln=max(pebbles(vW.xz,1.7,.55,.075,ft),pebbles(vW.xz+31.,4.3,.5,.15,ft));}
  #elif KIND==3
    // plaster: flat, with a few hairline cracks and holes
    vec2 p=abs(n.y)>.7?vW.xz:vUv;vec2 fp=abs(n.y)>.7?dw.xz:du;
    float cr=p.x*.31+(vn(p*1.7+vId*9.)-.5)*.22+vId*5.;float cy=vn(vec2(floor(cr)*7.3,p.y*.45+vId*3.));
    ln=.8*pen(fract(cr)-.5,fp.x*.31+fp.y*.1,.8)*step(.74,cy);
    vec2 c=p*1.1,id=floor(c),r=h22(id+vId*13.);float dd=length((fract(c)-r*.8-.1)*vec2(1.,1.4));ln=max(ln,.8*step(.86,h21(id+vId))*(1.-smoothstep(.018,.03,dd))*smoothstep(30.,12.,dist));
  #elif KIND==4
    // flagstones: thin joints on one flat tone
    vec2 p=vW.xz;float wob=(vn(p*.6)-.5)*.16;float v=p.y*.62+wob,r=floor(v),w0=.36+.2*h11(r);float u=p.x*w0+h11(r+9.)*7.+wob,c=floor(u);float t=h21(vec2(c,r));
    alb*=t>.86?.955:1.;if(abs(n.y)>.7)dw.xz=foot(V,dist);
    ln=max(.9*pen(fract(v)-.03,dw.z*.7+dw.x*.05,.8)*step(.18,vn(vec2(p.x*.4,r*3.))),.9*pen(fract(u)-.03,dw.x*w0+dw.z*.05,.8)*step(.14,t));ln*=smoothstep(60.,24.,dist);
  #elif KIND==5
    vec2 p=vUv;float v=p.y*3.2,r=floor(v);ln=.6*pen(fract(v)-.5,du.y*3.2,.7)*step(.45,vn(vec2(p.x*.9+vId*20.,r*3.)));
  #elif KIND==6
    // metal: a painted roughness map decides where the highlight is clean and where it breaks up
    rough=1.;
  #elif KIND==7
    n=normalize(mix(n,vec3(0,1,0),.35));
  #elif KIND==8
    {ln=.5*pen(fract(vUv.x*1.1+vn(vUv*1.4)*.2)-.5,du.x*1.1+.0001,.6)*step(.55,vn(vUv*vec2(1.,.8)+vId*9.));}
  #elif KIND==11
    alb=tx.rgb*vC;ink=0.;
  #elif KIND==12
    emi=vC*uLamp*1.6;alb=mix(vec3(.30,.27,.40),vC,uLamp);ink=.8;
  #elif KIND==14
    emi=vC*(1.04+.45*uLamp);alb=vec3(0.);ink=.8;
  #endif
  if(vId>.995)ink=0.;
  #if KIND==7
  ink*=smoothstep(46.,16.,dist);
  #elif KIND==13
  ink=0.;
  #endif
  #if KIND==9
  {
    // water: flow map moves the ripples, caustics on the pool floor, planar reflection on top, Fresnel between them
    vec2 lp=(vW.xz-uPool.xy)/uPool.z;vec2 fl=(texture(uFlow,lp*.5+.5).rg*2.-1.)*.8;float t=uTime*.45,f0=fract(t),f1=fract(t+.5),m=abs(f0*2.-1.);
    vec2 a=vW.xz*2.2-fl*f0*1.6,b=vW.xz*2.2-fl*f1*1.6+3.7;float e=.06;
    float ha=vn(a*1.4),hb=vn(b*1.4);vec2 ga=vec2(vn((a+vec2(e,0))*1.4)-ha,vn((a+vec2(0,e))*1.4)-ha),gb=vec2(vn((b+vec2(e,0))*1.4)-hb,vn((b+vec2(0,e))*1.4)-hb);
    vec2 g=mix(ga,gb,m)/e;n=normalize(vec3(-g.x*.13,1.,-g.y*.13));
    vec2 bp=vW.xz-V.xz/max(V.y,.25)*.45;float sh=shadow(vW,vec3(0,1,0));
    vec3 deep=mix(vec3(.20,.50,.58),vec3(.36,.68,.68),smoothstep(1.,.45,length(lp)))*mix(uShade,uSun,sh);
    deep+=caustic(bp*1.1,uTime*.6)*vec3(.34,.34,.24)*(.25+.75*sh)*(1.-uStars*.7);
    float fr=.10+.85*pow(1.-max(dot(n,V),0.),3.);vec3 rd=reflect(-V,n);rd.y=abs(rd.y);vec3 rf=sky(rd,uTime);
    if(uReflectOn>.5){vec4 q=uReflectMat*vec4(vW,1.);vec4 rt=texture(uReflect,q.xy/q.w+n.xz*.05);rf=mix(rf,rt.rgb,rt.a);}
    vec3 col=mix(deep,rf,clamp(fr,0.,.9));float fo=mix(ha,hb,m);col=mix(col,vec3(1.,.97,.9)*mix(uShade,uSun,sh),.75*step(.80,fo+smoothstep(.86,1.02,length(lp))*.34));
    o0=vec4(col,1.);vec2 oe=normalize(mat3(viewMatrix)*vec3(0,1,0)).xy*.5+.5;o1=vec4(oe,vId,1.);return;
  }
  #endif
  float nl=dot(n,uSunDir),wrap=step(.035,nl);
  float sh=uPass==0?shadow(vW,ng):1.;float lit=wrap*sh;
  vec3 col=alb*mix(uShade,uSun,lit);
  #ifndef EVEN

  #if KIND!=14
  region+=lit*.5;
  #endif
  #endif
  for(int i=0;i<${MAX_LIGHTS};i++){vec3 L=uLights[i].xyz-vW;float d=length(L),a=clamp(1.-d/uLights[i].w,0.,1.);if(a>0.){float q=a*a*(.35+.65*smoothstep(-.1,.3,dot(n,L/d)));col+=alb*uLampCol*uLamp*(smoothstep(.03,.045,q)*.22+smoothstep(.17,.19,q)*.34+q*.5);}}
  if(uCore.w>0.){vec3 L=uCore.xyz-vW;float d=length(L),a=clamp(1.-d/13.,0.,1.),q=a*a*(.3+.7*smoothstep(-.15,.3,dot(n,L/d)));col+=alb*vec3(.42,1.,.92)*uCore.w*(smoothstep(.10,.115,q)*.12+smoothstep(.27,.29,q)*.16+q*.22);}
  col=mix(col,mix(vec3(.16,.09,.11),col*.45,.3),clamp(ln,0.,1.)*mix(.9,.45,smoothstep(20.,160.,dist)));
  col+=emi;
  o0=vec4(col,uPass==2?1.:ink);
  vec3 vn_=normalize(vVN)*(gl_FrontFacing?1.:-1.);vec2 oe=vn_.xy/(abs(vn_.x)+abs(vn_.y)+abs(vn_.z));if(vn_.z<0.)oe=(1.-abs(oe.yx))*vec2(oe.x>=0.?1.:-1.,oe.y>=0.?1.:-1.);
  o1=vec4(oe*.5+.5,vId,region);
}`;

const cache = new Map();
/** Which of the two looks is on: the drawn one here, or the realistic one that real.js brings. */
export const look = { real: false, hi: true, frag: '', vert: '', times: null };
const wear = (m, kind) => { m.vertexShader = look.real ? look.vert : VERT; m.fragmentShader = look.real ? look.frag : FRAG; m.defines = look.real && look.hi ? { KIND: kind, HI: 1 } : { KIND: kind }; m.needsUpdate = true; };
export function setLook(real, hi = true) { if (look.real === real && look.hi === hi) return; look.real = real; look.hi = hi; for (const m of cache.values()) wear(m, m.userData.kind); setTime(...now); }
/** The game's one material. `kind` picks its procedural surface. */
export function mat(kind, map = null) {
  const key = map ? map.uuid : kind; if (cache.has(key)) return cache.get(key);
  const m = new THREE.ShaderMaterial({ glslVersion: THREE.GLSL3, vertexShader: VERT, fragmentShader: FRAG, defines: { KIND: kind }, side: [KIND.LEAF, KIND.CLOTH, KIND.SIGN, KIND.MESH, KIND.FLAT, KIND.HUMAN].includes(kind) ? THREE.DoubleSide : THREE.FrontSide });
  m.uniforms = map ? { ...U, map: { value: map } } : U; m.userData.kind = kind; if (look.real) wear(m, kind); cache.set(key, m); return m;
}

// ---- time of day ----
const C = h => new THREE.Color(h);
export const TIMES = {
  day: { sun: C(0xffffff), shade: C(0x8f8292), rim: C(0xffe2b8), top: C(0x86e3e4), low: C(0xc4fbe8), cloud: C(0xfbfaf6), fog: C(0xd0a9c9), far: C(0xcbbbe6), stars: 0, lamp: 0, dir: new THREE.Vector3(.66, .56, .46) },
  sunset: { sun: C(0xffc9a4), shade: C(0x8a6f98), rim: C(0xffc08a), top: C(0xff9fae), low: C(0xffd3a6), cloud: C(0xffb765), fog: C(0xc78fb4), far: C(0xe9a9b8), stars: 0, lamp: .55, dir: new THREE.Vector3(-.80, .36, .36) },
  night: { sun: C(0x8b8cc4), shade: C(0x55508a), rim: C(0x8f9be0), top: C(0x241a55), low: C(0x5c3f8c), cloud: C(0x4d6aa8), fog: C(0x4a4488), far: C(0x5a4a94), stars: 1, lamp: 1, dir: new THREE.Vector3(-.55, .74, .46) },
};
const names = [['uSun', 'sun'], ['uShade', 'shade'], ['uRim', 'rim'], ['uSkyTop', 'top'], ['uSkyLow', 'low'], ['uCloud', 'cloud'], ['uFog', 'fog'], ['uFogFar', 'far']];
let now = ['day', 'day', 0];
export function setTime(a, b = a, k = 0) {
  now = [a, b, k]; const T = look.real ? look.times : TIMES, A = T[a], B = T[b]; if (look.real) { const w = n => (a === n ? 1 - k : 0) + (b === n ? k : 0), d = 1 - Math.min(1, Math.abs(k - .5) * 3.2) ** 1.5, f = a === b ? 1 : 1 - d * .8; U.uBounce.value.set(w('day') * f, w('sunset') * f); U.uExp.value = A.exp + (B.exp - A.exp) * k; } for (const [u, p] of names) U[u].value.copy(A[p]).lerp(B[p], k);
  U.uStars.value = A.stars + (B.stars - A.stars) * k; U.uLamp.value = A.lamp + (B.lamp - A.lamp) * k; U.uSunDir.value.copy(k < .5 ? A.dir : B.dir);
  // The sun never swings: hard shadow edges would crawl over the walls. Sunlight softens into shade, the shadows change places unseen, and it comes back.
  if (a !== b) U.uSun.value.lerp(U.uShade.value, 1 - Math.min(1, Math.abs(k - .5) * 3.2) ** 1.5);
}
setTime('day');
