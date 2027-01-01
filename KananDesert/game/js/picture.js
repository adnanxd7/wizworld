// Turns the 3D scene into the drawn picture: shadows, mirror, ink lines, corner shading, fog, light shafts, bloom.
import * as THREE from '../vendor/three.module.js';
import { U, NOISE, SKY, look } from './look.js';
import { passes } from './real.js';

// cap: the longest side of the picture in real pixels. skip: the sun's view and the mirror are redrawn every second frame.
export const LEVELS = [
  { name: 'Light', cap: 1280, shadow: 2048, taps: 4, ao: false, vol: 0, mirror: 0, bloom: 3, skip: 1, real: { ao: false, vol: 0, msaa: 0, shadow: 2048, mirror: 0 } },
  { name: 'Medium', cap: 1920, shadow: 3072, taps: 4, ao: false, vol: 0, mirror: 256, bloom: 4, skip: 1, real: { ao: false, vol: 0, msaa: 0, shadow: 3072, mirror: 256 } },
  { name: 'Full', cap: 2560, shadow: 4096, taps: 4, ao: false, vol: 0, mirror: 512, bloom: 4, skip: 0, real: { ao: true, vol: 14, msaa: 4, shadow: 4096, mirror: 512, bloom: 5 } },
];

const VS = `out vec2 vUv;void main(){vUv=position.xy*.5+.5;gl_Position=vec4(position.xy,0.,1.);}`;
const HEAD = `precision highp float;precision highp int;in vec2 vUv;out vec4 o;`;
const VIEW = /* glsl */`
uniform sampler2D tDepth,tNorm;uniform mat4 uInvProj,uInvView;uniform vec2 uNF,uPx;
float lin(float d){float z=d*2.-1.;return 2.*uNF.x*uNF.y/(uNF.y+uNF.x-z*(uNF.y-uNF.x));}
vec3 vpos(vec2 uv,float z){vec4 p=uInvProj*vec4(uv*2.-1.,1.,1.);vec3 r=p.xyz/p.w;return r*(z/-r.z);}
vec3 vnor(vec2 uv){vec2 e=texture(tNorm,uv).xy*2.-1.;vec3 n=vec3(e,1.-abs(e.x)-abs(e.y));if(n.z<0.)n.xy=(1.-abs(n.yx))*vec2(n.x>=0.?1.:-1.,n.y>=0.?1.:-1.);return normalize(n);}
// repeats every 4x4 pixels, so the 4x4 blur removes it completely
float ign(vec2 p){ivec2 i=ivec2(p)&3;int x=i.x^i.y;int v=((x&1)<<3)|((i.y&1)<<2)|((x&2))|((i.y&2)>>1);return (float(v)+.5)/16.;}`;

// Ground-truth ambient occlusion: finds how much of the sky each point can see, in two slices.
const GTAO = HEAD + VIEW + /* glsl */`
void main(){float d=texture(tDepth,vUv).r;if(d>=1.){o=vec4(1);return;}
  float z=lin(d);vec3 P=vpos(vUv,z),N=vnor(vUv),V=normalize(-P);if(z>90.){o=vec4(1);return;}
  float R=min(1.5/z*uInvProjY(),.22),nz=ign(gl_FragCoord.xy),ao=0.;
  for(int s=0;s<2;s++){float a=(float(s)+nz)*1.5708;vec2 w=vec2(cos(a),sin(a));vec3 sd=vec3(w,0.);vec3 od=sd-dot(sd,V)*V,ax=normalize(cross(sd,V));vec3 pn=N-ax*dot(N,ax);float pl=length(pn)+1e-4;float gn=sign(dot(od,pn))*acos(clamp(dot(pn,V)/pl,-1.,1.));
    float h[2];h[0]=-1.;h[1]=-1.;
    for(int k=0;k<2;k++){float sg=k==0?-1.:1.;for(int i=1;i<=4;i++){float t=(float(i)-.5*fract(nz*7.3+float(i)*.618))/4.;t*=t;vec2 q=vUv+sg*w*vec2(uPx.x/uPx.y,1.)*R*t;if(q!=clamp(q,0.,1.))break;vec3 D=vpos(q,lin(texture(tDepth,q).r))-P;float l=length(D);float c=dot(D,V)/max(l,1e-4);h[k]=max(h[k],mix(c,-1.,smoothstep(.7,1.7,l)));}}
    float h0=-acos(clamp(h[0],-1.,1.)),h1=acos(clamp(h[1],-1.,1.));h0=gn+max(h0-gn,-1.5708);h1=gn+min(h1-gn,1.5708);
    ao+=pl*.25*((cos(gn)+2.*h0*sin(gn)-cos(2.*h0-gn))+(cos(gn)+2.*h1*sin(gn)-cos(2.*h1-gn)));}
  o=vec4(clamp(ao*.5,0.,1.));}`.replace('uInvProjY()', '(.5/uInvProj[1][1])');
