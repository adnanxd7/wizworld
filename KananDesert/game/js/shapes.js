// Shape helpers and the Builder, which gathers thousands of small shapes into a few large meshes.
import * as THREE from '../vendor/three.module.js';
import { mat, KIND } from './look.js';
export const V = (x, y, z) => new THREE.Vector3(x, y, z);
export const col = h => new THREE.Color(h);
export function rng(seed) { let a = seed * 2654435761 >>> 0 || 1; return () => { a |= 0; a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }
const h2 = (x, y) => { const s = Math.sin(x * 127.1 + y * 311.7) * 43758.5453; return s - Math.floor(s); };
export function noise(x, y) { const i = Math.floor(x), j = Math.floor(y); let f = x - i, g = y - j; f = f * f * (3 - 2 * f); g = g * g * (3 - 2 * g); const a = h2(i, j), b = h2(i + 1, j), c = h2(i, j + 1), d = h2(i + 1, j + 1); return a + (b - a) * f + (c - a) * g + (a - b - c + d) * f * g; }
export const smooth = (a, b, x) => { x = Math.min(1, Math.max(0, (x - a) / (b - a))); return x * x * (3 - 2 * x); };
export const lerp = (a, b, k) => a + (b - a) * k;

/** Transform: position, turn around y, optional tilt x/z and scale. */
export function T(x = 0, y = 0, z = 0, ry = 0, rx = 0, rz = 0, s = 1) { return new THREE.Matrix4().compose(V(x, y, z), new THREE.Quaternion().setFromEuler(new THREE.Euler(rx, ry, rz, 'YXZ')), typeof s === 'number' ? V(s, s, s) : s); }

export class Builder {
  constructor() { this.b = new Map(); this.n = 0; this.base = new THREE.Matrix4(); }
  /** Runs fn with everything it adds moved by m. */
  at(m, fn) { const o = this.base; this.base = o.clone().multiply(m); fn(); this.base = o; }
  add(zone, kind, geo, color, m = null, { id = null, sway = null } = {}) {
    const key = zone + '|' + kind; let b = this.b.get(key); if (!b) this.b.set(key, b = { p: [], n: [], u: [], c: [], x: [] });
    if (geo.index) geo = geo.toNonIndexed(); const M = m ? this.base.clone().multiply(m) : this.base, N = new THREE.Matrix3().getNormalMatrix(M), P = geo.attributes.position, Q = geo.attributes.normal, W = geo.attributes.uv, v = V(), c = color.isColor ? color : col(color); id ??= (this.n++ * 0.618034 + .137) % 1; id = .02 + id * .96;
    const flip = M.determinant() < 0; const GC = geo.attributes.aCol;
    for (let k = 0; k < P.count; k++) {
      const i = flip ? k - k % 3 + 2 - k % 3 : k; v.fromBufferAttribute(P, i).applyMatrix4(M); b.p.push(v.x, v.y, v.z); v.fromBufferAttribute(Q, i).applyMatrix3(N).normalize(); b.n.push(v.x, v.y, v.z);
      b.u.push(W ? W.getX(i) : 0, W ? W.getY(i) : 0); if (GC) b.c.push(GC.getX(i), GC.getY(i), GC.getZ(i)); else b.c.push(c.r, c.g, c.b); b.x.push(id, sway ? (typeof sway === 'number' ? sway : sway(W.getX(i), W.getY(i))) : 0);
    }
  }
  build(scene) {
    for (const [key, b] of this.b) { const kind = +key.split('|')[1], g = new THREE.BufferGeometry(); const s = (n, a, k) => g.setAttribute(n, new THREE.Float32BufferAttribute(a, k)); s('position', b.p, 3); s('normal', b.n, 3); s('uv', b.u, 2); s('aCol', b.c, 3); s('aX', b.x, 2); const m = new THREE.Mesh(g, mat(kind)); m.name = key; scene.add(m); }
    this.b.clear();
  }
}

/** Builds a flat-sided shape from quads: [a,b,c,d] counter-clockwise from outside, uv in metres. */
export function quads(list) {
  const p = [], n = [], u = []; const e = V(), f = V(), N = V();
  for (const [a, b, c, d, uv] of list) { e.subVectors(b, a); f.subVectors(d, a); N.crossVectors(e, f); if (N.lengthSq() < 1e-10) { N.subVectors(c, a).cross(f); N.negate().negate(); } N.normalize(); const w = e.length(), h = f.length(), q = uv || [0, 0, w, 0, w, h, 0, h]; const vs = [a, b, c, d]; for (const i of [0, 1, 2, 0, 2, 3]) { p.push(vs[i].x, vs[i].y, vs[i].z); n.push(N.x, N.y, N.z); u.push(q[i * 2], q[i * 2 + 1]); } }
  const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute(p, 3)); g.setAttribute('normal', new THREE.Float32BufferAttribute(n, 3)); g.setAttribute('uv', new THREE.Float32BufferAttribute(u, 2)); return g;
}
/** A box standing on y=0. tw/td shrink the top; b cuts the edges so that light catches them. */
export function box(w, h, d, { tw = 1, td = 1, b = 0 } = {}) {
  w /= 2; d /= 2; const W = w * tw, D = d * td; const ring = (y, a, c, k) => k ? [V(-a + k, y, c), V(a - k, y, c), V(a, y, c - k), V(a, y, -c + k), V(a - k, y, -c), V(-a + k, y, -c), V(-a, y, -c + k), V(-a, y, c - k)] : [V(-a, y, c), V(a, y, c), V(a, y, -c), V(-a, y, -c)];
  const rs = b ? [ring(0, w, d, b), ring(h - b, lerp(w, W, 1 - b / h), lerp(d, D, 1 - b / h), b), ring(h, W - b, D - b, b * .5)] : [ring(0, w, d, 0), ring(h, W, D, 0)], q = [];
  for (let i = 0; i + 1 < rs.length; i++) { const A = rs[i], B = rs[i + 1]; let u = 0; for (let k = 0; k < A.length; k++) { const l = (k + 1) % A.length, L = A[k].distanceTo(A[l]); q.push([A[k], A[l], B[l], B[k], [u, A[k].y, u + L, A[k].y, u + L, B[k].y, u, B[k].y]]); u += L; } }
  const t = rs[rs.length - 1]; if (b) { q.push([t[0], t[1], t[2], t[7]], [t[7], t[2], t[3], t[6]], [t[6], t[3], t[4], t[5]]); } else q.push([t[0], t[1], t[2], t[3], [t[0].x, t[0].z, t[1].x, t[1].z, t[2].x, t[2].z, t[3].x, t[3].z]]); const o = rs[0]; if (!b) q.push([o[3], o[2], o[1], o[0]]); return quads(q);
}
/** Round shape from a side profile [[r,y],...]. Sharp corners stay sharp. */
export function lathe(prof, seg = 28, { arc = Math.PI * 2, from = 0 } = {}) {
  const p = [], n = [], u = []; let vy = 0;
  for (let i = 0; i + 1 < prof.length; i++) {
    const [r0, y0] = prof[i], [r1, y1] = prof[i + 1], L = Math.hypot(r1 - r0, y1 - y0); if (L < 1e-6) continue; const nr = (y1 - y0) / L, ny = -(r1 - r0) / L;
    for (let k = 0; k < seg; k++) { const a = from + k / seg * arc, b = from + (k + 1) / seg * arc; const pt = (r, y, t) => [Math.sin(t) * r, y, Math.cos(t) * r], nn = t => [Math.sin(t) * nr, ny, Math.cos(t) * nr], R = Math.max(r0, r1); const vs = [[pt(r0, y0, a), nn(a), [a * R, vy]], [pt(r0, y0, b), nn(b), [b * R, vy]], [pt(r1, y1, b), nn(b), [b * R, vy + L]], [pt(r1, y1, a), nn(a), [a * R, vy + L]]]; for (const j of [0, 1, 2, 0, 2, 3]) { p.push(...vs[j][0]); n.push(...vs[j][1]); u.push(...vs[j][2]); } }
    vy += L;
  }
  const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute(p, 3)); g.setAttribute('normal', new THREE.Float32BufferAttribute(n, 3)); g.setAttribute('uv', new THREE.Float32BufferAttribute(u, 2)); return g;
}
export const dome = (r, h, y = 0, n = 7) => Array.from({ length: n + 1 }, (_, i) => { const a = i / n * Math.PI / 2; return [Math.cos(a) * r, y + Math.sin(a) * h]; });
/** A smooth dome keeps one soft surface instead of rings. */
export function domeGeo(r, h, seg = 32, rows = 9) { const g = new THREE.SphereGeometry(1, seg, rows, 0, Math.PI * 2, 0, Math.PI / 2); g.scale(r, h, r); g.computeVertexNormals(); const n = g.attributes.normal, p = g.attributes.position; for (let i = 0; i < n.count; i++) { const v = V(p.getX(i) / (r * r), p.getY(i) / (h * h), p.getZ(i) / (r * r)).normalize(); n.setXYZ(i, v.x, v.y, v.z); } const u = g.attributes.uv; for (let i = 0; i < u.count; i++) u.setXY(i, u.getX(i) * r * 6.28, u.getY(i) * h * 1.5); return g; }
/** A pipe along points with rounded elbows. */
export function pipe(pts, r, { seg = 12, bend = .5 } = {}) {
  const c = new THREE.CurvePath(); let a = pts[0]; for (let i = 1; i < pts.length; i++) { if (i === pts.length - 1) { c.add(new THREE.LineCurve3(a, pts[i])); break; } const d0 = V().subVectors(pts[i], pts[i - 1]).normalize(), d1 = V().subVectors(pts[i + 1], pts[i]).normalize(), s = pts[i].clone().addScaledVector(d0, -bend), e = pts[i].clone().addScaledVector(d1, bend); c.add(new THREE.LineCurve3(a, s)); c.add(new THREE.QuadraticBezierCurve3(s, pts[i].clone(), e)); a = e; }
  const len = c.getLength(), g = new THREE.TubeGeometry(c, Math.max(4, Math.ceil(len / (bend * .3))), r, seg); const u = g.attributes.uv; for (let i = 0; i < u.count; i++) u.setXY(i, u.getX(i) * len, u.getY(i) * r * 6.28); return g;
}
export function pole(a, b, r = .05, r2 = r) { const d = V().subVectors(b, a), L = d.length(), g = new THREE.CylinderGeometry(r2, r, L, 8); const u = g.attributes.uv; for (let i = 0; i < u.count; i++) u.setXY(i, u.getX(i) * r * 6.28, u.getY(i) * L); g.applyMatrix4(new THREE.Matrix4().compose(V().addVectors(a, b).multiplyScalar(.5), new THREE.Quaternion().setFromUnitVectors(V(0, 1, 0), d.normalize()), V(1, 1, 1))); return g; }
/** A sheet of cloth from f(u,v) -> point. */
export function sheet(f, nu = 10, nv = 8, su = 3, sv = 2) { const g = new THREE.PlaneGeometry(1, 1, nu, nv), p = g.attributes.position, u = g.attributes.uv; for (let i = 0; i < p.count; i++) { const q = f(u.getX(i), u.getY(i)); p.setXYZ(i, q.x, q.y, q.z); } g.computeVertexNormals(); for (let i = 0; i < u.count; i++) u.setXY(i, u.getX(i) * su, u.getY(i) * sv); return g; }

