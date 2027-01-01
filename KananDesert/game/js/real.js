// The realistic look: physically based surfaces, real sky light with baked shade and bounce, and the camera-like finish.
// The drawn look in look.js and picture.js stays whole; this file holds the other half of the same pipeline.
import * as THREE from '../vendor/three.module.js';
import { U, NOISE, MAX_LIGHTS, KIND } from './look.js';

const C = (r, g, b) => new THREE.Color(r, g, b);
/** Light at each time of day, in real brightness (not screen colours). amb: what the open sky gives a surface. */
export const REAL_TIMES = {
  day: { sun: C(3.7, 3.05, 2.3), shade: C(.34, .47, .70), rim: C(1, 1, 1), top: C(.105, .235, .52), low: C(.60, .66, .70), cloud: C(1.25, 1.2, 1.14), fog: C(.66, .50, .37), far: C(.62, .56, .50), stars: 0, lamp: 0, exp: 1.12, dir: new THREE.Vector3(.66, .56, .46) },
  sunset: { sun: C(3.5, 1.62, .62), shade: C(.34, .33, .46), rim: C(1, 1, 1), top: C(.14, .20, .40), low: C(1.15, .56, .28), cloud: C(1.7, .78, .42), fog: C(.74, .38, .23), far: C(.62, .36, .30), stars: 0, lamp: .55, exp: 1.2, dir: new THREE.Vector3(-.80, .36, .36) },
  night: { sun: C(.115, .15, .25), shade: C(.030, .046, .088), rim: C(1, 1, 1), top: C(.006, .011, .028), low: C(.026, .042, .078), cloud: C(.035, .045, .07), fog: C(.020, .030, .054), far: C(.022, .033, .060), stars: 1, lamp: 1, exp: 3.1, dir: new THREE.Vector3(-.55, .74, .46) },
};
Object.assign(U, { uTileA: { value: null }, uTileB: { value: null }, uVolSky: { value: null }, uVolDay: { value: null }, uVolSet: { value: null }, uBounce: { value: new THREE.Vector2(1, 0) }, uVolOk: { value: 0 }, uExp: { value: .8 }, uNightK: { value: 0 } });

const LO = [-34, -1, -38], STEP = .8, DIM = [113, 33, 191];

export const SKY_REAL = /* glsl */`
uniform vec3 uSkyTop,uSkyLow,uCloud,uSunDir,uSun;uniform float uStars;
vec3 air(vec3 d){float h=max(d.y,0.),s=max(dot(d,uSunDir),0.);vec3 c=mix(uSkyTop,uSkyLow,exp(-h*5.2)*.92+.04);
  c+=uSun*(.030*pow(s,6.)+.075*pow(s,48.))*(1.-uStars*.7);return c;}
vec3 sky(vec3 d,float t){
  vec3 c=air(d);float s=dot(d,uSunDir);
  if(d.y>.012){vec2 q=d.xz/(d.y+.16);q+=vec2(t*.0022,0.);
    float w=fbm(q*.55+3.),a=fbm(vec2(q.x*.9+q.y*.35,q.y*2.6-q.x*.5)*1.25+w*1.7),b=fbm(q*5.+a*3.);
    float m=smoothstep(.50,.86,a*.82+b*.20+(w-.5)*.55)*smoothstep(.012,.16,d.y);
    c=mix(c,uCloud*(.72+.28*b)+uSun*.10*pow(max(s,0.),8.),m*.62);
    if(uStars>.01){vec2 g=vec2(atan(d.x,d.z)*95.*max(.25,sqrt(1.-d.y*d.y)),asin(d.y)*95.);vec2 id=floor(g),r=h22(id);float k=step(.90,h21(id+7.))*smoothstep(.10,.02,length(fract(g)-.15-r*.7));c+=k*(.12+.5*r.x*r.x)*uStars*(1.-m)*(.75+.25*sin(t*2.+r.y*40.))*vec3(.85+.3*r.y,.92,1.);float mw=fbm(vec2(d.x*2.+d.y*3.,d.z*2.-d.y)*1.5);c+=uStars*smoothstep(.45,.8,mw)*vec3(.014,.014,.022);}}
  float disc=mix(.99985,.99955,uStars);c+=uSun*(uStars>.5?3.:22.)*smoothstep(disc-.00006,disc+.00004,s);
  return c;}`;

export const VERT_REAL = /* glsl */`
#include <skinning_pars_vertex>
attribute vec3 aCol;attribute vec2 aX;uniform float uTime;
varying vec3 vW,vN,vC,vVN,vO,vON;varying vec2 vUv;varying float vId;
void main(){
  vec3 transformed=position,objectNormal=normal;vO=position;vON=normal;
  #ifdef USE_SKINNING
  mat4 bX=getBoneMatrix(skinIndex.x),bY=getBoneMatrix(skinIndex.y),bZ=getBoneMatrix(skinIndex.z),bW=getBoneMatrix(skinIndex.w);
  mat4 sm=bindMatrixInverse*(skinWeight.x*bX+skinWeight.y*bY+skinWeight.z*bZ+skinWeight.w*bW)*bindMatrix;
  transformed=(sm*vec4(position,1.)).xyz;objectNormal=mat3(sm)*normal;
  #endif
  vec4 w=modelMatrix*vec4(transformed,1.);
  float s=aX.y;if(s>0.){float t=uTime*2.2+w.x*.55+w.z*.4;w.xyz+=s*vec3(sin(t)*.7+sin(t*2.3)*.25,cos(t*1.3)*.25,cos(t*.9)*.7);}
  vW=w.xyz;vN=normalize(mat3(modelMatrix)*objectNormal);vVN=mat3(viewMatrix)*vN;vC=aCol;vUv=uv;vId=aX.x;gl_Position=projectionMatrix*viewMatrix*w;
}`;

