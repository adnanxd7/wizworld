// The student, the townspeople and the mascot. Bodies are sculpted from soft solids, turned into a mesh, and bent by bones.
import * as THREE from '../vendor/three.module.js';
import { mat, KIND } from './look.js';
import { V, col, quads, sheet, pole } from './shapes.js';

const { min, max, hypot, sqrt, abs, sin, cos, PI } = Math;
const smin = (a, b, k) => { const h = max(k - abs(a - b), 0) / k; return min(a, b) - h * h * k * .25; };
const ell = (x, y, z, a, b, c) => { const k = hypot(x / a, y / b, z / c), q = hypot(x / (a * a), y / (b * b), z / (c * c)); return q < 1e-6 ? -min(a, b, c) : k * (k - 1) / q; };
const cap = (x, y, z, a, b, r0, r1) => { const dx = b[0] - a[0], dy = b[1] - a[1], dz = b[2] - a[2], px = x - a[0], py = y - a[1], pz = z - a[2], h = min(1, max(0, (px * dx + py * dy + pz * dz) / (dx * dx + dy * dy + dz * dz))); return hypot(px - dx * h, py - dy * h, pz - dz * h) - (r0 + (r1 - r0) * h); };
const rbox = (x, y, z, a, b, c, r) => { const qx = abs(x) - a + r, qy = abs(y) - b + r, qz = abs(z) - c + r; return hypot(max(qx, 0), max(qy, 0), max(qz, 0)) + min(max(qx, qy, qz), 0) - r; };

/** Surface nets: a smooth mesh around f < 0. */
function sculpt(f, lo, hi, c) {
  const nx = Math.ceil((hi[0] - lo[0]) / c) + 1, ny = Math.ceil((hi[1] - lo[1]) / c) + 1, nz = Math.ceil((hi[2] - lo[2]) / c) + 1, d = new Float32Array(nx * ny * nz), at = (i, j, k) => i + nx * (j + ny * k);
  for (let k = 0; k < nz; k++) for (let j = 0; j < ny; j++) for (let i = 0; i < nx; i++) d[at(i, j, k)] = f(lo[0] + i * c, lo[1] + j * c, lo[2] + k * c);
  const id = new Int32Array(nx * ny * nz).fill(-1), P = [];
  for (let k = 0; k < nz - 1; k++) for (let j = 0; j < ny - 1; j++) for (let i = 0; i < nx - 1; i++) {
    let s = 0, x = 0, y = 0, z = 0, m = 0; for (let e = 0; e < 8; e++) if (d[at(i + (e & 1), j + (e >> 1 & 1), k + (e >> 2))] < 0) m |= 1 << e; if (!m || m === 255) continue;
    for (let a = 0; a < 8; a++) for (const q of [1, 2, 4]) { if (a & q) continue; const b = a | q; if ((m >> a & 1) === (m >> b & 1)) continue; const da = d[at(i + (a & 1), j + (a >> 1 & 1), k + (a >> 2))], db = d[at(i + (b & 1), j + (b >> 1 & 1), k + (b >> 2))], t = da / (da - db); x += (a & 1) + (q === 1 ? t : 0); y += (a >> 1 & 1) + (q === 2 ? t : 0); z += (a >> 2) + (q === 4 ? t : 0); s++; }
    id[at(i, j, k)] = P.length / 3; P.push(lo[0] + (i + x / s) * c, lo[1] + (j + y / s) * c, lo[2] + (k + z / s) * c);
  }
  const I = [], quad = (a, b, c2, d2, fl) => { if (min(a, b, c2, d2) < 0) return; fl ? I.push(a, b, c2, a, c2, d2) : I.push(a, c2, b, a, d2, c2); };
  for (let k = 1; k < nz - 1; k++) for (let j = 1; j < ny - 1; j++) for (let i = 1; i < nx - 1; i++) { const o = d[at(i, j, k)] < 0; if (o !== d[at(i + 1, j, k)] < 0) quad(id[at(i, j - 1, k - 1)], id[at(i, j, k - 1)], id[at(i, j, k)], id[at(i, j - 1, k)], o); if (o !== d[at(i, j + 1, k)] < 0) quad(id[at(i - 1, j, k - 1)], id[at(i - 1, j, k)], id[at(i, j, k)], id[at(i, j, k - 1)], o); if (o !== d[at(i, j, k + 1)] < 0) quad(id[at(i - 1, j - 1, k)], id[at(i, j - 1, k)], id[at(i, j, k)], id[at(i - 1, j, k)], o); }
  const N = []; const e = c * .5; for (let i = 0; i < P.length; i += 3) { const x = P[i], y = P[i + 1], z = P[i + 2]; let a = f(x + e, y, z) - f(x - e, y, z), b = f(x, y + e, z) - f(x, y - e, z), g = f(x, y, z + e) - f(x, y, z - e); const l = hypot(a, b, g) || 1; N.push(a / l, b / l, g / l); }
  return { P, N, I };
}