/** Sandstone worn smooth by wind: a rounded hill or tower around a closed outline, swelling and narrowing in layers.
 *  uv.x carries the height of one colour band in metres. `under` closes the lower side, for bridges of rock. */
export function cliff(outline, y0, y1, seed, { batter = .10, rough = 1, layer = 3.2, band = layer * .62, round = .26, steps = 3, plain = false, under = false, a = 0xd98a72, b = 0xe0997c } = {}) {
  const R = rng(seed), so = R() * 90, crv = new THREE.CatmullRomCurve3(outline.map(([x, z]) => V(x, 0, z)), true, 'centripetal'), len = crv.getLength();
  let cx = 0, cz = 0, area = 0; for (let i = 0; i < outline.length; i++) { const p = outline[i], q = outline[(i + 1) % outline.length]; cx += p[0] / outline.length; cz += p[1] / outline.length; area += p[0] * q[1] - q[0] * p[1]; }
  const n = Math.round(Math.min(72, Math.max(18, len / (layer * .32)))), H = y1 - y0, ring = []; let rm = 1e9;
  for (let i = 0; i < n; i++) { const p = crv.getPointAt(area > 0 ? 1 - i / n : i / n), dx = p.x - cx, dz = p.z - cz, l = Math.hypot(dx, dz); rm = Math.min(rm, l); ring.push([dx / l, dz / l, l]); }
  const rc = Math.min(H * round, rm * .7), rows = [], m = Math.max(3, Math.round(Math.min(26, (H - rc) / (layer * .34)))), slope = Math.min(batter * H, rm * .5) / H;
  if (under) rows.push([y0 + rc * .4, rm], [y0 + rc * .15, rc * .8], [y0 + rc * .2, rc * .3]);
  for (let j = 0; j <= m; j++) rows.push([y0 + (under ? rc * .5 : 0) + (H - rc - (under ? rc * .5 : 0)) * j / m, 0]);
  for (let j = 1; j <= 6; j++) { const t = j / 6 * Math.PI / 2; rows.push([y1 - rc + rc * Math.sin(t) * .92, rc * (1 - Math.cos(t))]); }
  rows.push([y1 - rc * .03, rc + (rm - rc) * .5], [y1, 1e9]); if (under) rows.unshift([y0 + rc * .4, 1e9]);
  const P = [], I = []; for (const [y, ins] of rows) for (let i = 0; i < n; i++) {
    const [ux, uz, l] = ring[i], wx = cx + ux * l, wz = cz + uz * l, h = y - y0;
    const wave = (noise(y / layer + so, 3.3) - .5) * layer * .34 * rough + (noise(wx / layer * .22 + so, wz / layer * .22 + y / layer * .16) - .5) * layer * .8 * rough + (noise(y / layer * 2.7 + so, wx / layer * .3) - .5) * layer * .10 * rough;
    const lob = noise(ux * 2.6 + so, uz * 2.6 + 7), gully = (Math.abs(noise(ux * 5 + so, uz * 5 + y / layer * .05) - .5) - .22) * rm * .22 * rough, k = h / H * steps + lob * .8, st = Math.floor(k) + smooth(.62, .98, k % 1) - lob * .8; // ledges, and dry gullies down the side
    const r = Math.max(0, (l - slope * H * lerp(h / H, st / steps, .75) + Math.max(gully, -rm * .06) + Math.min(wave, layer * .25)) * (1 - Math.min(1, ins / Math.max(rm, .01)))); P.push(cx + ux * r, y, cz + uz * r); }
  for (let j = 0; j + 1 < rows.length; j++) for (let i = 0; i < n; i++) { const k = (i + 1) % n, A = j * n + i, B2 = j * n + k, C2 = A + n, D2 = B2 + n; I.push(A, B2, D2, A, D2, C2); }
  const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute(P, 3)); g.setIndex(I); g.computeVertexNormals();
  const tone = col(a).lerp(col(b), R()), N = P.length / 3, C = new Float32Array(N * 3), U2 = new Float32Array(N * 2); for (let i = 0; i < N; i++) { C.set([tone.r, tone.g, tone.b], i * 3); U2[i * 2] = band; U2[i * 2 + 1] = plain ? 1 : 0; }
  const nn = g.attributes.normal; for (let i = 0; i < n; i++) nn.setXYZ(N - n + i, 0, 1, 0);
  g.setAttribute('aCol', new THREE.BufferAttribute(C, 3)); g.setAttribute('uv', new THREE.BufferAttribute(U2, 2)); if (!plain) return g; const f = g.toNonIndexed(); f.computeVertexNormals(); return f;
}
export function blob(cx, cz, rx, rz, seed, n = 9, j = .22, rot = 0) { const R = rng(seed); return Array.from({ length: n }, (_, i) => { const a = i / n * Math.PI * 2, k = 1 - j + R() * j * 2, x = Math.cos(a) * rx * k, z = Math.sin(a) * rz * k; return [cx + x * Math.cos(rot) - z * Math.sin(rot), cz + x * Math.sin(rot) + z * Math.cos(rot)]; }); }