export const FRAG_REAL = /* glsl */`
precision highp float;precision highp int;precision highp sampler3D;
layout(location=0) out vec4 o0;layout(location=1) out vec4 o1;
in vec3 vW,vN,vC,vVN,vO,vON;in vec2 vUv;in float vId;
uniform int uPass;uniform float uTime,uClipY,uLamp,uShadowTexel,uShadowSize,uReflectOn,uVolOk;uniform vec3 uCam,uShade,uLampCol;uniform vec2 uBounce;
uniform vec4 uCore;uniform vec4 uLights[${MAX_LIGHTS}];uniform sampler2D uShadowMap,uReflect,uFlow,uTileA,uTileB;uniform sampler3D uVolSky,uVolDay,uVolSet;uniform mat4 uShadowMat,uReflectMat;uniform vec4 uPool;
uniform sampler2D map;
${NOISE}${SKY_REAL}
vec3 lin(vec3 c){return pow(max(c,0.),vec3(2.2));}
vec3 hex(float r,float g,float b){return lin(vec3(r,g,b)/255.);}
vec3 dull(vec3 c,float k){return mix(vec3(dot(c,vec3(.3,.59,.11))),c,k);}
// ---- surfaces from two repeating height tiles: x height, yz slope, w a second height ----
vec3 G;vec3 tw;
float tri(sampler2D t,vec3 p,float s,float amp){vec4 a=texture(t,p.zy*s),b=texture(t,p.xz*s),c=texture(t,p.xy*s);G+=amp*s*(tw.x*vec3(0.,a.z,a.y)+tw.y*vec3(b.y,0.,b.z)+tw.z*vec3(c.y,c.z,0.));return tw.x*a.x+tw.y*b.x+tw.z*c.x;}
float trw(sampler2D t,vec3 p,float s){return tw.x*texture(t,p.zy*s).w+tw.y*texture(t,p.xz*s).w+tw.z*texture(t,p.xy*s).w;}
vec3 bumpD(vec3 n,float h){vec3 dx=dFdx(vW),dy=dFdy(vW),r1=cross(dy,n),r2=cross(n,dx);float d=dot(dx,r1);vec3 g=sign(d)*(dFdx(h)*r1+dFdy(h)*r2);return g/max(abs(d),1e-7);}
// ---- light ----
float shadow(vec3 w,vec3 n){
  float nl=dot(n,uSunDir);vec4 q=uShadowMat*vec4(w+n*uShadowTexel*uShadowSize*(1.5+2.2*(1.-clamp(nl,0.,1.))),1.);vec3 p=q.xyz/q.w*.5+.5;
  vec2 e=min(p.xy,1.-p.xy);float ed=min(e.x,e.y);if(ed<.004||p.z>1.)return 1.;p.z-=.00022;
  vec2 t=p.xy/uShadowTexel-.5,f=fract(t);t=floor(t);float s=0.,k=0.;
  for(int y=-1;y<=2;y++)for(int x=-1;x<=2;x++){vec2 o=vec2(x,y),g=max(vec2(0),1.9-abs(o-f));float a=g.x*g.y;s+=a*step(p.z,texture(uShadowMap,(t+o+.5)*uShadowTexel).r);k+=a;}
  return mix(1.,s/k,smoothstep(.004,.03,ed));}
// Baked light: how much open sky a place sees and from where, and the sunlight that walls and sand throw back.
vec4 seen;vec3 back;
void around(vec3 w,vec3 n){vec3 u=(w+n*.55-vec3(${LO.map(v => v.toFixed(1))}))/(${STEP}*vec3(${DIM.map(v => (v - 1).toFixed(1))}));
  vec3 e=min(u,1.-u);float in_=uVolOk*smoothstep(-.005,.02,min(e.x,min(e.y,e.z)));
  vec4 a=vec4(0.,.25,0.,.5);vec3 b=uSun*vec3(.040,.026,.016);
  if(in_>0.){vec3 v=(clamp(u,0.,1.)*(vec3(${DIM.map(v => v.toFixed(1))})-1.)+.5)/vec3(${DIM.map(v => v.toFixed(1))});vec4 q=texture(uVolSky,v);q.xyz=(q.xyz-.5)*.5;vec3 c=vec3(0);
    if(uBounce.x>0.){vec3 d=texture(uVolDay,v).rgb;c+=d*d*3.*uBounce.x;}if(uBounce.y>0.){vec3 d=texture(uVolSet,v).rgb;c+=d*d*3.*uBounce.y;}
    a=mix(a,q,in_);b=mix(b,c,in_);}
  float in2=smoothstep(.35,.08,a.w);seen=a;back=b*(1.+.75*in2)+uShade*.055*in2;}
float open_(vec3 d){return clamp(seen.w+2.*dot(seen.xyz,d),0.,1.);}
vec3 env(vec3 r,float ro){float o=open_(r);o=mix(smoothstep(.25,.75,o),o,ro);vec3 s=mix(air(normalize(vec3(r.x,max(r.y,.02),r.z))),uShade,ro*.7);return mix(back*1.4,s,o*smoothstep(-.25,.12,r.y));}
vec3 brdfE(vec3 f0,float ro,float nv){vec4 c=ro*vec4(-1.,-.0275,-.572,.022)+vec4(1.,.0425,1.04,-.04);float a=min(c.x*c.x,exp2(-9.28*nv))*c.x+c.y;vec2 ab=vec2(-1.04,1.04)*a+c.zw;return f0*ab.x+ab.y;}
float ggx(float nh,float a){float d=(nh*a*a-nh)*nh+1.;return a*a/(d*d+1e-6);}
void main(){
  float dist=length(uCam-vW);vec3 V=(uCam-vW)/dist;
  #if KIND==13
    {vec2 g=fract(vec2(vUv.x+vUv.y,vUv.x-vUv.y)*5.);if(min(min(g.x,g.y),min(1.-g.x,1.-g.y))>.075)discard;}
  #endif
  #if KIND==11
    vec4 tx=texture(map,vUv,-.8);if(tx.a<.5)discard;tx.rgb/=tx.a;
  #endif
  if(uPass==1){o0=vec4(0);o1=vec4(0);return;}
  if(vW.y<uClipY)discard;
  vec3 n=normalize(vN);if(!gl_FrontFacing)n=-n;vec3 ng=n;G=vec3(0);tw=pow(abs(n),vec3(5.));tw/=tw.x+tw.y+tw.z;
  vec3 c0=lin(vC),alb=c0,emi=vec3(0);float ro=.8,me=0.,spec=.04,thin=0.,coat=0.,fuzz=0.;vec3 P=vW;bool local=false;
  #if KIND==1
  { // sandstone: colour follows the same layers that were carved into the shape
    float s=vUv.x,h=vUv.y;vec3 q=P/s;float x=dot(P,vec3(.03,0.,.03))/s;
    float band=texture(uTileA,vec2(h*.105,x)).x,fine=texture(uTileA,vec2(h*.52+.3,x*2.)).x,m=tri(uTileA,q,.17,.05*s);
    vec3 c=mix(hex(112.,54.,38.),hex(160.,84.,56.),smoothstep(.26,.42,band));c=mix(c,hex(190.,120.,80.),smoothstep(.42,.50,band));c=mix(c,hex(146.,74.,52.),smoothstep(.50,.56,band));c=mix(c,hex(206.,150.,110.),smoothstep(.56,.68,band));
    c=mix(c,hex(216.,174.,136.),smoothstep(.5,.72,fine)*.45);c*=mix(.62,1.22,smoothstep(.3,.7,m));
    float d=tri(uTileA,P,.42,.055);
    #ifdef HI
    float g=tri(uTileA,P,1.9,.012)*.5+tri(uTileA,P,6.5,.0022)*.5;c*=.74+.52*g;
    #endif
    c*=.78+.44*d;G+=vec3(0.,(fine-.5)*.22,0.);
    float st=texture(uTileA,vec2((P.x+P.z)*.16/max(s,.8),P.y*.012/max(s,.8))).x;c=mix(c,hex(66.,42.,34.),smoothstep(.54,.74,st)*smoothstep(.55,.2,n.y)*.5);
    c=mix(c,hex(200.,146.,98.),smoothstep(.50,.92,n.y)*.72);alb=c*1.12;ro=.93;spec=.03;}
  #elif KIND==2
  {
    vec2 p=P.xz;float big=texture(uTileA,p*.021).x,mid=texture(uTileA,p*.11+.3).x;
    alb=mix(hex(184.,126.,78.),hex(213.,164.,114.),smoothstep(.3,.7,big*.6+mid*.4));
    float patch_=smoothstep(.34,.60,texture(uTileA,p*.030+.6).x)*smoothstep(.55,.9,n.y),far_=smoothstep(60.,14.,dist);vec2 w=p+(vec2(texture(uTileA,p*.045).x,texture(uTileA,p*.045+.37).x)-.5)*3.;
    vec4 r=texture(uTileB,w*.42);G+=vec3(r.y,0.,r.z)*.42*.030*patch_*far_;alb*=1.-(1.-r.x)*.16*patch_*far_;
    vec4 d=texture(uTileA,p*.27);G+=vec3(d.y,0.,d.z)*.27*.10;
    vec4 g=texture(uTileA,p*3.1);G+=vec3(g.y,0.,g.z)*3.1*.0032;float gr=texture(uTileA,p*9.).w;alb*=.86+.28*g.x;
    #ifdef HI
    alb*=mix(1.,.62+.76*gr,smoothstep(14.,2.,dist)*.55);ro=.95-.25*step(.74,gr)*smoothstep(6.,1.,dist);
    #else
    ro=.95;
    #endif
    fuzz=.12;}
  #elif KIND==3
  { // old lime plaster, rain stains, chips down to the brick
    alb=dull(c0,.78)*.84;float m=tri(uTileA,P,.085,.02),d=tri(uTileA,P,.6,.020),g=trw(uTileA,P,.9);alb*=mix(.66,1.14,smoothstep(.3,.68,m*.55+d*.45));
    float st=texture(uTileA,vec2((P.x+P.z)*.21,P.y*.016)).x;alb=mix(alb,alb*hex(150.,112.,86.)*1.6,smoothstep(.50,.72,st)*(1.-tw.y)*.55);
    float ck=trw(uTileB,P+d*.5,.11),on=smoothstep(.50,.58,trw(uTileA,P,.021)+m*.3-.12);float cr=(1.-smoothstep(.0,.014,ck))*on;
    float wear=smoothstep(.56,.74,trw(uTileA,P,.05));float chip=smoothstep(.675,.69,m*.45+d*.35+g*.22-.05+wear*.07);alb=mix(alb,hex(150.,100.,70.)*(.6+.8*g),chip*.85);G+=bumpD(n,-(chip*.011+cr*.006))*smoothstep(26.,10.,dist);alb*=1.-cr*.65;
    #ifdef HI
    tri(uTileA,P,3.2,.0035);
    #endif
    ro=mix(.9,.74,m);}
  #elif KIND==4
  { // worn flagstones with sand in the joints
    bool flat_=tw.y>.6;vec2 p=flat_?P.xz:vec2(P.x+P.z,P.y);vec2 w=p+(vec2(texture(uTileA,p*.05).x,texture(uTileA,p*.05+.4).x)-.5)*.9;
    float r=floor(w.y/.84),u=w.x/1.28+h11(r+3.)*5.,c=floor(u);vec2 f=vec2(fract(u)*1.28,fract(w.y/.84)*.84),e=min(f,vec2(1.28,.84)-f);float k=min(e.x,e.y),t=h21(vec2(c,r)),fw=fwidth(w.x)+fwidth(w.y);
    float j=1.-smoothstep(.012,.030+fw*.5,k);j*=smoothstep(.5,.12,fw);float m=tri(uTileA,P,.13,.03),d=tri(uTileA,P+t*3.7,.9,.010),g=trw(uTileA,P,1.7);
    alb=mix(hex(132.,94.,72.),hex(204.,164.,130.),clamp(t*.55+m*.75-.12,0.,1.));alb*=.72+.56*d;alb=mix(alb,hex(150.,110.,80.),max(j*.75,smoothstep(.50,.72,texture(uTileA,p*.038+.2).x)*.45));
    vec2 tl=(vec2(h11(t*91.),h11(t*57.))-.5)*.05;if(flat_)G+=vec3(tl.x,0.,tl.y);G+=bumpD(n,smoothstep(0.,.045,k)*.012)*smoothstep(22.,6.,dist);
    ro=mix(mix(.34,.66,smoothstep(.35,.62,m+g*.2)),.92,j);}
  #elif KIND==5
  {
    alb=dull(c0,.8)*.72;vec3 q=P*vec3(1.,.16,1.);if(abs(n.y)>.7)q=P.yxz*vec3(1.,.16,1.);float g=tri(uTileA,q,1.5,.012),d=tri(uTileA,P,.5,.01);alb*=mix(.62,1.22,smoothstep(.28,.74,g))*(.75+.5*d);ro=.62+.28*g;}
  #elif KIND==6 || KIND==13
  { // copper where the drawn colour is orange, painted iron elsewhere
    float cu=smoothstep(.12,.28,vC.r-vC.g),m=tri(uTileA,P,.55,.006),d=trw(uTileA,P,.42);float pat=smoothstep(.56,.68,m*.55+d*.5);
    vec3 a=mix(hex(150.,80.,52.),hex(226.,152.,112.),smoothstep(.3,.7,m));a=mix(a,hex(84.,136.,120.)*.8,pat*.75);
    float rust=smoothstep(.60,.70,m*.6+trw(uTileA,P,1.1)*.42);vec3 b=mix(c0*.62,hex(98.,54.,30.),rust*.8);
    alb=mix(b,a,cu);me=cu*(1.-pat*.9);ro=mix(mix(.46,.85,rust),mix(.24,.50,m)+pat*.3,cu);}
  #elif KIND==7
    alb=dull(c0,.85)*.62;ro=.62;thin=.55;n=normalize(mix(n,V,.12));
  #elif KIND==8
  {
    alb=dull(c0,.9)*.72;float m=tri(uTileA,P,.16,.10),d=tri(uTileA,P,1.2,.012);alb*=.66+.55*smoothstep(.25,.75,m*.6+d*.4);ro=.92;fuzz=.35;thin=.28;}
  #elif KIND==10
  { // machine shells: enamel paint, chipped at random, with dust in it
    vec3 q=vO;tw=pow(abs(vON),vec3(5.));tw/=tw.x+tw.y+tw.z+1e-4;float m=trw(uTileA,q,.9),d=tri(uTileA,q,.55,0.);float cu=smoothstep(.16,.28,vC.r-vC.g)*step(.25,vC.g);float chip=smoothstep(.78,.80,m*.6+d*.5);
    vec3 dust_=hex(176.,128.,88.);float du=smoothstep(.45,.75,d)*.28+smoothstep(.3,1.,n.y)*.14;alb=mix(c0*.86,mix(hex(150.,80.,52.),hex(226.,152.,112.),d),cu);alb=mix(alb,hex(120.,112.,106.),chip*.8);alb=mix(alb,dust_,du);
    me=max(cu*.95,chip*.8)*(1.-du);ro=mix(.34,.5,d)+du*.35;coat=(1.-cu)*(1.-chip)*(1.-du)*.8;G=vec3(0);}
  #elif KIND==11
    alb=lin(tx.rgb*vC)*.8*(.72+.5*texture(uTileA,vUv*.7).x);ro=.8;
  #elif KIND==12
    {alb=mix(vec3(.012,.016,.02),vec3(.4,.25,.1),uLamp);ro=.08;spec=.05;vec2 q=vW.xz*3.+vW.y*2.;emi=lin(vC)*uLamp*(2.3+1.2*vn(q));}
  #elif KIND==14
    {float r=length(vO);emi=lin(vC)*mix(1.25,2.2,uLamp);alb=vec3(.02);ro=.2;coat=.5;
     if(r>1.21&&r<1.24){vec3 d=vO/r;float a=atan(d.y,d.x),k=clamp(acos(d.z)/.45,0.,1.);vec2 c=vec2(cos(a),sin(a));float f=texture(uTileA,c*.42+k*.05).x*.55+texture(uTileA,c*1.35+k*.1).x*.45;
       vec3 i=mix(vec3(.004,.05,.055),vec3(.05,.55,.50),smoothstep(.34,.56,f));i=mix(i,vec3(.55,1.15,1.),smoothstep(.52,.72,f));i+=vec3(.25,.6,.5)*smoothstep(.55,.32,k)*.6;i*=1.-smoothstep(.80,1.,k)*.93;emi=i*1.25;ro=.05;}}
  #elif KIND==15
  { // people: 0 skin, 1 cloth, 2 leather, 3 hair, 4 eyes, 5 coarse cloth
    int k=int(vId*10.+.5);vec3 q=vO;alb=dull(c0,k==0?.70:.68)*(k==0?.86:.70);tw=pow(abs(vON),vec3(5.));tw/=tw.x+tw.y+tw.z+1e-4;
    if(k==0){float m=tri(uTileA,q,3.,0.),p=trw(uTileA,q,26.);alb*=.84+.30*m;alb=mix(alb,alb*vec3(1.12,.82,.78),smoothstep(.4,.7,m)*.4);ro=.44+.14*m;thin=-1.;G=vec3(0);alb*=.92+.16*p;}
    else if(k==3){alb*=.5+1.*h11(floor(vUv.x*977.));ro=.55;thin=.2;spec=.03;}
    else if(k==4){ro=.12;coat=.35;}
    else if(k==2){float m=tri(uTileA,q,3.,0.),p=trw(uTileA,q,9.);alb*=.6+.9*smoothstep(.25,.8,m*.6+p*.4);ro=.38+.34*m;G=vec3(0);}
    else{float m=tri(uTileA,q,1.1,0.),d=trw(uTileA,q,5.);alb*=.70+.55*(m*.6+d*.4);vec2 w=vec2(q.x+q.z,q.y)*(k==5?700.:1000.);float we=sin(w.x+w.y*.0)*sin(w.y),fw=fwidth(w.y)+fwidth(w.x);alb*=1.+.22*we*smoothstep(1.3,.35,fw);alb=mix(alb,hex(168.,122.,82.),smoothstep(.55,.0,q.y+(m-.5)*.5)*.45);ro=.93;fuzz=.35;G=vec3(0);}
  }
  #else
  {alb=dull(c0,.9)*.80;float d=tri(uTileA,P,.8,.008);alb*=.70+.6*d;ro=.78;}
  #endif
  G-=dot(G,n)*n;n=normalize(n-G);float nv=clamp(dot(n,V),.02,1.);
  around(vW,ng);
  #if KIND==9
  {
    vec2 lp=(vW.xz-uPool.xy)/uPool.z;vec2 fl=(texture(uFlow,lp*.5+.5).rg*2.-1.)*.5;float t=uTime*.45,f0=fract(t),f1=fract(t+.5),m=abs(f0*2.-1.);vec4 a=texture(uTileA,vW.xz*.16-fl*f0*.16),b=texture(uTileA,vW.xz*.16-fl*f1*.16+.3),d=texture(uTileA,vW.xz*.6+t*.03);
    vec2 g=mix(a.yz,b.yz,m)*.16*.10+d.yz*.6*.010;n=normalize(vec3(-g.x,1.,-g.y));float sh=shadow(vW,vec3(0,1,0));
    vec3 deep=mix(vec3(.012,.05,.055),vec3(.07,.15,.14),smoothstep(.55,1.,length(lp)))*(uSun*sh*.55+uShade*open_(vec3(0,1,0))+back);
    float fr=.02+.98*pow(1.-max(dot(n,V),0.),5.);vec3 rd=reflect(-V,n);rd.y=abs(rd.y);vec3 rf=air(rd);if(uReflectOn>.5){vec4 q=uReflectMat*vec4(vW,1.);vec4 rt=texture(uReflect,q.xy/q.w+n.xz*.10);rf=mix(rf,rt.rgb,rt.a);}
    vec3 H=normalize(uSunDir+V);vec3 col=mix(deep,rf,fr)+uSun*sh*ggx(max(dot(n,H),0.),.035)*.02;
    for(int i=0;i<${MAX_LIGHTS};i++){vec3 L=uLights[i].xyz-vW;float d2=dot(L,L);L/=sqrt(d2);col+=uLampCol*uLamp*ggx(max(dot(n,normalize(L+V)),0.),.06)*.12/(1.+d2*.1);}
    o0=vec4(col,1.);vec2 oe=normalize(mat3(viewMatrix)*vec3(0,1,0)).xy*.5+.5;o1=vec4(oe,vId,1.);return;}
  #endif
  float sh=uPass==0?shadow(vW,ng):1.,nl=dot(n,uSunDir),d1=max(nl,0.);
  vec3 f0=mix(vec3(spec),alb,me),dif=alb*(1.-me);float a=ro*ro;vec3 H=normalize(uSunDir+V);float nh=max(dot(n,H),0.),vh=max(dot(V,H),0.);
  vec3 F=f0+(1.-f0)*pow(1.-vh,5.);float vis_=.25/max(mix(d1*nv,1.,.0)*(1.-a)+a*.5*(d1+nv),.02);
  vec3 lit=dif*d1;if(thin>0.)lit=dif*(max(nl,0.)*(1.-thin*.4)+max(-nl,0.)*thin*1.3);else if(thin<0.)lit=dif*mix(vec3(d1),vec3(max((nl+.28)/1.28,0.),max((nl+.10)/1.10,0.),max((nl+.04)/1.04,0.)),.8);
  vec3 col=uSun*sh*(lit+F*ggx(nh,a)*vis_*d1*.318);
  if(coat>0.)col+=uSun*sh*ggx(nh,.02)*.0125*d1*coat;
  float op=open_(n);
  #if KIND==15
  float ao=vUv.y;op*=ao;back*=mix(ao,1.,.15);col*=mix(smoothstep(0.,.35,ao),1.,.4);
  #endif
 vec3 sk=mix(uShade*vec3(.95,.86,.74),uShade*1.06,n.y*.5+.5);vec3 amb=sk*op+back;
  if(thin>0.)amb+=sk*open_(-n)*thin*.35;
  col+=dif*amb;vec3 R=reflect(-V,n);col+=env(R,ro)*brdfE(f0,ro,nv);if(coat>0.)col+=env(R,.06)*(.04+.96*pow(1.-nv,5.))*coat;
  if(fuzz>0.)col+=dif*(uSun*sh*(.2+.8*max(dot(ng,uSunDir),0.))+amb)*fuzz*pow(1.-nv,3.)*.9;
  if(uLamp>0.)for(int i=0;i<${MAX_LIGHTS};i++){vec3 L=uLights[i].xyz-vW;float d2=dot(L,L),d=sqrt(d2),w=clamp(1.-pow(d/(uLights[i].w*1.9),4.),0.,1.);if(w>0.){L/=d;float q=w*w/(d2+.35);vec3 h=normalize(L+V);col+=uLampCol*uLamp*q*vec3(2.1,1.7,1.25)*(dif*max((dot(n,L)+.12)/1.12,0.)+f0*ggx(max(dot(n,h),0.),max(a,.03))*.12*max(dot(n,L),0.));}}
  if(uCore.w>0.){vec3 L=uCore.xyz-vW;float d2=dot(L,L),d=sqrt(d2);L/=d;float q=clamp(1.-pow(d/17.,4.),0.,1.)/(d2*.35+1.)*uCore.w;vec3 h=normalize(L+V);col+=vec3(.16,.85,.78)*q*(dif*(.15+.85*max(dot(n,L),0.))+f0*ggx(max(dot(n,h),0.),max(a,.04))*.10);}
  o0=vec4(col+emi,1.);
  vec3 vn_=normalize(vVN)*(gl_FrontFacing?1.:-1.);vec2 oe=vn_.xy/(abs(vn_.x)+abs(vn_.y)+abs(vn_.z));if(vn_.z<0.)oe=(1.-abs(oe.yx))*vec2(oe.x>=0.?1.:-1.,oe.y>=0.?1.:-1.);o1=vec4(oe*.5+.5,vId,0.);
}`;

