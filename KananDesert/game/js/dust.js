// Particles: footstep puffs, dust in the light, wind-blown sand, water drops, fireflies.
import * as THREE from '../vendor/three.module.js';
import { U } from './look.js';
const N = 520;
export class Dust {
  constructor() {
    this.scene = new THREE.Scene(); const g = this.g = new THREE.BufferGeometry(); this.p = new Float32Array(N * 3); this.c = new Float32Array(N * 4); this.s = new Float32Array(N); this.v = new Float32Array(N * 3); this.life = new Float32Array(N); this.max = new Float32Array(N).fill(1); this.kind = new Uint8Array(N); this.base = new Float32Array(N * 4); this.i = 0;
    g.setAttribute('position', new THREE.BufferAttribute(this.p, 3)); g.setAttribute('aC', new THREE.BufferAttribute(this.c, 4)); g.setAttribute('aS', new THREE.BufferAttribute(this.s, 1));
    const ud = this.scene.userData = { depth: { value: null }, res: { value: new THREE.Vector2() }, nf: { value: new THREE.Vector2() } };
    const m = new THREE.ShaderMaterial({ glslVersion: THREE.GLSL3, transparent: true, depthTest: false, depthWrite: false, uniforms: { tD: ud.depth, uRes: ud.res, uNF: ud.nf, uGain: this.gain = { value: 1 } },
      vertexShader: 'in vec4 aC;in float aS;uniform vec2 uRes;out vec4 vC;out float vZ;void main(){vec4 p=viewMatrix*vec4(position,1.);vZ=-p.z;vC=aC;gl_Position=projectionMatrix*p;gl_PointSize=clamp(aS*projectionMatrix[1][1]*uRes.y*.5/max(vZ,.2),1.5,uRes.y*.12);}',
      fragmentShader: 'precision highp float;in vec4 vC;in float vZ;out vec4 o;uniform sampler2D tD;uniform vec2 uRes,uNF;uniform float uGain;void main(){float d=length(gl_PointCoord-.5);float a=smoothstep(.5,.40,d);float z=texture(tD,gl_FragCoord.xy/uRes).r*2.-1.;float s=2.*uNF.x*uNF.y/(uNF.y+uNF.x-z*(uNF.y-uNF.x));a*=smoothstep(0.,.22,s-vZ)*smoothstep(.3,.8,vZ);if(a<.01)discard;o=vec4(vC.rgb*uGain,vC.a*a*(uGain<1.?.55:1.));}' });
    const q = new THREE.Points(g, m); q.frustumCulled = false; this.scene.add(q); this.acc = {};
  }
  add(k, x, y, z, vx, vy, vz, size, r, g, b, a, life) { const i = this.i = (this.i + 1) % N, j = i * 3; this.p[j] = x; this.p[j + 1] = y; this.p[j + 2] = z; this.v[j] = vx; this.v[j + 1] = vy; this.v[j + 2] = vz; this.s[i] = size; this.base.set([r, g, b, a], i * 4); this.life[i] = this.max[i] = life; this.kind[i] = k; }
  every(k, rate, dt, f) { let a = (this.acc[k] || 0) + rate * dt; while (a > 1) { a--; f(); } this.acc[k] = a; }
  puff(p, run) { const n = 2 + run * 3; for (let i = 0; i < n; i++) this.add(0, p.x + (Math.random() - .5) * .2, p.y + .06, p.z + (Math.random() - .5) * .2, (Math.random() - .5) * .5, .25 + Math.random() * .3, (Math.random() - .5) * .5, .10 + Math.random() * .12, .98, .78, .56, .55, .5 + Math.random() * .3); }
  burst(p, r, g, b) { for (let i = 0; i < 26; i++) { const a = Math.random() * 6.28, s = .8 + Math.random() * 1.8; this.add(3, p.x, p.y, p.z, Math.cos(a) * s, 1 + Math.random() * 2, Math.sin(a) * s, .05 + Math.random() * .05, r, g, b, .95, .7 + Math.random() * .5); } }
  update(dt, cam, w) {
    const R = Math.random, l = U.uSun.value, C = cam.position;
    if (w.hall) this.every('mote', 34, dt, () => this.add(1, C.x + (R() - .5) * 14, .5 + R() * 5, -12 + (R() - .5) * 14, (R() - .5) * .12, .03 - R() * .07, (R() - .5) * .12, .022 + R() * .02, l.r * 1.1, l.g * 1.0, l.b * .82, .75, 5));
    else this.every('sand', w.dune ? 36 : 12, dt, () => { const x = C.x + (R() - .7) * 26, z = C.z + (R() - .5) * 30; this.add(2, x, w.ground(x, z) + .1 + R() * (w.dune ? .5 : 2), z, 2.2 + R() * 2, .1, -.6 + R() * .3, .03 + R() * .03, l.r, l.g * .82, l.b * .62, .6, 2.4); });
    if (w.spout && C.distanceTo(w.spout) < 26) this.every('drop', 40, dt, () => this.add(3, w.spout.x + (R() - .5) * .3, .46, w.spout.z + .02 + (R() - .5) * .3, (R() - .5) * 1.1, .9 + R(), (R() - .5) * 1.1, .035, .86, .97, .95, .85, .45));
    if (U.uStars.value > .5 && !w.hall) this.every('fly', 9, dt, () => { const x = C.x + (R() - .5) * 18, z = C.z + (R() - .5) * 18; this.add(4, x, w.ground(x, z) + .4 + R() * 1.8, z, (R() - .5) * .5, (R() - .5) * .2, (R() - .5) * .5, .045, 2.2, 1.7, .6, 1, 5); });
    for (let i = 0; i < N; i++) { if (this.life[i] <= 0) { this.c[i * 4 + 3] = 0; continue; } this.life[i] -= dt; const j = i * 3, t = this.life[i] / this.max[i], k = this.kind[i]; if (k === 3) this.v[j + 1] -= 5.5 * dt; if (k === 0) { this.s[i] += dt * .25; this.v[j] *= 1 - 3 * dt; this.v[j + 2] *= 1 - 3 * dt; } if (k === 4) this.v[j] += Math.sin(this.life[i] * 5 + i) * dt * .8; this.p[j] += this.v[j] * dt; this.p[j + 1] += this.v[j + 1] * dt; this.p[j + 2] += this.v[j + 2] * dt; const f = Math.min(1, t * 3, (1 - t) * 6); this.c[i * 4] = this.base[i * 4]; this.c[i * 4 + 1] = this.base[i * 4 + 1]; this.c[i * 4 + 2] = this.base[i * 4 + 2]; this.c[i * 4 + 3] = this.base[i * 4 + 3] * f * (k === 4 ? .5 + .5 * Math.sin(this.life[i] * 4) : 1); }
    for (const a of ['position', 'aC', 'aS']) this.g.attributes[a].needsUpdate = true;
  }
}
