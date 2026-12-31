// The look of the game: one flat-colour material with procedural detail, and the light it reads.
// Colours are treated as final screen colours on purpose, so the palette stays exact.
import * as THREE from '../vendor/three.module.js';
THREE.ColorManagement.enabled = false;

export const KIND = { FLAT: 0, ROCK: 1, SAND: 2, PLASTER: 3, PAVE: 4, WOOD: 5, METAL: 6, LEAF: 7, CLOTH: 8, WATER: 9, SKIN: 10, SIGN: 11, GLOW: 12, MESH: 13 };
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
  uStars: { value: 0 }, uLamp: { value: 0 }, uLampCol: { value: new THREE.Color(1, .72, .34) }, uLights: { value: lights },
  uShadowMap: { value: null }, uShadowMat: { value: new THREE.Matrix4() }, uShadowTexel: { value: 1 / 2048 }, uShadowSize: { value: 90 }, uTaps: { value: 14 }, uPenW: { value: 1 },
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
  vec3 c=mix(uSkyLow,uSkyTop,smoothstep(.0,.34,h));
  // flat clouds: long shapes with one clean step of tone
  vec2 q=vec2(atan(d.x,-d.z)*2.6+t*.002,d.y*11.);
  float band=smoothstep(.09,.15,d.y)*smoothstep(.42,.22,d.y);
  float f=fbm(q*vec2(1.3,.9))+.16*fbm(q*5.);
  float w=fwidth(f)+.002,m=smoothstep(.66-w,.66+w,f)*band,m2=smoothstep(.75-w,.75+w,f)*band;
  c=mix(c,mix(uCloud,c,.35),m*(1.-uStars));c=mix(c,uCloud,m2*(1.-uStars*.9));
  // sun disc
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
uniform vec4 uLights[${MAX_LIGHTS}];uniform sampler2D uShadowMap,uReflect,uFlow;uniform mat4 uShadowMat,uReflectMat;uniform vec4 uPool;
uniform sampler2D map;
${NOISE}${SKY}
// One drawn line where d crosses 0. It keeps a steady width on screen, like a pen, and fades when lines would crowd.
uniform float uPenW;
float pen(float d,float fw,float w){float k=w*uPenW;return (1.-smoothstep(max(k*.5-.35,0.)*fw,(k*.5+.55)*fw,abs(d)))*min(1.,k*1.1)*smoothstep(.16,.05,fw);}
float ign(vec2 p){return fract(52.9829189*fract(dot(p,vec2(.06711056,.00583715))));}
// Soft directional shadows (PCSS): crisp where things touch, softer the further the shadow falls.
float shadow(vec3 w,vec3 n){
  float nl=dot(n,uSunDir);vec4 q=uShadowMat*vec4(w+n*(.05+.10*(1.-clamp(nl,0.,1.))),1.);vec3 p=q.xyz/q.w*.5+.5;
  vec2 e=min(p.xy,1.-p.xy);float edge=smoothstep(0.,.04,min(e.x,e.y));if(edge<=0.||p.z>1.)return 1.;
  float a=ign(gl_FragCoord.xy)*6.2832,range=220.,bl=0.,bn=0.;p.z-=.0006;
  if(uTaps<6){float s=0.;for(int i=0;i<9;i++){vec2 o=(vec2(i%3,i/3)-1.+(a/6.2832-.5)*.6)*uShadowTexel;s+=step(p.z,texture(uShadowMap,p.xy+o).r);}return mix(1.,smoothstep(.1,.9,s/9.),edge);}
  float search=.45/uShadowSize;
  for(int i=0;i<6;i++){float r=sqrt((float(i)+.5)/6.),t=float(i)*2.39996+a;float z=texture(uShadowMap,p.xy+vec2(cos(t),sin(t))*r*search).r;if(z<p.z){bl+=z;bn++;}}
  if(bn<.5)return 1.;
  float gap=(p.z-bl/bn)*range,rad=clamp(gap*.022,.018,.24)/uShadowSize,s=0.;
  for(int i=0;i<uTaps;i++){float r=sqrt((float(i)+.5)/float(uTaps)),t=float(i)*2.39996+a;s+=step(p.z,texture(uShadowMap,p.xy+vec2(cos(t),sin(t))*r*rad).r);}
  return mix(1.,smoothstep(.12,.88,s/float(uTaps)),edge);}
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
  #if KIND==1
    // sandstone: blocks of slightly different tone, broken strata lines, upright cracks
    if(abs(n.y)<.7){
      vec2 p=vUv;float wv=(vn(vec2(p.x*.16,p.y*.3))-.5)*1.3,v=p.y*.42+wv,r=floor(v),fv=fract(v);
      float k=h11(r+3.),u=p.x*(.13+.12*k)+k*9.+(vn(vec2(p.y*.6,r))-.5)*.16,c=floor(u);float t=h21(vec2(c,r));
      alb*=mix(mix(.93,1.05,floor(t*4.)/3.),1.,smoothstep(40.,130.,dist));
      float fv0=du.y*.42+du.x*.06,fu0=du.x*.25+du.y*.05;
      ln=pen(fv-.02,fv0,1.)*step(.38,vn(vec2(p.x*.22+r*5.,r)));
      ln=max(ln,pen(fract(u)-.02,fu0,1.)*step(.45,t)*step(fract(t*7.),fv+.35));
      float v2=p.y*1.7+wv*2.;ln=max(ln,.6*pen(fract(v2)-.5,du.y*1.7+du.x*.1,.6)*step(.80,vn(vec2(p.x*.5+floor(v2)*3.,floor(v2)*1.7))));
      ln*=mix(1.,.0,smoothstep(90.,200.,dist));
    }else{float a=fbm(vW.xz*.22);alb*=mix(.96,1.05,smoothstep(.45,.5,a));}
  #elif KIND==2
    // sand: normal-mapped wind ripples and a few loose pen marks
    vec2 p=vW.xz;float slope=smoothstep(.80,.68,n.y);
    float wv=vn(p*.11)*6.+vn(p*.35)*1.1;vec2 g=vec2(.35,1.);float ph=dot(p,g)*2.1+wv*1.6;
    float rp=smoothstep(.42,.66,vn(p*.045+3.))*(1.-slope)*smoothstep(55.,18.,dist);
    n=normalize(n+vec3(g.x,0,g.y)*cos(ph)*.16*rp);
    alb*=mix(1.,.955,rp*smoothstep(.1,.5,sin(ph)));
    alb=mix(alb,alb*vec3(1.05,1.03,.98),step(.55,fbm(p*.05+9.)));
    alb=mix(alb,vec3(.83,.49,.43),smoothstep(.4,.6,slope));
    vec2 c=p*.55,id=floor(c);vec2 r=h22(id);float dt=length((fract(c)-r)*vec2(1.,1.8));ln=.55*step(.82,h21(id+4.))*(1.-smoothstep(.035,.05,dt))*smoothstep(26.,12.,dist);
  #elif KIND==3
    // plaster: worn patches, hairline cracks, pin holes
    vec2 p=abs(n.y)>.7?vW.xz:vUv;vec2 fp=abs(n.y)>.7?dw.xz:du;float a=fbm(p*.55+vId*31.);float fa=max(fp.x,fp.y);
    alb*=1.-.045*smoothstep(.52,.52+fa*.6+.004,a);alb*=1.+.03*smoothstep(.36,.35,a);
    float cr=p.x*.31+(vn(p*1.7+vId*9.)-.5)*.22+vId*5.;float cy=vn(vec2(floor(cr)*7.3,p.y*.45+vId*3.));
    ln=.8*pen(fract(cr)-.5,fp.x*.31+fp.y*.1,.8)*step(.70,cy);
    vec2 c=p*1.5,id=floor(c),r=h22(id+vId*13.);float dd=length((fract(c)-r*.8-.1)*vec2(1.,1.4));ln=max(ln,.7*step(.80,h21(id+vId))*(1.-smoothstep(.02,.034,dd))*smoothstep(30.,12.,dist));
  #elif KIND==4
    // flagstones: rows of uneven slabs, some joints worn away
    vec2 p=vW.xz;float wob=(vn(p*.6)-.5)*.16;float v=p.y*.62+wob,r=floor(v),w0=.36+.2*h11(r);float u=p.x*w0+h11(r+9.)*7.+wob,c=floor(u);float t=h21(vec2(c,r));
    alb*=mix(.955,1.03,floor(t*4.)/3.);alb*=1.-.035*step(.60,fbm(p*.3));
    ln=max(.85*pen(fract(v)-.03,dw.z*.7+dw.x*.05,1.)*step(.25,vn(vec2(p.x*.4,r*3.))),.85*pen(fract(u)-.03,dw.x*w0+dw.z*.05,1.)*step(.2,t));
    ln=max(ln,.6*pen(fract(u*.5+v*.7+vn(p*1.3)*.4)-.5,(dw.x+dw.z)*.5,.7)*step(.88,t)*step(.4,vn(p*.9)));ln*=smoothstep(46.,16.,dist);rough=.55+.35*t;
  #elif KIND==5
    vec2 p=vUv;float v=p.y*3.2,r=floor(v);alb*=mix(.95,1.04,h11(r+vId*40.));ln=.45*pen(fract(v)-.5,du.y*3.2,.7)*step(.45,vn(vec2(p.x*.9+vId*20.,r*3.)));
  #elif KIND==6
    // metal: a painted roughness map decides where the highlight is clean and where it breaks up
    rough=.25+.55*smoothstep(.4,.7,fbm(vUv*vec2(1.5,.9)+vId*17.));spec=.55;alb*=1.-.07*step(.58,fbm(vUv*1.1+vId*7.));
  #elif KIND==7
    n=normalize(mix(n,vec3(0,1,0),.55));sss=.75;ink=.55;alb*=mix(.88,1.08,h11(vId*51.));
  #elif KIND==8
    sss=.6;{float f=sin(vUv.x*7.+vId*20.)*.5;alb*=1.-.04*step(.2,f);ln=.35*pen(fract(vUv.x*1.1+vn(vUv*1.4)*.2)-.5,du.x*1.1+.0001,.6)*step(.55,vn(vUv*vec2(1.,.8)+vId*9.));}
  #elif KIND==10
    sss=.35;
  #elif KIND==11
    alb=tx.rgb*vC;ink=0.;
  #elif KIND==12
    emi=vC*uLamp*1.6;alb=mix(vec3(.30,.27,.40),vC,uLamp);ink=.8;
  #endif
  if(vId>.995)ink=0.;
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
  float nl=dot(n,uSunDir),wrap=smoothstep(-.02,.07,nl);
  float sh=uPass==0?shadow(vW,ng):1.;float lit=wrap*sh;
  vec3 shade=uShade*mix(.90,1.06,n.y*.5+.5);
  vec3 col=alb*mix(shade,uSun,lit);
  // light through thin things: leaves, sails, ears
  if(sss>0.){float back=pow(max(dot(-V,uSunDir)*.5+.5,0.),2.)*max(-nl,0.);col+=alb*uSun*sss*(back*.9+.18*smoothstep(-.6,.0,nl)*(1.-lit))*mix(.35,1.,sh);}
  if(spec>0.||rough<.9){vec3 H=normalize(V+uSunDir);float s=pow(max(dot(n,H),0.),mix(160.,18.,rough));col+=uSun*smoothstep(.45,.55,s)*mix(.42,.05,rough)*(spec>0.?1.:.12)*sh;}
  for(int i=0;i<${MAX_LIGHTS};i++){vec3 L=uLights[i].xyz-vW;float d=length(L),a=clamp(1.-d/uLights[i].w,0.,1.);if(a>0.){float q=a*a*(.35+.65*smoothstep(-.1,.3,dot(n,L/d)));col+=alb*uLampCol*uLamp*(smoothstep(.02,.05,q)*.16+smoothstep(.16,.2,q)*.22+q*.9);}}
  #if KIND==10 || KIND==0
    {float f=pow(1.-max(dot(n,V),0.),3.);col+=uRim*smoothstep(.35,.45,f)*(.12+.4*lit)*smoothstep(-.2,.5,n.y+.3);} // Fresnel rim
  #endif
  col=mix(col,col*vec3(.36,.24,.30),clamp(ln,0.,1.)*mix(.85,.35,smoothstep(30.,160.,dist)));
  col+=emi;
  o0=vec4(col,uPass==2?1.:ink);
  vec3 vn_=normalize(vVN)*(gl_FrontFacing?1.:-1.);vec2 oe=vn_.xy/(abs(vn_.x)+abs(vn_.y)+abs(vn_.z));if(vn_.z<0.)oe=(1.-abs(oe.yx))*vec2(oe.x>=0.?1.:-1.,oe.y>=0.?1.:-1.);
  o1=vec4(oe*.5+.5,vId,1.);
}`;

const cache = new Map();
/** The game's one material. `kind` picks its procedural surface. */
export function mat(kind, map = null) {
  const key = map ? map.uuid : kind; if (cache.has(key)) return cache.get(key);
  const m = new THREE.ShaderMaterial({ glslVersion: THREE.GLSL3, vertexShader: VERT, fragmentShader: FRAG, defines: { KIND: kind }, side: kind === KIND.LEAF || kind === KIND.CLOTH || kind === KIND.SIGN || kind === KIND.MESH || kind === KIND.FLAT ? THREE.DoubleSide : THREE.FrontSide });
  m.uniforms = map ? { ...U, map: { value: map } } : U; cache.set(key, m); return m;
}

// ---- time of day ----
const C = h => new THREE.Color(h);
export const TIMES = {
  day: { sun: C(0xffffff).multiplyScalar(1.0), shade: C(0xa195ab), rim: C(0xffe2b8), top: C(0x93d6da), low: C(0xd9e3d2), cloud: C(0xf6e2b8), fog: C(0xc3a3cd), far: C(0xd3c3dc), stars: 0, lamp: 0, dir: new THREE.Vector3(-.62, .74, .44) },
  sunset: { sun: C(0xffc39a), shade: C(0x8a74a6), rim: C(0xffc08a), top: C(0xfda98c), low: C(0xffcf9e), cloud: C(0xffd9ac), fog: C(0xb487b8), far: C(0xe3a3ae), stars: 0, lamp: .55, dir: new THREE.Vector3(-.80, .36, .36) },
  night: { sun: C(0x7a80bd), shade: C(0x4a4c86), rim: C(0x8f9be0), top: C(0x1d2c62), low: C(0x47508f), cloud: C(0x3a4886), fog: C(0x3e4683), far: C(0x4a5494), stars: 1, lamp: 1, dir: new THREE.Vector3(-.55, .74, .46) },
};
const names = [['uSun', 'sun'], ['uShade', 'shade'], ['uRim', 'rim'], ['uSkyTop', 'top'], ['uSkyLow', 'low'], ['uCloud', 'cloud'], ['uFog', 'fog'], ['uFogFar', 'far']];
export function setTime(a, b = a, k = 0) {
  const A = TIMES[a], B = TIMES[b]; for (const [u, p] of names) U[u].value.copy(A[p]).lerp(B[p], k);
  U.uStars.value = A.stars + (B.stars - A.stars) * k; U.uLamp.value = A.lamp + (B.lamp - A.lamp) * k; U.uSunDir.value.copy(A.dir).lerp(B.dir, k).normalize();
}
setTime('day');