/** Desert tree grown by the same branching rule at every size (a fractal), with leaf cards at the tips. */
export function tree(B, zone, x, y, z, seed, { size = 1, levels = 5, leaf = 0x7d8f58, bark = 0x8a5a48, flat = .55, cards = 3 } = {}) {
  const R = rng(seed), id = R(); const grow = (p, d, L, r, lv) => {
    const mid = p.clone().addScaledVector(d, L * .5).add(V((R() - .5) * L * .22, 0, (R() - .5) * L * .22)), e = p.clone().addScaledVector(d, L);
    B.add(zone, KIND.WOOD, pole(p, mid, r, r * .86), bark, null, { id }); B.add(zone, KIND.WOOD, pole(mid, e, r * .86, r * .7), bark, null, { id });
    if (lv <= 0) { for (let i = 0; i < cards; i++) { const s = (.55 + R() * .4) * size, q = e.clone().add(V((R() - .5) * s, (R() - .2) * s * .4, (R() - .5) * s)); B.add(zone, KIND.LEAF, new THREE.PlaneGeometry(s * 1.7, s * 1.1), leaf, T(q.x, q.y, q.z, R() * 6.28, -.9 + R() * .9), { sway: .025 }); } return; }
    const n = lv > 2 ? 2 : 2 + (R() < .5 ? 1 : 0), a0 = R() * 6.28; for (let i = 0; i < n; i++) { const a = a0 + i / n * 6.28 + (R() - .5) * .7, sp = .45 + R() * .4; const nd = d.clone().multiplyScalar(Math.cos(sp)).add(V(Math.cos(a) * Math.sin(sp), 0, Math.sin(a) * Math.sin(sp))); nd.y = nd.y * (lv < 3 ? flat : 1) + .06; nd.normalize(); grow(e, nd, L * (.68 + R() * .14), r * .66, lv - 1); }
  }; grow(V(x, y, z), V((R() - .5) * .3, 1, (R() - .5) * .3).normalize(), 1.35 * size, .15 * size, levels - 1);
}
export function shrub(B, zone, x, y, z, seed, s = 1, leaf = 0x8c9560) { const R = rng(seed), id = R(); for (let i = 0; i < 6; i++) { const a = R() * 6.28, e = V(x + Math.cos(a) * .45 * s, y + (.35 + R() * .4) * s, z + Math.sin(a) * .45 * s); B.add(zone, KIND.WOOD, pole(V(x, y - .05, z), e, .022 * s, .012 * s), 0x7c5748, null, { id }); for (let k = 0; k < 2; k++) B.add(zone, KIND.LEAF, new THREE.PlaneGeometry(.62 * s, .46 * s), leaf, T(e.x + (R() - .5) * .25 * s, e.y + R() * .12 * s, e.z + (R() - .5) * .25 * s, R() * 6.28, -.7 + R() * .7), { sway: .012 }); } }
export function agave(B, zone, x, y, z, seed, s = 1, c = 0x75906a) { const R = rng(seed); for (let i = 0; i < 13; i++) { const a = i * 2.4, t = .35 + (i / 13) * .95, L = (.75 - i * .018) * s; const g = sheet((u, v) => { const w = (1 - v) * (v < .3 ? .7 + v : 1) * .075 * s; return V((u - .5) * 2 * w, Math.sin(t) * L * v - v * v * .10 * s * (1.3 - t) + Math.abs(u - .5) * .05 * s, Math.cos(t) * L * v); }, 2, 5, .3, 1); B.add(zone, KIND.FLAT, g, col(c).multiplyScalar(.92 + R() * .14), T(x, y, z, a)); } }