/** Full-screen steps. VIEW is the shared depth and normal reader from picture.js. */
export const passes = (HEAD, VIEW) => ({
  comp: HEAD + VIEW + NOISE + SKY_REAL + /* glsl */`
uniform sampler2D tCol,tAo,tVol;uniform vec3 uCam,uFog,uFogFar;uniform float uTime,uAoOn,uVolOn;
void main(){vec3 c=texture(tCol,vUv).rgb;float d=texture(tDepth,vUv).r;vec3 D=(uInvView*vec4(vpos(vUv,1.),0.)).xyz,dir=normalize(D);float s=max(dot(dir,uSunDir),0.);
  vec3 col;if(d>=1.){col=sky(dir,uTime);float h=exp(-max(dir.y,0.)*13.);col=mix(col,uFogFar+uSun*.05*pow(s,6.),h*.55);}
  else{float z=lin(d);vec3 P=uCam+D*z;float L=length(P-uCam);col=c;
    if(uAoOn>.5){float a=texture(tAo,vUv).r;col*=mix(vec3(1.),a+(1.-a)*vec3(.22,.13,.08),.85);}
    // dusty air: thick near the canyon floor, thin above
    float y0=uCam.y,dy=P.y-y0,k=.045,H=exp(-max(y0+6.,0.)*k)*(abs(dy)>.02?(1.-exp(-dy*k))/(dy*k):1.);float f=1.-exp(-(max(L-5.,0.)*.0034*H+max(L-60.,0.)*.0009));
    vec3 fc=mix(uFog,uFogFar,smoothstep(60.,380.,L))+uSun*.085*pow(s,7.);col=mix(col,fc,min(f,.93));}
  if(uVolOn>.5)col+=texture(tVol,vUv).r*uSun*.105;
  o=vec4(col,1.);}`,
  tone: HEAD + /* glsl */`
uniform sampler2D tIn,tBloom;uniform float uExp;
vec3 agx(vec3 c){const mat3 A=mat3(.856627153315983,.137318972929847,.11189821299995,.0951212405381588,.761241990602591,.0767994186031903,.0482516061458583,.101439036467562,.811302368396859);
  const mat3 B=mat3(1.1271005818144368,-.1413297634984383,-.14132976349843826,-.11060664309660323,1.157823702216272,-.11060664309660294,-.016493938717834573,-.016493938717834257,1.2519364065950405);
  c=A*(mat3(.6274,.0691,.0164,.3293,.9195,.0880,.0433,.0113,.8956)*c);c=clamp((log2(max(c,1e-10))+12.47393)/16.5,0.,1.);vec3 x2=c*c,x4=x2*x2;
  c=15.5*x4*x2-40.14*x4*c+31.96*x4-6.868*x2*c+.4298*x2+.1191*c-.00232;
  c=pow(max(c,0.),vec3(1.42));c=mix(vec3(dot(c,vec3(.2126,.7152,.0722))),c,1.15);
  c=B*c;c=pow(max(c,0.),vec3(2.2));return clamp(mat3(1.6605,-.1246,-.0182,-.5876,1.1329,-.1006,-.0728,-.0083,1.1187)*c,0.,1.);}
void main(){vec3 c=texture(tIn,vUv).rgb+texture(tBloom,vUv).rgb*.045;c=agx(c*uExp);c=mix(c*12.92,1.055*pow(max(c,1e-5),vec3(1./2.4))-.055,step(.0031308,c));o=vec4(c,1.);}`,
  last: HEAD + /* glsl */`
uniform sampler2D tIn;uniform vec2 uPx;uniform float uFade,uTime;
float lu(vec3 c){return dot(c,vec3(.3,.59,.11));}vec3 g(vec2 u){return texture(tIn,u).rgb;}
void main(){vec3 c=g(vUv),n=g(vUv+uPx*vec2(0,1)),s=g(vUv-uPx*vec2(0,1)),e=g(vUv+uPx*vec2(1,0)),w=g(vUv-uPx*vec2(1,0));float m=lu(c),a=lu(g(vUv+uPx*vec2(-1,-1))),b=lu(g(vUv+uPx*vec2(1,-1))),d=lu(g(vUv+uPx*vec2(-1,1))),f=lu(g(vUv+uPx*vec2(1,1)));
  vec3 sharp=c+(c*4.-n-s-e-w)*.14;vec3 mn=min(c,min(min(n,s),min(e,w))),mx=max(c,max(max(n,s),max(e,w)));sharp=clamp(sharp,mn*.94,mx*1.06+.004);
  float lo=min(m,min(min(a,b),min(d,f))),hi=max(m,max(max(a,b),max(d,f)));float edge=smoothstep(.10,.22,hi-lo);
  if(edge>0.){vec2 r=vec2(-((a+b)-(d+f)),(a+d)-(b+f));float k=max((a+b+d+f)*.03,.008);r=clamp(r/(min(abs(r.x),abs(r.y))+k),-6.,6.)*uPx;vec3 A=.5*(g(vUv+r*(1./3.-.5))+g(vUv+r*(2./3.-.5))),B=A*.5+.25*(g(vUv+r*-.5)+g(vUv+r*.5));float l=lu(B);sharp=mix(sharp,(l<lo||l>hi)?A:B,edge);}
  vec2 v=vUv-.5;sharp*=1.-dot(v,v)*.34;float gr=fract(52.9829*fract(dot(gl_FragCoord.xy+mod(uTime*60.,64.)*5.588,vec2(.06711056,.00583715))))-.5;o=vec4((sharp+gr/190.)*uFade,1.);}`,
});