const BLUR = HEAD + VIEW + `uniform sampler2D tIn;void main(){float z=lin(texture(tDepth,vUv).r),s=0.,w=0.;for(int y=-2;y<2;y++)for(int x=-2;x<2;x++){vec2 q=vUv+(vec2(x,y)+.5)*uPx;float k=exp(-abs(lin(texture(tDepth,q).r)-z)*6./max(1.,z*.15))+1e-4;s+=texture(tIn,q).r*k;w+=k;}o=vec4(s/w);}`;

// Volumetric light: walks from the eye through the shadow map and gathers the dust that the sun reaches.
const VOL = HEAD + VIEW + /* glsl */`
uniform sampler2D uShadowMap;uniform mat4 uShadowMat;uniform vec3 uCam,uSunDir;uniform int uSteps;uniform float uTime;
${NOISE}
void main(){float z=min(lin(texture(tDepth,vUv).r),46.);vec3 P=(uInvView*vec4(vpos(vUv,z),1.)).xyz,D=P-uCam;float L=length(D);D/=L;float dt=L/float(uSteps),t=dt*ign(gl_FragCoord.xy),s=0.;
  for(int i=0;i<uSteps;i++){vec3 w=uCam+D*t;vec4 q=uShadowMat*vec4(w,1.);vec3 p=q.xyz*.5+.5;float l=all(lessThan(abs(p.xy-.5),vec2(.49)))?step(p.z,texture(uShadowMap,p.xy).r):0.;
    vec3 b=abs(w-vec3(32.5,4.,-12.))-vec3(13.,5.,7.9);float in_=smoothstep(.4,-.4,max(b.x,max(b.y,b.z)));
    float dens=.0012+.075*in_*(.55+.9*vn(w.xz*.7+vec2(uTime*.12,w.y*.8)));s+=l*dens*dt;t+=dt;}
  o=vec4(s*(.55+.45*pow(max(dot(D,uSunDir)*.5+.5,0.),2.)));}`;