// Bones: name, parent, joint position in the rest pose (facing +z).
const J = { hips: [null, 0, .88, 0], spine: ['hips', 0, 1.0, 0], chest: ['spine', 0, 1.14, 0], head: ['chest', 0, 1.31, 0], armL: ['chest', .155, 1.225, 0], foreL: ['armL', .215, .99, 0], handL: ['foreL', .25, .775, .02], armR: ['chest', -.155, 1.225, 0], foreR: ['armR', -.215, .99, 0], handR: ['foreR', -.25, .775, .02], legL: ['hips', .075, .84, 0], shinL: ['legL', .085, .47, .005], footL: ['shinL', .09, .10, 0], legR: ['hips', -.075, .84, 0], shinR: ['legR', -.085, .47, .005], footR: ['shinR', -.09, .10, 0], bag: ['hips', .19, .98, -.05] };
export const names = Object.keys(J), parentOf = n => J[n][0]; const tip = { hips: [0, .98, 0], spine: [0, 1.12, 0], chest: [0, 1.28, 0], head: [0, 1.6, 0], armL: [.215, .99, 0], foreL: [.25, .775, .02], handL: [.26, .68, .04], armR: [-.215, .99, 0], foreR: [-.25, .775, .02], handR: [-.26, .68, .04], legL: [.085, .47, .005], shinL: [.09, .10, 0], footL: [.095, .03, .14], legR: [-.085, .47, .005], shinR: [-.09, .10, 0], footR: [-.095, .03, .14], bag: [.2, .7, -.06] };
const seg = (p, n) => cap(p[0], p[1], p[2], J[n].slice(1), tip[n], 0, 0);

