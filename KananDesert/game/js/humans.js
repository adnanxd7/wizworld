// The realistic traveller and townspeople. Each file in real/ holds one body with clothes and hair, and the joints of its own skeleton;
// the bones have the same names as in people.js, so every walk, pose and reach works on them unchanged.
import * as THREE from '../vendor/three.module.js';
import { mat, KIND } from './look.js';
import { col } from './shapes.js';
import { Actor, names, parentOf } from './people.js';

// what each part is made of: 0 skin, 1 cloth, 2 leather, 3 hair, 4 eyes, 5 coarse cloth
const MADE = { skin: 0, eye: 4, iris: 4, pupil: 4, hair: 3, brow: 3, beard: 3, tunic: 1, cape: 5, trousers: 5, boot: 2, cuff: 2, belt: 2, wrap: 5, bag: 2, apron: 1, wraphead: 1, glasses: 2 };
const BASE = { skin: 0x8a5436, eye: 0xd9d0c6, iris: 0x3c2113, pupil: 0x050404, hair: 0x1c1412, brow: 0x17100e, tunic: 0x2b3763, cape: 0xcdb58f, trousers: 0x8a7355, boot: 0x4a2f20, cuff: 0x6e4a30, belt: 0x4b2d1c, wrap: 0x8a7859, bag: 0x5f6440, apron: 0x343f6b, wraphead: 0x36427a, beard: 0xa9a4a2, glasses: 0x2a2220 };
/** Body file and colours for each traveller look (in the order of LOOKS in story.js) and each townsperson. */
export const WHO = {
  0: ['dune', {}], 1: ['sky', { skin: 0xb47d58, hair: 0x3a2218, brow: 0x2c1a12, tunic: 0xcfc0a2, cape: 0x6f93b4, trousers: 0x4a4050, bag: 0x8a4630, iris: 0x4a3418 }],
  2: ['moss', { skin: 0x6e412b, tunic: 0xb98a62, cape: 0x747d48, trousers: 0x473b34, bag: 0x343f6b }], 3: ['clay', { skin: 0x95603f, tunic: 0x47618f, cape: 0xa9583c, trousers: 0xb09a78 }],
  clerk: ['mira', { skin: 0x96603f, tunic: 0xcdbfa4, trousers: 0x4a4050 }], stall: ['stall', { skin: 0xa9734f, wraphead: 0x4a6596, tunic: 0xcdbb9a, cape: 0xa04a34, trousers: 0x6e5646 }], pair: ['pair', { skin: 0x68402a, tunic: 0xcbbb9c, trousers: 0x8d775a }],
  pair2: ['pair2', { skin: 0xbd8c69, hair: 0x4a2c20, brow: 0x3a2218, tunic: 0x47618f, cape: 0xc0936e, trousers: 0xa8947a }], carrier: ['dev', { skin: 0x845236, tunic: 0xcbbb9c, cape: 0xcbbb9c, trousers: 0x3d3846 }], idris: ['idris', { skin: 0x7b4d35, hair: 0x8f8a88, brow: 0x8f8a88, tunic: 0x94714f, cape: 0x36406c }],
};
export const at = { base: 'real/' };
const files = new Map(), get = f => { if (!files.has(f)) files.set(f, fetch(`${at.base}${f}.json`).then(r => { if (!r.ok) throw Error(f); return r.json(); }).then(([t]) => { const s = atob(t), a = new Uint8Array(s.length); for (let i = 0; i < a.length; i++) a[i] = s.charCodeAt(i); return a.buffer; }).catch(e => { files.delete(f); throw e; })); return files.get(f); };

export async function human(k) {
  const [file, tint] = WHO[k], b = await get(file), hn = new DataView(b).getUint32(0, true), h = JSON.parse(new TextDecoder().decode(new Uint8Array(b, 4, hn))), n = h.n; let p0 = 4 + hn;
  const take = (T, c) => { p0 = Math.ceil(p0 / 4) * 4; const a = new T(b, p0, c); p0 += a.byteLength; return a; }, loose = (T, c) => { const a = new T(b, p0, c); p0 += a.byteLength; return a; };
  const q = take(Uint16Array, n * 3), on = take(Int8Array, n * 2), sl = loose(Uint8Array, n * 2), si = take(Uint8Array, n * 4), sw = loose(Uint8Array, n * 4), us = loose(Uint8Array, n), I = take(Uint16Array, h.i);
  const P = new Float32Array(n * 3), N = new Int8Array(n * 3), C = new Float32Array(n * 3), X = new Float32Array(n * 2), uv = new Float32Array(n * 2), pal = h.slots.map(s => [col(tint[s] ?? BASE[s]), MADE[s] / 10, s === 'cape']), s = (h.hi - h.lo) / 65535;
  for (let i = 0; i < n; i++) {
    const a = i * 3, d = i * 2; for (let c = 0; c < 3; c++) P[a + c] = h.lo + q[a + c] * s; let x = on[d] / 127, y = on[d + 1] / 127, z = 1 - Math.abs(x) - Math.abs(y); if (z < 0) [x, y] = [(1 - Math.abs(y)) * (x < 0 ? -1 : 1), (1 - Math.abs(x)) * (y < 0 ? -1 : 1)]; const l = 127 / Math.hypot(x, y, z); N[a] = x * l; N[a + 1] = y * l; N[a + 2] = z * l;
    const [c, m, cape] = pal[sl[d]]; C[a] = c.r; C[a + 1] = c.g; C[a + 2] = c.b; X[d] = m; X[d + 1] = cape ? Math.max(0, 1.34 - P[a + 1]) * .045 : 0; uv[d] = us[i] / 255; uv[d + 1] = sl[d + 1] / 255;
  }
  const g = new THREE.BufferGeometry(), A = (k, a, c, norm) => g.setAttribute(k, new THREE.BufferAttribute(a, c, norm)); A('position', P, 3); A('normal', N, 3, true); A('aCol', C, 3); A('aX', X, 2); A('uv', uv, 2); A('skinIndex', new Uint8Array(si), 4); A('skinWeight', new Uint8Array(sw), 4, true); g.setIndex(new THREE.BufferAttribute(new Uint16Array(I), 1));
  const bones = {}, list = names.map(k => { const o = new THREE.Bone(), p = parentOf(k), v = h.j[k]; o.name = k; bones[k] = o; if (p) { const w = h.j[p]; o.position.set(v[0] - w[0], v[1] - w[1], v[2] - w[2]); bones[p].add(o); } else o.position.set(...v); return o; });
  const mesh = new THREE.SkinnedMesh(g, mat(KIND.HUMAN)); mesh.add(bones.hips); mesh.updateMatrixWorld(true); mesh.bind(new THREE.Skeleton(list)); mesh.frustumCulled = false; mesh.userData.tris = h.i / 3;
  const root = new THREE.Group(); root.add(mesh); const a = new Actor(root, bones, mesh); a.hip = h.j.hips[1]; return a;
}