const COMP = HEAD + VIEW + NOISE + SKY + /* glsl */`
uniform sampler2D tCol,tAo,tVol;uniform vec3 uCam,uFog,uFogFar,uShade;uniform float uTime,uAoOn,uVolOn,uPen;
void main(){
  vec4 c=texture(tCol,vUv);float d=texture(tDepth,vUv).r;float z=lin(d);vec3 P=vpos(vUv,z);vec3 dir=normalize((uInvView*vec4(vpos(vUv,1.),0.)).xyz);
  bool bg=d>=1.;vec3 col=bg?sky(dir,uTime):c.rgb;
  if(uAoOn>.5&&!bg){float a=texture(tAo,vUv).r;a=smoothstep(.25,.95,a);col*=mix(uShade*.92,vec3(1.),mix(1.,a,.8));}
  // ink: one thin line wherever the surface, the facing, the thing, the shadow or the colour band changes.
  // Only two neighbours are looked at, so a line is exactly one pen width and never double.
  vec4 g0=texture(tNorm,vUv);vec3 N=vnor(vUv);float e=0.,near=z;vec2 r=uPx*uPen;float ink=bg?1.:c.a;
  for(int i=0;i<2;i++){vec2 q=vUv+(i==0?vec2(1,0):vec2(0,1))*r;float dq=texture(tDepth,q).r,zq=lin(dq);float k=0.;
    if((dq>=1.)!=bg)k=1.;else if(!bg){vec4 g1=texture(tNorm,q);vec3 Q=vpos(q,zq);float pl=abs(dot(N,Q-P));float slack=1.+3.*(1.-abs(dot(N,normalize(P))));
      k=smoothstep(.010,.02,pl/z/slack);k=max(k,smoothstep(.16,.34,1.-dot(N,vnor(q))));k=max(k,step(.012,abs(g1.b-g0.b)));k=max(k,.8*step(.04,abs(g1.a-g0.a)));}
    float iq=dq>=1.?1.:texture(tCol,q).a;k*=(dq>=1.||bg)?max(ink*step(d,.99999),iq*step(dq,.99999)):min(ink,iq);
    near=min(near,zq);e=max(e,k);}
  float wd=min(z,near);vec3 wp=(uInvView*vec4(bg?dir*0.:P,1.)).xyz;
  vec3 inkc=vec3(.16,.09,.11);col=mix(col,mix(inkc,uFog*.52,smoothstep(20.,220.,wd)),e*mix(.92,.6,smoothstep(60.,360.,wd)));
  // distance washes everything into one pale tint
  float fd=bg?(near<1000.?near:1e4):z;
  if(!bg){float f=1.-exp(-max(fd-34.,0.)*.0062);f=max(f,smoothstep(-6.,-46.,wp.y)*.72*smoothstep(10.,70.,fd));
    vec3 fc=mix(uFog,uFogFar,smoothstep(90.,420.,fd));col=mix(col,fc,clamp(f,0.,.86));}
  if(uVolOn>.5)col+=texture(tVol,vUv).r*uSun*vec3(1.,.86,.66);
  o=vec4(col,1.);}`;

const DOWN = HEAD + `uniform sampler2D tIn;uniform vec2 uPx;uniform float uCut;void main(){vec3 s=vec3(0);for(int i=0;i<4;i++){vec2 q=vUv+(vec2(i&1,i>>1)*2.-1.)*uPx;s+=texture(tIn,q).rgb;}s*=.25;if(uCut>0.){float l=max(s.r,max(s.g,s.b));s*=max(l-uCut,0.)/max(l,.001);}o=vec4(min(s,vec3(4.)),1.);}`;
const UP = HEAD + `uniform sampler2D tIn;uniform vec2 uPx;void main(){vec3 s=vec3(0);for(int y=-1;y<=1;y++)for(int x=-1;x<=1;x++)s+=texture(tIn,vUv+vec2(x,y)*uPx).rgb*float((2-abs(x))*(2-abs(y)));o=vec4(s/16.,1.);}`;
// Final: bloom, an ACES shoulder for the brightest values only (so flat colours stay flat), smooth edges.
const LAST = HEAD + /* glsl */`
uniform sampler2D tIn,tBloom;uniform vec2 uPx;uniform float uFade;
float lu(vec3 c){return dot(c,vec3(.3,.59,.11));}
vec3 g(vec2 u){return texture(tIn,u).rgb;}
vec3 aces(vec3 x){return clamp((x*(2.51*x+.03))/(x*(2.43*x+.59)+.14),0.,1.);}
void main(){vec3 c=g(vUv);float m=lu(c),a=lu(g(vUv+uPx*vec2(-1,-1))),b=lu(g(vUv+uPx*vec2(1,-1))),d=lu(g(vUv+uPx*vec2(-1,1))),e=lu(g(vUv+uPx*vec2(1,1)));
  float lo=min(m,min(min(a,b),min(d,e))),hi=max(m,max(max(a,b),max(d,e)));
  if(hi-lo>.05){vec2 r=vec2(-((a+b)-(d+e)),(a+d)-(b+e));float k=max((a+b+d+e)*.03,.008);r=clamp(r/(min(abs(r.x),abs(r.y))+k),-8.,8.)*uPx;
    vec3 A=.5*(g(vUv+r*(1./3.-.5))+g(vUv+r*(2./3.-.5))),B=A*.5+.25*(g(vUv+r*-.5)+g(vUv+r*.5));float l=lu(B);c=(l<lo||l>hi)?A:B;}
  c+=texture(tBloom,vUv).rgb*.55;
  float p=max(c.r,max(c.g,c.b));c=mix(c,mix(c/max(p,1.),aces(c*.9),.6),smoothstep(.92,1.5,p));
  o=vec4(c*uFade,1.);}`;

