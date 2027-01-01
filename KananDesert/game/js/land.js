// Realistic shapes: the game's rocks cut finer and carved into sandstone layers, and real leaves in place of leaf cards.
// Works on the finished world, so places, paths and walls stay exactly where they are.
import * as THREE from '../vendor/three.module.js';
import { KIND, mat } from './look.js';

const h3 = (x, y, z) => { let n = Math.imul(x, 374761393) ^ Math.imul(y, 668265263) ^ Math.imul(z, 1274126177); n = Math.imul(n ^ n >>> 13, 1274126177); return ((n ^ n >>> 16) >>> 0) / 4294967296; };
/** Smooth 3D noise, 0 to 1. */
export function n3(x, y, z) {
  const i = Math.floor(x), j = Math.floor(y), k = Math.floor(z); let a = x - i, b = y - j, c = z - k; a = a * a * (3 - 2 * a); b = b * b * (3 - 2 * b); c = c * c * (3 - 2 * c);
  const l = (p, q, t) => p + (q - p) * t, e = (v, w) => l(h3(i, j + v, k + w), h3(i + 1, j + v, k + w), a); return l(l(e(0, 0), e(1, 0), b), l(e(0, 1), e(1, 1), b), c);
}
const fbm = (x, y, z, o) => { let s = 0, a = .5, t = 0; for (let i = 0; i < o; i++) { s += a * n3(x, y, z); t += a; x = x * 2.03 + 17; y = y * 2.03 + 9; z = z * 2.03 + 5; a *= .5; } return s / t; };
const ss = (a, b, x) => { x = Math.min(1, Math.max(0, (x - a) / (b - a))); return x * x * (3 - 2 * x); };

/** Height of a point counted in rock layers. The same number places the ledges here and the colours in the shader. */
const layerAt = (x, y, z, s) => y / s + (fbm(x / s * .16, y / s * .16, z / s * .16, 2) - .5) * 2.2 + (fbm(x / s * .9, y / s * .9, z / s * .9, 2) - .5) * .35;
function carve(x, y, z, s, h) {
  const ledge = ss(.36, .64, fbm(x / s * .1, h * 2.4, z / s * .1, 2)), big = fbm(x / s * .55, y / s * .55, z / s * .55, 3), small = fbm(x / s * 4, y / s * 4, z / s * 4, 2), crack = Math.abs(fbm(x / s * .6 + 40, y / s * .18, z / s * .6, 2) - .5);
  return ledge * .22 + big * .46 + small * .08 + Math.min(crack, .05) * 2.2 - .44;
}
// How far a spot is from where the player can walk.
const reach = (x, y, z) => { const cz = Math.max(-40, Math.min(104, z)), hw = cz > 32 ? 10 : 26, dx = Math.max(0, Math.abs(x - (cz < 0 ? 12 : 0)) - hw); return Math.hypot(dx, z - cz, Math.max(0, y - 6) * .7); };