const sculpts = new Map();
/** opts: skin, hair, hairStyle(bob|bun|short|cap|scarf), top, belt, legs, boots, bag, robe, beard, glasses, apron, height */
export function person(o = {}) {
  o = { skin: 0xa9683f, hair: 0x2b2226, hairStyle: 'bob', top: 0x47507f, belt: 0x8f9470, legs: 0xd8bd97, boots: 0x6d4838, bag: null, robe: false, height: 1, detail: 1.45, ...o };
  const parts = []; const add = (key, color, bones, f, lo, hi, c = .017, id = null) => parts.push({ key, color: col(color), bones, f, lo, hi, c, id });
  const face = (x, y, z) => { let d = ell(x, y - 1.435, z - .012, .098, .128, .108); d = smin(d, ell(x, y - 1.375, z - .035, .062, .062, .070), .05); d = smin(d, ell(x, y - 1.418, z - .122, .013, .020, .016), .02); d = smin(d, cap(x, y, z, [0, 1.24, -.012], [0, 1.36, -.005], .046, .043), .03); return min(d, ell(abs(x) - .099, y - 1.43, z, .014, .028, .02)); };
  add('face', o.skin, ['head', 'chest'], face, [-.14, 1.2, -.14], [.14, 1.6, .17], .0125);
  add('eyes', 0x1c1418, ['head'], (x, y, z) => ell(abs(x) - .039, y - 1.442, z - .106, .0095, .0165, .012), [-.07, 1.41, .08], [.07, 1.475, .135], .0055, 1);
  add('brow', o.beard || o.hair, ['head'], (x, y, z) => cap(abs(x), y, z, [.022, 1.482, .112], [.056, 1.484, .098], .0055, .004), [-.08, 1.46, .07], [.08, 1.505, .14], .0055, 1);
  add('mouth', col(o.skin).multiplyScalar(.55), ['head'], (x, y, z) => cap(abs(x), y, z, [0, 1.366, .115], [.021, 1.371, .109], .0050, .0036), [-.045, 1.35, .08], [.045, 1.385, .13], .0045, 1);
  const cut = (x, y, z) => ell(x, y - 1.405, z - .15, .093, .098, .13);
  if (o.hairStyle === 'bob') add('hairbob', o.hair, ['head'], (x, y, z) => { let d = ell(x, y - 1.478, z + .014, .138, .130, .140); let l = ell(x, y - 1.375, z + .045, .150, .095, .098); l = smin(l, ell(abs(x) - .102, y - 1.372, z + .012, .046, .092, .070), .05); d = smin(d, l, .055); const face = ell(x + .012, y - 1.375, z - .135, .098, .118 - .25 * (x + .012) * 0, .125); d = max(d, -smin(face, ell(x + .02, y - 1.455, z - .165, .062, .058, .075), .03)); return max(d, -(y - 1.292 + .010 * sin(x * 36 + z * 17) + max(0, -z) * .10)); }, [-.2, 1.25, -.2], [.2, 1.64, .17], .0145);
  if (o.hairStyle === 'bun') add('hairbun', o.hair, ['head'], (x, y, z) => { let d = ell(x, y - 1.465, z + .012, .121, .125, .132); d = max(d, -cut(x, y, z)); return min(d, ell(x, y - 1.612, z + .06, .062, .058, .062)); }, [-.16, 1.3, -.18], [.16, 1.7, .16], .015);
  if (o.hairStyle === 'short') add('hairshort', o.hair, ['head'], (x, y, z) => { let d = ell(x, y - 1.475, z + .018, .117, .122, .126) + .006 * sin(x * 60) * sin(y * 55) * sin(z * 58); return max(d, -cut(x, y, z)); }, [-.16, 1.32, -.18], [.16, 1.63, .16], .014);
  if (o.hairStyle === 'cap') { add('hairlow', o.hair, ['head'], (x, y, z) => max(max(ell(x, y - 1.45, z + .02, .114, .12, .122), -cut(x, y, z)), y - 1.49), [-.15, 1.3, -.17], [.15, 1.52, .16], .014); add('capt', o.cap || 0x3f4a86, ['head'], (x, y, z) => min(max(ell(x, y - 1.475, z + .006, .124, .112, .134), 1.482 - y), rbox(x, y - 1.492, z - .15, .075, .009, .065, .009)), [-.16, 1.46, -.17], [.16, 1.62, .24], .013); }
  if (o.hairStyle === 'scarf') add('scarf', o.cap || 0x4c6fae, ['head', 'chest'], (x, y, z) => max(smin(ell(x, y - 1.475, z + .012, .126, .127, .136), ell(x, y - 1.37, z + .06, .11, .11, .09), .05), -cut(x, y, z)), [-.17, 1.22, -.19], [.17, 1.64, .16], .015);
  if (o.beard) add('beard', o.beard, ['head'], (x, y, z) => max(ell(x, y - 1.36, z - .05, .078, .085, .082), -ell(x, y - 1.415, z - .15, .06, .055, .09)), [-.11, 1.25, -.05], [.11, 1.46, .16], .0125);
  if (o.glasses) add('glasses', 0x3a2d33, ['head'], (x, y, z) => { const r = hypot(abs(x) - .042, y - 1.44); return min(hypot(r - .027, z - .121) - .0045, cap(abs(x), y, z, [.069, 1.444, .118], [.1, 1.448, .02], .004, .004)); }, [-.12, 1.4, 0], [.12, 1.48, .14], .0055);
  // arms
  const arm = (x, y, z) => { const X = abs(x); let d = cap(X, y, z, [.155, 1.215, 0], [.215, .99, 0], .046, .038); d = smin(d, cap(X, y, z, [.215, .99, 0], [.25, .79, .02], .038, .027), .02); d = smin(d, ell(X - .257, y - .735, z - .028, .021, .048, .033), .02); return smin(d, cap(X, y, z, [.25, .755, .045], [.245, .715, .072], .012, .009), .012); };
  add('arms', o.skin, ['armL', 'foreL', 'handL', 'armR', 'foreR', 'handR'], arm, [-.32, .65, -.08], [.32, 1.29, .11], .0135);
  // top
  const hem = o.robe ? .30 : .665, flare = o.robe ? .21 : .195;
  const torso = (x, y, z) => {
    let d = ell(x, y - 1.17, z + .002, .150, .13, .092); d = smin(d, cap(x, y, z, [-.105, 1.225, -.004], [.105, 1.225, -.004], .052, .052), .06); d = smin(d, ell(x, y - 1.02, z, .118, .12, .086), .08);
    const t = min(1, max(0, (.98 - y) / (.98 - hem))), rx = .118 + (flare - .118 + .012) * t, rz = .088 + (flare * .78 - .088) * t, e = (hypot(x / rx, z / rz) - 1) * rz; const pt = o.robe ? 0 : .075 * (1 - min(1, abs(x) / .15)); let s = max(e, y - 1.0, hem - pt - y); d = smin(d, s, .035); d = min(d, max(ell(x, y - .84, z, .168, .20, .128), y - .97, .74 - y));
    const X = abs(x); let sl = max(cap(X, y, z, [.145, 1.225, 0], [.205, 1.035, 0], .056, .068), 1.075 - y + (X - .19) * .28); if (o.robe) sl = cap(X, y, z, [.145, 1.225, 0], [.238, .86, .012], .056, .062); d = smin(d, sl, .035); return max(d, -(hypot(x, z + .006) - .052 + max(0, 1.262 - y) * 3)); };
  add('top' + o.robe, o.top, o.robe ? ['hips', 'spine', 'chest', 'armL', 'foreL', 'armR', 'foreR', 'legL', 'legR'] : ['hips', 'spine', 'chest', 'armL', 'armR', 'legL', 'legR'], torso, [-.33, hem - .11, -.2], [.33, 1.31, .2], .0155);
  add('belt', o.belt, ['hips', 'spine'], (x, y, z) => { const e = (hypot(x / .124, z / .096) - 1) * .096; return max(abs(e) - .011, abs(y - .972) - .019); }, [-.16, .93, -.13], [.16, 1.01, .13], .011, .7);
  if (o.apron) add('apron', o.apron, ['hips', 'spine', 'chest', 'legL', 'legR'], (x, y, z) => max(torso(x, y, z) - .012, -z + .02, abs(x) - (y > 1 ? .085 : .12), y - 1.2, .72 - y), [-.17, .6, 0], [.17, 1.25, .2], .015, .66);
  // legs
  if (!o.robe) add('legs', o.legs, ['hips', 'legL', 'shinL', 'legR', 'shinR'], (x, y, z) => { const X = abs(x); let d = smin(cap(X, y, z, [.066, .86, 0], [.086, .5, .008], .088, .084), cap(X, y, z, [.086, .5, .008], [.09, .24, -.004], .084, .072), .04); d = smin(d, ell(X - .09, y - .235, z, .074, .055, .076), .03); d = max(d, .17 - y); return min(d, smin(ell(x, y - .86, z, .135, .10, .10), d, .02)); }, [-.21, .14, -.13], [.21, .98, .13], .0165);
  add('boots', o.boots, ['shinL', 'footL', 'shinR', 'footR'], (x, y, z) => { const X = abs(x) - .092; let d = cap(X, y, z, [0, .2, -.005], [0, .07, -.01], .043, .046); d = smin(d, ell(X, y - .045, z - .045, .046, .05, .105), .035); return max(d, .004 - y); }, [-.17, -.01, -.09], [.17, .27, .18], .0135);
  add('soles', 0x3b2a2c, ['footL', 'footR'], (x, y, z) => max(ell(abs(x) - .092, y - .03, z - .04, .051, .05, .116), y - .024, .0 - y), [-.17, -.01, -.1], [.17, .04, .18], .011, .3);
  if (o.shawl) add('shawl', o.shawl, ['chest', 'armL', 'armR', 'spine'], (x, y, z) => { let d = ell(x, y - 1.225, z, .215, .085, .135); d = max(d, -(ell(x, y - 1.31, z - .02, .07, .09, .07))); return smin(d, cap(x, y, z, [.05, 1.2, .11], [.07, .92, .125], .035, .045), .03); }, [-.25, .85, -.17], [.25, 1.33, .2], .0155, .52);
  // a short travelling cape over the shoulders, open at the front
  if (o.cape) add('cape', o.cape, ['chest', 'spine'], (x, y, z) => {
    const t = max(0, (1.27 - y) / .46), rx = .085 + .165 * sqrt(min(1, t * 2.2)) + .055 * t, rz = .075 + .085 * sqrt(min(1, t * 2.2)) + .075 * t, a = Math.atan2(x, -z), fold = 1 + .05 * t * sin(a * 7);
    const e = (hypot(x / (rx * fold), (z + .012) / (rz * fold)) - 1) * rz; return max(e, y - 1.30, .80 + .05 * abs(sin(a * 1.5 + .4)) - y, z - .015 - max(0, y - 1.16) * 1.4); }, [-.36, .74, -.30], [.36, 1.34, .2], .0135, .58);
  if (o.cape) add('collar', o.cape, ['chest'], (x, y, z) => { const q = hypot(x / .088, (z - .004) / .092) - 1, d = hypot(q * .09, y - 1.285 + z * .12); return d - .026; }, [-.15, 1.22, -.15], [.15, 1.35, .16], .0125, .58);
  if (o.bag) {
    add('bag', o.bag, ['bag'], (x, y, z) => { const a = x - .185, b = z + .075; return rbox(a * .82 - b * .57 * 0 - 0, y - .775, b, .062, .108, .118, .026); }, [.08, .64, -.23], [.30, .91, .08], .0125, .42);
    add('flap', col(o.bag).multiplyScalar(1.07), ['bag'], (x, y, z) => { const a = x - .188, b = z + .075; return max(rbox(a, y - .79, b, .079, .108, .126, .03), .775 - y - .02 * cos(b * 18)); }, [.08, .73, -.23], [.30, .92, .08], .0125, .46);
    add('strap', col(o.bag).multiplyScalar(1.04), ['chest', 'spine', 'bag'], (x, y, z) => { // a band around the body, from the left hip to the right shoulder
      const a = [.175, .885], b = [-.095, 1.285], L = hypot(b[0] - a[0], b[1] - a[1]), tx = (b[0] - a[0]) / L, ty = (b[1] - a[1]) / L; const s = (x - a[0]) * tx + (y - a[1]) * ty, w = -(x - a[0]) * ty + (y - a[1]) * tx; const t = torso(x, y, z); return max(abs(t - .008) - .0085, abs(w) - .020, -s, s - L - .035); }, [-.2, .85, -.17], [.26, 1.34, .17], .0105, .48);
  }
  const P = [], N = [], C = [], X = [], SI = [], SW = [], I = [];
  for (const p of parts) {
    const key = p.key + o.detail; let m = sculpts.get(key); if (!m) sculpts.set(key, m = sculpt(p.f, p.lo, p.hi, p.c > .011 ? p.c * o.detail : p.c)); const base = P.length / 3, id = p.id ?? (.05 + (parts.indexOf(p) * .137) % .8);
    for (let i = 0; i < m.P.length; i += 3) {
      const v = [m.P[i], m.P[i + 1], m.P[i + 2]]; P.push(...v); N.push(m.N[i], m.N[i + 1], m.N[i + 2]); C.push(p.color.r, p.color.g, p.color.b); X.push(id, p.key === 'cape' ? max(0, 1.12 - v[1]) * .09 : 0);
      let w = p.bones.map(b => [names.indexOf(b), 1 / (seg(v, b) + .012) ** 5]); if (v[0] > .03) w = w.map(([b, k]) => [b, names[b].endsWith('R') ? k * .001 : k]); if (v[0] < -.03) w = w.map(([b, k]) => [b, names[b].endsWith('L') ? k * .001 : k]); w.sort((a, b) => b[1] - a[1]); w = w.slice(0, 4); const s = w.reduce((a, b) => a + b[1], 0); for (let k = 0; k < 4; k++) { SI.push(w[k] ? w[k][0] : 0); SW.push(w[k] ? w[k][1] / s : 0); }
    }
    for (const q of m.I) I.push(base + q);
  }
  const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute(P, 3)); g.setAttribute('normal', new THREE.Float32BufferAttribute(N, 3)); g.setAttribute('aCol', new THREE.Float32BufferAttribute(C, 3)); g.setAttribute('aX', new THREE.Float32BufferAttribute(X, 2)); g.setAttribute('uv', new THREE.Float32BufferAttribute(new Float32Array(P.length / 3 * 2), 2)); g.setAttribute('skinIndex', new THREE.Uint16BufferAttribute(SI, 4)); g.setAttribute('skinWeight', new THREE.Float32BufferAttribute(SW, 4)); g.setIndex(I);
  const bones = {}, list = names.map(n => { const b = new THREE.Bone(); b.name = n; bones[n] = b; const [p, x, y, z] = J[n]; if (p) { b.position.set(x - J[p][1], y - J[p][2], z - J[p][3]); bones[p].add(b); } else b.position.set(x, y, z); return b; });
  const mesh = new THREE.SkinnedMesh(g, mat(KIND.SKIN)); mesh.add(bones.hips); mesh.updateMatrixWorld(true); mesh.bind(new THREE.Skeleton(list)); mesh.frustumCulled = false;
  mesh.userData.tris = I.length / 3; const root = new THREE.Group(); root.add(mesh); root.scale.set(o.height * .9, o.height * 1.08, o.height * .9); bones.head.scale.set(.9, .82, .9); return new Actor(root, bones, mesh);
}