export class Picture {
  constructor(canvas) {
    const r = this.r = new THREE.WebGLRenderer({ canvas, antialias: false, powerPreference: 'high-performance', stencil: false });
    r.outputColorSpace = THREE.LinearSRGBColorSpace; r.autoClear = false; r.info.autoReset = false; r.shadowMap.enabled = false;
    this.tri = new THREE.Mesh(new THREE.BufferGeometry().setAttribute('position', new THREE.BufferAttribute(new Float32Array([-1, -1, 0, 3, -1, 0, -1, 3, 0]), 3))); this.tri.frustumCulled = false;
    this.flat = new THREE.Scene(); this.flat.add(this.tri); this.fcam = new THREE.Camera();
    this.view = { tDepth: { value: null }, tNorm: { value: null }, uInvProj: { value: new THREE.Matrix4() }, uInvView: { value: new THREE.Matrix4() }, uNF: { value: new THREE.Vector2() } };
    const pass = (fs, u = {}) => new THREE.ShaderMaterial({ glslVersion: THREE.GLSL3, vertexShader: VS, fragmentShader: fs, uniforms: { uPx: { value: new THREE.Vector2() }, ...u }, depthTest: false, depthWrite: false });
    const t = () => ({ value: null });
    this.mAo = pass(GTAO, this.view); this.mBlur = pass(BLUR, { ...this.view, tIn: t() }); this.mVol = pass(VOL, { ...this.view, ...U, uSteps: { value: 16 } });
    this.mComp = pass(COMP, { ...this.view, ...U, tCol: t(), tAo: t(), tVol: t(), uAoOn: { value: 0 }, uVolOn: { value: 0 }, uPen: { value: 1 } });
    this.mDown = pass(DOWN, { tIn: t(), uCut: { value: 0 } }); this.mUp = pass(UP, { tIn: t() }); this.mUp.blending = THREE.AdditiveBlending; this.mUp.transparent = true;
    this.mLast = pass(LAST, { tIn: t(), tBloom: t(), uFade: { value: 1 } });
    const R = passes(HEAD, VIEW); this.rComp = pass(R.comp, { ...this.view, ...U, tCol: t(), tAo: t(), tVol: t(), uAoOn: { value: 0 }, uVolOn: { value: 0 } }); this.rTone = pass(R.tone, { tIn: t(), tBloom: t(), uExp: U.uExp }); this.rLast = pass(R.last, { tIn: t(), uFade: { value: 1 }, uTime: U.uTime });
    this.sun = new THREE.OrthographicCamera(-1, 1, 1, -1, 0, 220); this.mirrorCam = new THREE.PerspectiveCamera(); this.level = -1; this.dyn = 1; this.w = this.h = 0; this.black = new THREE.DataTexture(new Uint8Array([0, 0, 0, 255]), 1, 1); this.black.needsUpdate = true;
  }
  setLevel(i) { if (i === this.level && this.was === look.real) return; this.level = i; this.was = look.real; this.q = look.real ? { ...LEVELS[i], ...LEVELS[i].real } : LEVELS[i]; U.uShadowSize.value = look.real ? [110, 130, 160][i] : 140; this.w = 0; U.uTaps.value = this.q.taps; }
  resize(cw, ch) {
    // Phones have tiny, dense pixels: below about 1000 on the long side the ink lines turn to mush, so sharpness never drops further.
    const q = this.q, dpr = devicePixelRatio || 1, long = Math.max(cw, ch), s = Math.max(Math.min(dpr, 1000 / long), Math.min(dpr > 1 ? dpr : q.name === 'Full' && !look.real ? 1.5 : 1, q.cap / long) * this.dyn);
    const w = Math.max(2, Math.round(cw * s)), h = Math.max(2, Math.round(ch * s)); if (w === this.w && h === this.h) return; this.w = w; this.h = h;
    this.r.setPixelRatio(1); this.r.setSize(w, h, false);
    for (const t of this.targets || []) { t.depthTexture?.dispose(); t.dispose(); } const T = this.targets = []; const HF = THREE.HalfFloatType, L = THREE.LinearFilter, N = THREE.NearestFilter;
    const rt = (a, b, o = {}) => { const t = new THREE.WebGLRenderTarget(Math.max(1, a | 0), Math.max(1, b | 0), { type: HF, minFilter: L, magFilter: L, depthBuffer: false, ...o }); T.push(t); return t; };
    this.g = rt(w, h, { count: 2, samples: q.msaa || 0, depthBuffer: true, minFilter: N, magFilter: N, depthTexture: new THREE.DepthTexture(w, h, THREE.UnsignedIntType) }); this.g.textures[1].type = THREE.UnsignedByteType; this.g.textures[0].minFilter = this.g.textures[0].magFilter = L;
    this.comp = rt(w, h); if (look.real) this.ldr = rt(w, h, { type: THREE.UnsignedByteType }); if (q.ao) { this.ao = rt(w / 2, h / 2, { type: THREE.UnsignedByteType }); this.ao2 = rt(w / 2, h / 2, { type: THREE.UnsignedByteType }); }
    if (q.vol) { this.vol = rt(w / 2, h / 2); this.vol2 = rt(w / 2, h / 2); }
    this.bl = []; for (let i = 0; i < q.bloom; i++) this.bl.push(rt(w >> (i + 1), h >> (i + 1)));
    const S = q.shadow, sd = new THREE.DepthTexture(S, S, THREE.UnsignedIntType); this.sm = rt(S, S, { depthBuffer: true, type: THREE.UnsignedByteType, minFilter: N, magFilter: N, depthTexture: sd }); U.uShadowMap.value = sd; U.uShadowTexel.value = 1 / S;
    this.mirReady = false; if (q.mirror) this.mir = rt(q.mirror * Math.max(1, w / h), q.mirror * Math.max(1, h / w), { depthBuffer: true }); U.uReflectOn.value = 0; this.fresh = true;
  }
  full(m, target) { this.tri.material = m; if (m.uniforms.uPx && target !== undefined) { } this.r.setRenderTarget(target); this.r.render(this.flat, this.fcam); }
  render(scene, cam, focus, front, fade = 1) {
    const r = this.r, q = this.q, V = this.view; r.info.reset(); cam.updateMatrixWorld(); U.uCam.value.setFromMatrixPosition(cam.matrixWorld);
    const redraw = this.fresh || !q.skip || (this.turn = !this.turn); this.fresh = false;
    // sun's view, moved in whole texels so that shadow edges do not crawl
    const S = this.sun, size = U.uShadowSize.value; if (redraw) { S.left = S.bottom = -size / 2; S.right = S.top = size / 2; S.updateProjectionMatrix(); S.up.set(0, 1, 0); S.position.set(0, 0, 0); S.lookAt(-U.uSunDir.value.x, -U.uSunDir.value.y, -U.uSunDir.value.z); S.updateMatrixWorld();
    const p = focus.clone().applyMatrix4(S.matrixWorld.clone().invert()), tx = size / q.shadow; p.x = Math.round(p.x / tx) * tx; p.y = Math.round(p.y / tx) * tx; p.applyMatrix4(S.matrixWorld); S.position.copy(p).addScaledVector(U.uSunDir.value, 110); S.updateMatrixWorld();
    U.uShadowMat.value.multiplyMatrices(S.projectionMatrix, S.matrixWorldInverse);
    const smap = U.uShadowMap.value; U.uShadowMap.value = this.black; U.uReflect.value = this.black; U.uPass.value = 1; r.setClearColor(0, 0); r.setRenderTarget(this.sm); r.clear(); r.render(scene, S); U.uShadowMap.value = smap; }
    // planar reflection of the pool
    const pool = U.uPool.value, on = q.mirror && Math.hypot(cam.position.x - pool.x, cam.position.z - pool.y) < 34 && U.uCam.value.y > pool.w; U.uReflectOn.value = on ? 1 : 0;
    if (on && !redraw && this.mirReady) U.uReflect.value = this.mir.texture; this.mirReady = on && (this.mirReady || redraw); if (!this.mirReady) U.uReflectOn.value = 0;
    if (on && redraw) {
      const M = this.mirrorCam, wp = U.uCam.value, f = new THREE.Vector3(0, 0, -1).transformDirection(cam.matrixWorld), y = pool.w; M.position.set(wp.x, 2 * y - wp.y, wp.z); M.up.set(0, 1, 0); M.lookAt(M.position.x + f.x, M.position.y - f.y, M.position.z + f.z); M.projectionMatrix.copy(cam.projectionMatrix); M.projectionMatrixInverse.copy(cam.projectionMatrixInverse); M.updateMatrixWorld();
      U.uReflectMat.value.set(.5, 0, 0, .5, 0, .5, 0, .5, 0, 0, .5, .5, 0, 0, 0, 1).multiply(M.projectionMatrix).multiply(M.matrixWorldInverse);
      U.uPass.value = 2; U.uClipY.value = y + .02; r.setRenderTarget(this.mir); r.clear(); r.render(scene, M); U.uClipY.value = -9999; U.uReflect.value = this.mir.texture;
    }
    U.uPix.value = 2 * Math.tan(cam.fov * Math.PI / 360) / this.h; U.uPenW.value = Math.max(.8, Math.min(this.w, this.h) / 1080); U.uPass.value = 0; r.setRenderTarget(this.g); r.clear(); r.render(scene, cam); this.calls = r.info.render.calls; this.tris = r.info.render.triangles;
    V.tDepth.value = this.g.depthTexture; V.tNorm.value = this.g.textures[1]; V.uInvProj.value.copy(cam.projectionMatrixInverse); V.uInvView.value.copy(cam.matrixWorld); V.uNF.value.set(cam.near, cam.far);
    const { w, h } = this, half = new THREE.Vector2(2 / w, 2 / h);
    if (q.ao) { this.mAo.uniforms.uPx.value.copy(half); this.full(this.mAo, this.ao); this.mBlur.uniforms.uPx.value.copy(half); this.mBlur.uniforms.tIn.value = this.ao.texture; this.full(this.mBlur, this.ao2); }
    const mc = look.real ? this.rComp : this.mComp, C = mc.uniforms; C.uAoOn.value = q.ao ? 1 : 0; C.tAo.value = q.ao ? this.ao2.texture : this.black;
    if (q.vol) { this.mVol.uniforms.uSteps.value = q.vol; this.full(this.mVol, this.vol); this.mBlur.uniforms.uPx.value.copy(half); this.mBlur.uniforms.tIn.value = this.vol.texture; this.full(this.mBlur, this.vol2); }
    C.uVolOn.value = q.vol ? 1 : 0; C.tVol.value = q.vol ? this.vol2.texture : this.black; C.tCol.value = this.g.textures[0]; C.uPx.value.set(1 / w, 1 / h); if (C.uPen) C.uPen.value = Math.max(1, Math.min(w, h) / 1080); this.full(mc, this.comp);
    if (front) { front.userData.depth.value = this.g.depthTexture; front.userData.res.value.set(w, h); front.userData.nf.value.set(cam.near, cam.far); r.render(front, cam); }
    // bloom
    const D = this.mDown.uniforms; let src = this.comp; this.bl.forEach((t, i) => { D.tIn.value = src.texture; D.uPx.value.set(.5 / src.width, .5 / src.height); D.uCut.value = i ? 0 : look.real ? .9 : 1.02; this.full(this.mDown, t); src = t; });
    for (let i = this.bl.length - 1; i > 0; i--) { const a = this.bl[i]; this.mUp.uniforms.tIn.value = a.texture; this.mUp.uniforms.uPx.value.set(1 / a.width, 1 / a.height); this.full(this.mUp, this.bl[i - 1]); }
    if (look.real) { const A = this.rTone.uniforms, B = this.rLast.uniforms; A.tIn.value = this.comp.texture; A.tBloom.value = this.bl[0].texture; this.full(this.rTone, this.ldr); B.tIn.value = this.ldr.texture; B.uPx.value.set(1 / w, 1 / h); B.uFade.value = fade; return this.full(this.rLast, null); }
    const F = this.mLast.uniforms; F.tIn.value = this.comp.texture; F.tBloom.value = this.bl[0].texture; F.uPx.value.set(1 / w, 1 / h); F.uFade.value = fade; this.full(this.mLast, null);
  }
}