/** Joins a soup of triangles, splits every edge that is too long for its distance, and carves it. */
function rock(src, fine) {
  const P = src.attributes.position, U = src.attributes.uv, C = src.attributes.aCol, map = new Map(), pos = [], band = [], col = [], tri = [];
  for (let i = 0; i < P.count; i++) { const x = P.getX(i), y = P.getY(i), z = P.getZ(i), k = Math.round(x * 500) + '_' + Math.round(y * 500) + '_' + Math.round(z * 500); let v = map.get(k); if (v === undefined) { map.set(k, v = band.length); pos.push(x, y, z); band.push(U.getX(i)); col.push(C.getX(i), C.getY(i), C.getZ(i)); } tri.push(v); }
  let I = tri; const want = (a, b) => { const x = (pos[a * 3] + pos[b * 3]) / 2, y = (pos[a * 3 + 1] + pos[b * 3 + 1]) / 2, z = (pos[a * 3 + 2] + pos[b * 3 + 2]) / 2; return Math.max(Math.min(.24 * fine, band[a] * .22 * fine), reach(x, y, z) * .023 * fine); };
  for (let pass = 0; pass < 7; pass++) {
    const mid = new Map(), cut = (a, b) => { const k = a < b ? a * 4194304 + b : b * 4194304 + a; let m = mid.get(k); if (m !== undefined) return m; const L = Math.hypot(pos[a * 3] - pos[b * 3], pos[a * 3 + 1] - pos[b * 3 + 1], pos[a * 3 + 2] - pos[b * 3 + 2]); m = -1; if (L > want(a, b) * 1.5) { m = band.length; for (let q = 0; q < 3; q++) { pos.push((pos[a * 3 + q] + pos[b * 3 + q]) / 2); col.push((col[a * 3 + q] + col[b * 3 + q]) / 2); } band.push((band[a] + band[b]) / 2); } mid.set(k, m); return m; };
    const J = [], n0 = band.length;
    for (let t = 0; t < I.length; t += 3) {
      let a = I[t], b = I[t + 1], c = I[t + 2]; if (a === b || b === c || a === c) continue; let x = cut(a, b), y = cut(b, c), z = cut(c, a); const n = (x >= 0) + (y >= 0) + (z >= 0);
      if (!n) J.push(a, b, c); else if (n === 3) J.push(a, x, z, x, b, y, z, y, c, x, y, z);
      else { while (n === 1 ? x < 0 : x >= 0) { [a, b, c] = [b, c, a];[x, y, z] = [y, z, x]; } if (n === 1) J.push(a, x, c, x, b, c); else J.push(a, b, y, a, y, z, z, y, c); }
    }
    I = J; if (band.length === n0) break;
  }
  const n = band.length, p = new Float32Array(pos), idx = new Uint32Array(I), g = new THREE.BufferGeometry(); g.setIndex(new THREE.BufferAttribute(idx, 1)); g.setAttribute('position', new THREE.BufferAttribute(p, 3)); g.computeVertexNormals();
  const N = g.attributes.normal.array, uv = new Float32Array(n * 2), ac = new Float32Array(col), ax = new Float32Array(n * 2);
  for (let i = 0; i < n; i++) { const j = i * 3, s = band[i] * 1.45, x = p[j], y = p[j + 1], z = p[j + 2], h = layerAt(x, y, z, s), d = carve(x, y, z, s, h) * s * .8; uv[i * 2] = s; uv[i * 2 + 1] = h; for (let q = 0; q < 3; q++) p[j + q] += N[j + q] * d; }
  g.computeVertexNormals(); g.setAttribute('uv', new THREE.BufferAttribute(uv, 2)); g.setAttribute('aCol', new THREE.BufferAttribute(ac, 3)); g.setAttribute('aX', new THREE.BufferAttribute(ax, 2)); return g;
}

/** Every flat leaf card turns into a loose spray of small leaves. */
function leaves(src, many) {
  const P = src.attributes.position, X = src.attributes.aX, C = src.attributes.aCol, out = { p: [], n: [], c: [], x: [], u: [] }; let seed = 7; const R = () => (seed = Math.imul(seed ^ seed >>> 15, 2246822519) + 0x6D2B79F5 | 0, ((seed ^ seed >>> 13) >>> 0) / 4294967296), G = () => (R() + R() + R() - 1.5) * 1.15;
  const c = new THREE.Vector3(), a = new THREE.Vector3(), b = new THREE.Vector3(), d = new THREE.Vector3(), u = new THREE.Vector3(), w = new THREE.Vector3(), v = new THREE.Vector3();
  for (let t = 0; t + 5 < P.count; t += 6) {
    c.set(0, 0, 0); for (let i = 0; i < 6; i++) c.add(v.fromBufferAttribute(P, t + i)); c.divideScalar(6); let r = 0; for (let i = 0; i < 6; i++) r = Math.max(r, c.distanceTo(v.fromBufferAttribute(P, t + i)));
    const n = Math.round(Math.min(900, 300 * r * r + 24) * many), sz = (.05 + .035 * Math.min(1.4, r)) / Math.sqrt(Math.max(.35, many)), sway = X.getY(t), id = X.getX(t);
    for (let i = 0; i < n; i++) {
      a.copy(c).add(v.set(G() * r * .95, G() * r * .48, G() * r * .95)); d.set(G(), G() * .7 + .15, G()).normalize(); u.crossVectors(d, v.set(G(), G(), G())).normalize(); w.crossVectors(u, d); if (w.y < 0) w.negate(); w.lerp(v.copy(a).sub(c).normalize().add(v.y < 0 ? new THREE.Vector3() : v), .35).normalize();
      const L = sz * (.7 + R() * .7), q = [[-.5, 0], [0, .24], [.5, 0], [-.5, 0], [.5, 0], [0, -.24]], tone = .72 + R() * .5, yel = R();
      for (const [e, f] of q) { b.copy(a).addScaledVector(d, e * L * 1.6).addScaledVector(u, f * L * 1.6); out.p.push(b.x, b.y, b.z); out.n.push(w.x, w.y, w.z); out.c.push((C.getX(t) + yel * .08) * tone, C.getY(t) * tone, C.getZ(t) * tone * (1 - yel * .3)); out.x.push(id, sway); out.u.push(0, 0); }
    }
  }
  const g = new THREE.BufferGeometry(); for (const [k, n, s] of [['position', 'p', 3], ['normal', 'n', 3], ['aCol', 'c', 3], ['aX', 'x', 2], ['uv', 'u', 2]]) g.setAttribute(k, new THREE.Float32BufferAttribute(out[n], s)); return g;
}