/** Draws the two repeating height tiles once, on the graphics card. */
export function makeTiles(r, size) {
  const gen = body => new THREE.ShaderMaterial({ glslVersion: THREE.GLSL3, depthTest: false, depthWrite: false, vertexShader: 'out vec2 u;void main(){u=position.xy*.5+.5;gl_Position=vec4(position.xy,0.,1.);}', fragmentShader: `precision highp float;in vec2 u;out vec4 o;${NOISE}
    vec2 hp(vec2 i,float p){return h22(mod(i,p)+.5);}float pv(vec2 x,float p){x*=p;vec2 i=floor(x),f=fract(x);f=f*f*f*(f*(f*6.-15.)+10.);float a=hp(i,p).x,b=hp(i+vec2(1,0),p).x,c=hp(i+vec2(0,1),p).x,d=hp(i+vec2(1,1),p).x;return mix(mix(a,b,f.x),mix(c,d,f.x),f.y);}
    float pf(vec2 x,float p,int n,float g){float s=0.,a=1.,t=0.;for(int i=0;i<n;i++){s+=a*pv(x+float(i)*.137,p);t+=a;a*=g;p*=2.;}return clamp((s/t-.5)*1.55+.5,0.,1.);}
    float cell(vec2 x,float p){x*=p;vec2 i=floor(x),f=fract(x),m=vec2(0),r;float d=9.;for(int a=-1;a<=1;a++)for(int b=-1;b<=1;b++){vec2 g=vec2(b,a),q=g+hp(i+g,p)-f;float e=dot(q,q);if(e<d){d=e;m=q;r=g;}}d=9.;for(int a=-2;a<=2;a++)for(int b=-2;b<=2;b++){vec2 g=r+vec2(b,a),q=g+hp(i+g,p)-f;if(dot(m-q,m-q)>1e-5)d=min(d,dot(.5*(m+q),normalize(q-m)));}return d;}
    ${body}
    void main(){float e=1./${size}.;float a=H(u);o=vec4(a,(H(u+vec2(e,0.))-H(u-vec2(e,0.)))/(2.*e),(H(u+vec2(0.,e))-H(u-vec2(0.,e)))/(2.*e),W(u));}` });
  const mk = m => { const t = new THREE.WebGLRenderTarget(size, size, { type: THREE.HalfFloatType, depthBuffer: false, generateMipmaps: true, minFilter: THREE.LinearMipmapLinearFilter, magFilter: THREE.LinearFilter, wrapS: THREE.RepeatWrapping, wrapT: THREE.RepeatWrapping, anisotropy: size > 600 ? 8 : 4 }); const s = new THREE.Scene(), q = new THREE.Mesh(new THREE.BufferGeometry().setAttribute('position', new THREE.BufferAttribute(new Float32Array([-1, -1, 0, 3, -1, 0, -1, 3, 0]), 3)), m); q.frustumCulled = false; s.add(q); r.setRenderTarget(t); r.render(s, new THREE.Camera()); r.setRenderTarget(null); m.dispose(); return t.texture; };
  U.uTileA.value = mk(gen('float H(vec2 x){return pf(x,8.,7,.52);}float W(vec2 x){return pf(x+.5,32.,5,.6);}'));
  U.uTileB.value = mk(gen('float H(vec2 x){float w=pf(x,3.,3,.5),t=x.x*3.+x.y*9.+(w-.5)*2.6;float s=fract(t);s=s<.68?s/.68:(1.-s)/.32;s=s*s*(3.-2.*s);return s*(.55+.45*pf(x,7.,2,.5));}float W(vec2 x){return cell(x+(vec2(pf(x,9.,4,.55),pf(x+.3,9.,4,.55))-.5)*.10,7.);}'));
}

