// The machines: drones, the Core, power cells, lanterns and memory shards.
import * as THREE from '../vendor/three.module.js';
import { KIND } from './look.js';
import { Builder, V, T, box, lathe, pole, col } from './shapes.js';
const K = KIND, { PI, sin, cos, min, max, exp } = Math;
/** Makes a small movable thing out of parts: [kind, geometry, colour, place]. Copies share the same shape. */
const kits = new Map();
function kit(name, fn) { if (!kits.has(name)) { const B = new Builder(), g = new THREE.Group(); fn((kind, geo, c, m = null, id = null) => B.add(name, kind, geo, c, m, { id })); B.build(g); kits.set(name, g); } const c = kits.get(name).clone(); c.traverse(m => { m.frustumCulled = false; }); return c; }
const ball = (r, a = 20, b = 14) => new THREE.SphereGeometry(r, a, b), ring = (R, r, a = 40) => new THREE.TorusGeometry(R, r, 8, a);
const TEAL = 0x8ff0e0, AMBER = 0xffb35c;

const STRIPES = [0x46518f, 0xb9dc3f, 0xd9805f, 0x5a93c8];
export class Drone {
  constructor(stripe = 0) {
    this.root = new THREE.Group(); this.body = new THREE.Group(); this.root.add(this.body);
    this.body.add(kit('drone' + stripe % 4, add => {
      add(K.SKIN, lathe([[0, -.15], [.13, -.145], [.215, -.09], [.245, 0], [.225, .09], [.14, .16], [0, .185]], 44), 0xf6ead4, null, .1);
      add(K.SKIN, lathe([[.236, -.052], [.256, -.03], [.256, .03], [.236, .052]], 44), STRIPES[stripe % 4], null, .3);
      const v = ball(1); add(K.SKIN, v, 0x2c2740, T(0, .015, .160, 0, 0, 0, V(.13, .1, .13)), .55);
      for (const s of [-1, 1]) { add(K.SKIN, pole(V(s * .2, .03, 0), V(s * .33, .07, 0), .024), 0x3a447c, null, .42); add(K.SKIN, ring(.145, .026, 26), 0x46518f, T(s * .47, .08, 0, 0, PI / 2), .7); add(K.SKIN, new THREE.CylinderGeometry(.13, .13, .012, 22), 0xd9cbb8, T(s * .47, .08, 0), .82); add(K.SKIN, ball(.038, 12, 8), 0xd9805f, T(s * .47, .098, 0), .9); }
      for (const s of [-1, 1]) { add(K.SKIN, pole(V(s * .09, -.12, 0), V(s * .13, -.24, .0), .017), 0x3a447c, null, .42); add(K.SKIN, pole(V(s * .13, -.24, 0), V(s * .085, -.32, 0), .017), 0x3a447c, null, .42); }
      add(K.SKIN, pole(V(.07, .15, -.06), V(.1, .31, -.09), .011), 0x3a447c, null, .42); add(K.SKIN, ball(.03, 10, 8), 0xd9805f, T(.1, .32, -.09), .95);
    }));
    this.eyes = {}; for (const [k, c] of [['ok', TEAL], ['lost', AMBER]]) { const e = kit('eye' + k, add => add(K.LIVE, ball(1, 18, 12), c)); e.scale.set(.05, .062, .02); e.position.set(0, .018, .286); this.body.add(e); this.eyes[k] = e; }
    this.shut = kit('eyeshut', add => add(K.SKIN, box(.1, .014, .02), 0xb7a9a0)); this.shut.position.set(0, .012, .286); this.body.add(this.shut);
    this.v = V(); this.goal = null; this.speed = 2; this.t = stripe * 1.7; this.spin = 0; this.yaw = 0; this.hold = null; this.blink = 2 + stripe; this.mood = 'ok'; this.path = [];
  }
  get p() { return this.root.position; }
  put(x, y, z) { this.p.set(x, y, z); this.v.set(0, 0, 0); this.goal = null; this.done?.(); this.done = null; return this; }
  /** Flies to a place; the promise is kept on arrival. */
  to(q, speed = 2) { this.done?.(); this.goal = q.isVector3 ? q.clone() : V(...q); this.speed = speed; return new Promise(r => { this.done = r; }); }
  take(o) { this.hold = o; } drop() { const o = this.hold; this.hold = null; return o; }
  update(dt) {
    this.t += dt; const t = this.t, p = this.p, awake = this.mood !== 'off';
    if (this.goal) { const d = this.goal.clone().sub(p), l = d.length(); if (l < .06) { this.v.multiplyScalar(exp(-8 * dt)); if (this.done) { const r = this.done; this.done = null; r(); } } const want = d.multiplyScalar(l > 1e-4 ? min(this.speed, l * 3.2) / l : 0); this.v.lerp(want, 1 - exp(-5 * dt)); p.addScaledVector(this.v, dt); }
    const s = Math.hypot(this.v.x, this.v.z); if (this.look) this.face = Math.atan2(this.look.x - p.x, this.look.z - p.z); else if (s > .35) this.face = Math.atan2(this.v.x, this.v.z);
    if (this.spin) this.yaw += this.spin * dt; else if (this.face !== undefined) { const a = this.face - this.yaw; this.yaw += Math.atan2(sin(a), cos(a)) * (1 - exp(-6 * dt)); }
    this.body.rotation.set(awake ? min(.42, s * .075) : 0, 0, awake ? sin(t * 1.7) * .05 + (this.spin ? .22 : 0) : 0); this.body.position.y = awake ? sin(t * 2.3) * .045 : 0; this.root.rotation.y = this.yaw;
    this.blink -= dt; if (this.blink < -.12) this.blink = 2 + (t * 7.3 % 3); const shut = !awake || this.blink < 0; this.shut.visible = shut; this.eyes.ok.visible = !shut && this.mood === 'ok'; this.eyes.lost.visible = !shut && this.mood === 'lost';
    if (this.hold) { this.hold.position.set(p.x, p.y + this.body.position.y - (this.hold.grip || .32), p.z); this.hold.rotation.y = this.yaw; }
  }
}

