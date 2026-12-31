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

/** Sandstone: stacked blocky layers around a closed outline, with upright cracks and ledges. Returns geometry (uv in metres). */
export function cliff(outline, y0, y1, seed, { batter = .10, rough = 1, colW = 4.2, layer = 3.2, cap = .25, a = 0xd98a72, b = 0xe0997c, top = 0xe8a581 } = {}) {
  const R = rng(seed), crv = new THREE.CatmullRomCurve3(outline.map(([x, z]) => V(x, 0, z)), true, 'centripetal'), len = crv.getLength();
  let area = 0; for (let i = 0; i < outline.length; i++) { const p = outline[i], q = outline[(i + 1) % outline.length]; area += p[0] * q[1] - q[0] * p[1]; } const sg = area > 0 ? 1 : -1;
  const out = t => { const d = crv.getTangentAt(t); return [d.z * sg, -d.x * sg]; };
  const P = [], N = [], UV = [], CC = [], tri = (vs, n, uv, c) => { for (const i of [0, 1, 2, 0, 2, 3]) { P.push(...vs[i]); N.push(...n); UV.push(...uv[i]); CC.push(c.r, c.g, c.b); } };
  let y = y0, cols = null, left = 0; const A = col(a), B = col(b), TT = col(top), H = y1 - y0; let li = 0;
  while (y < y1 - .05) {
    let h = layer * (.45 + R() * 1.25); if (y1 - y - h < layer * .5) h = y1 - y; const last = y + h >= y1 - .05;
    if (left <= 0) { cols = []; let s = R() * colW; const n = Math.max(5, Math.round(len / colW)); const w = []; let sum = 0; for (let i = 0; i < n; i++) { const q = .5 + R() * 1.1; w.push(q); sum += q; } let t = s / len; for (let i = 0; i < n; i++) { const dt = w[i] / sum; cols.push({ t0: t, t1: t + dt, o: (R() - .5) * 1.7 * rough }); t += dt; } left = 1 + (R() * 3 | 0); } left--;
    const lo = (R() - .45) * 1.1 * rough + (last ? .35 * rough : 0), inB = -batter * (y - y0), inT = -batter * (y + h - y0) - .12, bev = R() < .55 ? .05 : Math.min(.34, h * .2) * (.5 + R() * .8);
    const ring = []; // [x,z,nx,nz,u]
    for (const c of cols) { const w = (c.t1 - c.t0) * len, g = Math.min(.16, w * .08), k = Math.min(.42, w * .18), jo = c.o + (R() - .5) * .35 * rough; const put = (s, o) => { const t = ((c.t0 + s / len) % 1 + 1) % 1, p = crv.getPointAt(t), n = out(t); ring.push([p.x + n[0] * (o + lo), p.z + n[1] * (o + lo), n[0], n[1], (c.t0 * len + s)]); }; const nd = (.25 + R() * .5) * rough, cl = R() < .35, cr = R() < .35; put(g, jo - nd); put(cl ? k * 1.6 : g + .05, jo); const sg2 = Math.floor(w / 3.4); for (let q = 1; q <= sg2; q++) put(k + (w - 2 * k) * q / (sg2 + 1), jo + (R() - .5) * .55 * rough); put(cr ? w - k * 1.6 : w - g - .05, jo + (R() - .5) * .3 * rough); put(w - g, jo - nd); }
    const tone = A.clone().lerp(B, R()); const m = ring.length, at = (r, o) => [r[0] + r[2] * o, r[1] + r[3] * o];
    for (let i = 0; i < m; i++) {
      const p = sg > 0 ? ring[(i + 1) % m] : ring[i], q = sg > 0 ? ring[i] : ring[(i + 1) % m]; let ua = p[4], ub = q[4]; if (Math.abs(ub - ua) > len / 2) ub = ua + (sg > 0 ? -.3 : .3);
      const b0 = at(p, inB), b1 = at(q, inB), t0 = at(p, inT), t1 = at(q, inT), c0 = at(p, inT - bev), c1 = at(q, inT - bev), yt = y + h - bev;
      const f = (v0, v1, v2, v3, y0_, y1_) => { const e = V(v1[0] - v0[0], 0, v1[1] - v0[1]), g = V(v3[0] - v0[0], v3[1 + 1] - v0[2], 0); };
      const nrm = (a0, a1, yA, d0, yD) => { const e = V(a1[0] - a0[0], 0, a1[1] - a0[1]), g = V(d0[0] - a0[0], yD - yA, d0[1] - a0[1]); return e.cross(g).normalize().toArray(); };
      tri([[b0[0], y, b0[1]], [b1[0], y, b1[1]], [t1[0], yt, t1[1]], [t0[0], yt, t0[1]]], nrm(b0, b1, y, t0, yt), [[ua, y], [ub, y], [ub, yt], [ua, yt]], tone);
      tri([[t0[0], yt, t0[1]], [t1[0], yt, t1[1]], [c1[0], y + h, c1[1]], [c0[0], y + h, c0[1]]], nrm(t0, t1, yt, c0, y + h), [[ua, yt], [ub, yt], [ub, y + h], [ua, y + h]], tone);
    }
    // ledge or top
    const loop = ring.map(r => { const c = at(r, inT - bev); return new THREE.Vector2(c[0], c[1]); }); if (THREE.ShapeUtils.isClockWise(loop)) loop.reverse(); const cc = last ? TT : tone;
    for (const f of THREE.ShapeUtils.triangulateShape(loop, [])) for (const i of [f[0], f[2], f[1]]) { P.push(loop[i].x, y + h, loop[i].y); N.push(0, 1, 0); UV.push(loop[i].x, loop[i].y); CC.push(cc.r, cc.g, cc.b); }
    y += h; li++;
  }
  const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute(P, 3)); g.setAttribute('normal', new THREE.Float32BufferAttribute(N, 3)); g.setAttribute('uv', new THREE.Float32BufferAttribute(UV, 2)); g.setAttribute('aCol', new THREE.Float32BufferAttribute(CC, 3)); return g;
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