export class Actor {
  constructor(root, b, mesh) { this.root = root; this.b = b; this.mesh = mesh; this.ph = 0; this.sp = 0; this.t = Math.random() * 9; this.lean = 0; this.pose = 'idle'; this.w = {}; this.lookY = 0; this.step = null; this.reach = 0; this.hip = .88; }
  /** speed in m/s; the walk comes from the real speed, so feet do not slide much. */
  update(dt, speed = 0, turn = 0) {
    const b = this.b; this.t += dt; this.sp += (speed - this.sp) * (1 - Math.exp(-10 * dt)); const s = this.sp, run = min(1, max(0, (s - 2.4) / 2.4)), go = min(1, s / 1.1), stride = 1.25 + run * 1.35; const was = this.ph; this.ph += s / stride * PI * dt * 1.0; const p = this.ph; if (go > .3 && Math.floor(was / PI + .15) !== Math.floor(p / PI + .15)) this.step?.(run);
    const A = (.42 + run * .42) * go, k = (x, y = 0, z = 0) => [x, y, z], set = (n, r) => b[n].rotation.set(r[0], r[1], r[2]); const br = sin(this.t * 1.7) * .018 * (1 - go);
    for (const [L, sg] of [['L', 1], ['R', -1]]) {
      const q = p + (sg > 0 ? 0 : PI), sw = sin(q); const bend = max(0, sin(q - 1.05 + .0)) * 0; const lift = max(0, cos(q)); // the leg swings forward while cos > 0
      set('leg' + L, k(-sw * A - run * .18 * go - lift * .16 * go, 0, sg * .015)); set('shin' + L, k((.10 + lift * (.72 + run * .85) + max(0, -sw) * run * .3) * go + .03)); set('foot' + L, k((-.10 * lift + max(0, -sw) * .38 - max(0, sw) * .12) * go));
      const as = -sin(q); set('arm' + L, k(as * -1 * (-.40 - run * .45) * -1 * go * 1 + br, 0, sg * (.05 + run * .10 * go + .02))); set('fore' + L, k(-(.14 + run * 1.15 * go + max(0, as) * .22 * go), 0, 0)); set('hand' + L, k(0, 0, 0));
    }
    b.hips.position.y = this.hip - .018 * go * (1 + run) * cos(p * 2) - .015 * run - br * .1; b.hips.rotation.set(0, sin(p) * .10 * go, cos(p) * .025 * go); this.lean += ((turn * -.05) * go - this.lean) * (1 - Math.exp(-6 * dt)); b.spine.rotation.set(.03 * go + run * .13, -sin(p) * .10 * go, this.lean); b.chest.rotation.set(run * .06 + br, -sin(p) * .10 * go, 0); b.head.rotation.set(-run * .13 - br, sin(p) * .07 * go + this.lookY, -this.lean * .6); b.bag.rotation.set(sin(p * 2 + .6) * .06 * go * (1 + run), 0, .05 + abs(sin(p)) * .07 * go * (1 + run));
    if (this.pose === 'write' && go < .1) { const t = sin(this.t * 3.1) * .04; set('armR', k(-.65 + t, 0, .12)); set('foreR', k(-1.0, 0, .3)); set('armL', k(-.6, 0, -.1)); set('foreL', k(-1.05, 0, -.35)); b.head.rotation.x = .28; b.spine.rotation.x = .1; }
    if (this.pose === 'talk') { const t = sin(this.t * 2.3), u = sin(this.t * 1.6 + 1); set('armR', k(-.35 + t * .12, 0, -.12)); set('foreR', k(-1.15 + u * .22, 0, .1)); }
    if (this.pose === 'chat') { const t = sin(this.t * 1.3); set('armL', k(-.28, 0, .1)); set('foreL', k(-1.3 + t * .15, 0, -.5)); b.head.rotation.y = t * .1; }
    if (this.reach > .001) { const r = this.reach; b.armR.rotation.x = b.armR.rotation.x * (1 - r) - 1.25 * r; b.foreR.rotation.x = b.foreR.rotation.x * (1 - r) - .35 * r; }
  }
}