/** The Core: a great eye. Shut while it sleeps; it opens and follows the player once it is awake. */
export class Core {
  constructor() {
    const R = 1.2; this.root = new THREE.Group(); this.eye = new THREE.Group(); this.root.add(this.eye); this.open = 0; this.want = 0; this.t = 0;
    this.eye.add(kit('coreball', add => { add(K.SKIN, ball(R, 40, 28), 0xf6ead4, null, .1); add(K.SKIN, new THREE.SphereGeometry(R + .012, 40, 8, 0, PI * 2, 0, .62).rotateX(PI / 2), 0x3a447c, null, .4); add(K.SKIN, new THREE.SphereGeometry(R + .034, 32, 4, 0, PI * 2, 0, .17).rotateX(PI / 2), 0x241f38, null, .8); }));
    this.iris = kit('coreiris', add => add(K.LIVE, new THREE.SphereGeometry(R + .024, 40, 8, 0, PI * 2, 0, .45).rotateX(PI / 2), TEAL)); this.iris.children[0].renderOrder = 1; this.eye.add(this.iris);
    this.lids = [1, -1].map(s => { const l = kit('lid' + s, add => { add(K.SKIN, new THREE.SphereGeometry(R + (s > 0 ? .075 : .05), 40, 14, 0, PI * 2, s > 0 ? 0 : PI / 2, PI / 2), 0x46518f, null, s > 0 ? .25 : .65); }); this.root.add(l); return l; });
    this.rings = [[1.72, .055, 0xd9805f], [1.98, .045, 0xf6ead4]].map(([a, b, c], i) => { const r = kit('ring' + i, add => { add(K.SKIN, ring(a, b, 64), c, null, .3 + i * .3); for (let k = 0; k < 3 + i; k++) { const q = k / (3 + i) * PI * 2; add(K.SKIN, box(.2, .2, .2, { b: .04 }), 0x46518f, T(cos(q) * a, sin(q) * a - .1, 0), .9); } }); this.root.add(r); return r; });
  }
  update(dt, look) {
    this.t += dt; this.open += (this.want - this.open) * (1 - exp(-2.2 * dt)); const o = this.open, t = this.t += dt * o * .6; this.iris.visible = o > .04;
    this.lids[0].rotation.x = -o * .86; this.lids[1].rotation.x = o * .72; this.root.position.y = this.y + sin(t * .9) * .04 * o;
    if (look && o > .3) { const p = this.root.position, a = Math.atan2(look.x - p.x, look.z - p.z), b = Math.atan2(p.y - look.y - 1.4, Math.hypot(look.x - p.x, look.z - p.z)); this.eye.rotation.y += (max(-.6, min(.6, a)) - this.eye.rotation.y) * (1 - exp(-3 * dt)); this.eye.rotation.x += (max(-.3, min(.35, b)) - this.eye.rotation.x) * (1 - exp(-3 * dt)); }
    this.rings[0].rotation.set(sin(t * .7) * .16, cos(t * .6) * .16, t * .35); this.rings[1].rotation.set(cos(t * .5) * .1, sin(t * .45) * .1, -t * .22);
  }
}
/** A power cell: empty (grey), cracked (orange, bigger) or full (blue). */
export function cell(k) {
  const c = { grey: 0xa9a2a6, orange: 0xe08a4a, blue: 0x4f8fd8 }[k], g = kit('cell' + k, add => { add(K.SKIN, lathe([[0, 0], [.13, 0], [.15, .03], [.15, .10], [.12, .12], [0, .12]], 20), 0x3a447c, null, .2); add(k === 'blue' ? K.LIVE : K.SKIN, new THREE.CylinderGeometry(.115, .115, .26, 20).translate(0, .25, 0), k === 'blue' ? 0x6fb4ff : c, null, .5); add(K.SKIN, lathe([[0, .38], [.12, .38], [.15, .40], [.15, .47], [.13, .5], [0, .5]], 20), 0x3a447c, null, .8); add(K.SKIN, pole(V(0, .5, 0), V(0, .58, 0), .04), 0xd9805f, null, .9); if (k !== 'blue') for (const s of [-1, 0, 1]) add(K.SKIN, box(.012, .2, .012), 0x2c2740, T(Math.sin(s * .9) * .118, .15, Math.cos(s * .9) * .118, s * .9, 0, k === 'orange' ? .35 * (s || 1) : 0), .05); });
  if (k === 'orange') g.scale.setScalar(1.35); g.grip = k === 'orange' ? .98 : .82; return g;
}
/** A paper lantern on a cord. */
export function lantern(green) {
  const g = kit('lantern' + +green, add => { add(K.LIVE, lathe(Array.from({ length: 13 }, (_, i) => { const a = i / 12 * PI; return [sin(a) * .205, -cos(a) * .2 - .01]; }), 30), green ? 0xb6e04a : 0xffc04e, null, .3); for (const y of [-.2, .17]) add(K.SKIN, new THREE.CylinderGeometry(.095, .095, .05, 16), 0x3a447c, T(0, y, 0), .8); });
  g.cord = kit('cord', add => add(K.SKIN, new THREE.CylinderGeometry(.013, .013, 1, 6).translate(0, .5, 0), 0x3a447c)); g.cord.position.y = .19; g.cord.visible = false; g.add(g.cord); g.grip = .52; g.green = green;
  g.hang = top => { g.cord.visible = !!top; if (top) g.cord.scale.set(1, max(.1, top - g.position.y - .19), 1); }; return g;
}
/** A lost piece of the Core's memory. */
export function shard() { return kit('shard', add => { add(K.LIVE, new THREE.OctahedronGeometry(.17).scale(1, 1.4, 1), TEAL, null, .4); add(K.SKIN, ring(.31, .022, 36), 0x46518f, T(0, 0, 0, 0, 1.2), .8); }); }
/** Water on the ground, for a drone that does not stop. */
export function puddle() { return kit('puddle', add => { const s = new THREE.Shape(); for (let i = 0; i <= 40; i++) { const a = i / 40 * PI * 2, r = 1 + sin(a * 3 + 1) * .09 + sin(a * 5) * .06; i ? s.lineTo(cos(a) * r, sin(a) * r) : s.moveTo(cos(a) * r, sin(a) * r); } add(K.FLAT, new THREE.ExtrudeGeometry(s, { depth: .03, bevelEnabled: false }).rotateX(-PI / 2), 0x86cfd2, null, .5); }); }
/** Dark, wet earth around the tree. */
export function soil() { return kit('soil', add => add(K.FLAT, new THREE.CylinderGeometry(1, 1, .04, 30), 0x6a3f3a, null, .5)); }