/** Loads the baked light. Until it arrives, or if it cannot, open sky is assumed. */
export async function loadLight(base = 'real/') {
  const [W, H, D] = DIM, px = async f => { const im = new Image(); im.src = base + f; await im.decode(); const c = document.createElement('canvas'); c.width = im.width; c.height = im.height; const g = c.getContext('2d', { willReadFrequently: true }); g.drawImage(im, 0, 0); return g.getImageData(0, 0, c.width, c.height); };
  const [dir, sky, day, set] = await Promise.all(['light_dir.png', 'light_sky.png', 'light_day.png', 'light_sunset.png'].map(px));
  const cube = (a, alpha) => { const o = new Uint8Array(W * H * D * 4), lw = a.width; let k = 0; for (let z = 0; z < D; z++) for (let y = 0; y < H; y++) { let j = (((z >> 4) * H + y) * lw + (z & 15) * W) * 4; for (let x = 0; x < W; x++, j += 4) { o[k++] = a.data[j]; o[k++] = a.data[j + 1]; o[k++] = a.data[j + 2]; o[k++] = alpha ? alpha.data[j] : 255; } } const t = new THREE.Data3DTexture(o, W, H, D); t.format = THREE.RGBAFormat; t.minFilter = t.magFilter = THREE.LinearFilter; t.wrapS = t.wrapT = t.wrapR = THREE.ClampToEdgeWrapping; t.unpackAlignment = 4; t.needsUpdate = true; return t; };
  U.uVolSky.value = cube(dir, sky); U.uVolDay.value = cube(day); U.uVolSet.value = cube(set); U.uVolOk.value = 1;
}
export function emptyLight() { const t = new THREE.Data3DTexture(new Uint8Array([128, 255, 128, 128]), 1, 1, 1); t.needsUpdate = true; for (const k of ['uVolSky', 'uVolDay', 'uVolSet']) U[k].value ||= t; }