/** The Kanan mascot: a soft blue peak with a green corner, two eyes and white wings. */
export function mascot() {
  const g = new THREE.Group(), body = new THREE.Group(); g.add(body);
  const flat = (geo, c, id, kind = KIND.SKIN) => { const n = geo.attributes.position.count, k = col(c), a = new Float32Array(n * 3), x = new Float32Array(n * 2); for (let i = 0; i < n; i++) { a.set([k.r, k.g, k.b], i * 3); x[i * 2] = id; } geo.setAttribute('aCol', new THREE.BufferAttribute(a, 3)); geo.setAttribute('aX', new THREE.BufferAttribute(x, 2)); return new THREE.Mesh(geo, mat(kind)); };
  // rounded three-corner outline with a notch below, as a soft solid
  const tri = (x, y) => { const pts = [[0, .175], [.15, -.14], [0, -.075], [-.15, -.14]]; let d = 1e9, s = 1; for (let i = 0, j = 3; i < 4; j = i++) { const [ax, ay] = pts[i], [bx, by] = pts[j], ex = bx - ax, ey = by - ay, wx = x - ax, wy = y - ay, h = min(1, max(0, (wx * ex + wy * ey) / (ex * ex + ey * ey))); d = min(d, hypot(wx - ex * h, wy - ey * h)); if ((ay > y) !== (by > y) && x < (bx - ax) * (y - ay) / (by - ay) + ax) s = -s; } return s * d; };
  const f = (x, y, z) => { const d = tri(x, y) - .005, w = abs(z) - .030; return hypot(max(d, 0), max(w, 0)) + min(max(d, w), 0) - .052; };
  const m = sculpt(f, [-.27, -.26, -.13], [.27, .30, .13], .0135), geo = new THREE.BufferGeometry(); geo.setAttribute('position', new THREE.Float32BufferAttribute(m.P, 3)); geo.setAttribute('normal', new THREE.Float32BufferAttribute(m.N, 3)); geo.setAttribute('uv', new THREE.Float32BufferAttribute(new Float32Array(m.P.length / 3 * 2), 2)); geo.setIndex(m.I);
  body.add(flat(geo, 0x3f4f9e, .2));
  // green corner: the lower right of the face, a shade proud of the body
  for (const s of [1]) { const m2 = sculpt((x, y, z) => max(f(x, y, z) - .0035, (x - .055) * -.93 + (y + .02) * .36, (y - .03) * .75 + (x - .10) * .75 - .03, .02 - z), [-.02, -.25, 0], [.27, .1, .13], .0095), q = new THREE.BufferGeometry(); q.setAttribute('position', new THREE.Float32BufferAttribute(m2.P, 3)); q.setAttribute('normal', new THREE.Float32BufferAttribute(m2.N, 3)); q.setAttribute('uv', new THREE.Float32BufferAttribute(new Float32Array(m2.P.length / 3 * 2), 2)); q.setIndex(m2.I); body.add(flat(q, 0xb9dc3f, .45)); }
  const eyes = new THREE.Group(); for (const s of [-1, 1]) { const e = flat(new THREE.SphereGeometry(1, 14, 10), 0xffffff, 1); e.scale.set(.021, .036, .012); e.position.set(s * .036, .035, .080); eyes.add(e); } body.add(eyes);
  const wings = []; for (const s of [-1, 1]) { const w = new THREE.Group(); w.position.set(s * .095, .045, -.01); for (let i = 0; i < 3; i++) { const L = [.25, .205, .15][i], h = [.052, .046, .04][i]; const e = flat(new THREE.SphereGeometry(1, 16, 10), 0xfaf6f2, .8 + i * .05); e.scale.set(L * .5, h * .62, .014); e.position.set(s * L * .47, [.062, .018, -.022][i], -i * .006); e.rotation.z = s * [.42, .28, .12][i]; w.add(e); } body.add(w); wings.push(w); }
  const o = { root: g, body, eyes, wings, t: 0, blink: 2, happy: 0, update(dt, v = 0) { this.t += dt; const t = this.t; body.position.y = sin(t * 2.1) * .055; const f2 = sin(t * (9 + v * 1.5)) * .42; wings[0].rotation.z = -f2; wings[1].rotation.z = f2; wings[0].rotation.y = .25; wings[1].rotation.y = -.25; body.rotation.x = min(.45, v * .07); this.blink -= dt; eyes.scale.y = this.blink < .12 ? .12 : 1; if (this.blink < 0) this.blink = 1.5 + Math.random() * 3.5; if (this.happy > 0) { this.happy -= dt; body.rotation.y = (1 - max(0, this.happy)) * PI * 2; if (this.happy <= 0) body.rotation.y = 0; } } };
  g.traverse(x => { x.frustumCulled = false; }); return o;
}