/** Stones on the sand, made once and placed many times. */
function stones(ground, n) {
  const g0 = new THREE.IcosahedronGeometry(1, 2), P = g0.attributes.position, v = new THREE.Vector3(); for (let i = 0; i < P.count; i++) { v.fromBufferAttribute(P, i); const k = .62 + .62 * fbm(v.x * 1.3 + 5, v.y * 1.3, v.z * 1.3, 2); P.setXYZ(i, v.x * k, v.y * k * .66, v.z * k); } g0.computeVertexNormals();
  const p = [], nn = [], c = [], x = [], u = [], M = new THREE.Matrix4(), NM = new THREE.Matrix3(), Q = new THREE.Quaternion(), E = new THREE.Euler(); let s = 99; const R = () => (s = Math.imul(s ^ s >>> 15, 2246822519) + 0x6D2B79F5 | 0, ((s ^ s >>> 13) >>> 0) / 4294967296);
  for (let i = 0; i < n; i++) { const X = -20 + R() * 42, Z = 35 + R() * 70, r = .014 + .15 * R() ** 6; if (Math.abs(X) < 1.4 && r > .05) continue; M.compose(v.set(X, ground(X, Z) + r * .12, Z), Q.setFromEuler(E.set(R() * .5, R() * 6.3, R() * .5)), new THREE.Vector3(r, r * (.7 + R() * .5), r * (.7 + R() * .6))); NM.getNormalMatrix(M); const t = .75 + R() * .5, step = r < .03 ? 2 : 1;
    for (let k = 0; k < P.count; k++) { v.fromBufferAttribute(P, k).applyMatrix4(M); p.push(v.x, v.y, v.z); v.fromBufferAttribute(g0.attributes.normal, k).applyMatrix3(NM).normalize(); nn.push(v.x, v.y, v.z); c.push(.72 * t, .46 * t, .36 * t); x.push(R() * 0, 0); u.push(.35, 2 + i % 7); } }
  const g = new THREE.BufferGeometry(); for (const [k, a, q] of [['position', p, 3], ['normal', nn, 3], ['aCol', c, 3], ['aX', x, 2], ['uv', u, 2]]) g.setAttribute(k, new THREE.Float32BufferAttribute(a, q)); return g;
}

/** Builds the realistic land beside the drawn one. Returns a switch between the two. */
export async function buildLand(scene, ground, { fine = 1, leaf = 1, pebbles = 260 } = {}, tick = () => 0) {
  const swap = [], list = scene.children.filter(o => o.isMesh && /\|(1|7)$/.test(o.name)); let i = 0;
  for (const o of list) { const k = +o.name.split('|')[1], far = /^(far|edge)/.test(o.name); const g = k === KIND.ROCK ? rock(o.geometry, fine * (/^edge/.test(o.name) ? 1.9 : /^gate/.test(o.name) ? 1.3 : far ? 1.1 : 1)) : leaves(o.geometry, leaf); const m = new THREE.Mesh(g, o.material); m.name = 'real:' + o.name; m.visible = false; scene.add(m); swap.push([o, m]); await tick(++i / (list.length + 1)); }
  const s = new THREE.Mesh(stones(ground, pebbles), mat(KIND.ROCK)); s.name = 'real:stones'; s.visible = false; scene.add(s); swap.push([null, s]);
  return { swap, show(real) { for (const [a, b] of swap) { if (a) a.visible = !real; b.visible = real; } }, tris: swap.reduce((t, [, m]) => t + (m.geometry.index ? m.geometry.index.count : m.geometry.attributes.position.count) / 3, 0) };
}
