import * as THREE from '../vendor/three.module.js';
import { U, setTime, mat, KIND, look, setLook } from './look.js';
import { FRAG_REAL, VERT_REAL, REAL_TIMES, makeTiles, loadLight, emptyLight } from './real.js';
import { buildLand } from './land.js';
import { human } from './humans.js';
import { Picture, LEVELS } from './picture.js';
import { buildWorld, ground, push, blocked, edge } from './world.js';
import { person, mascot } from './people.js';
import { Drone, Core, cell, lantern, shard, puddle, soil } from './core.js';
import { Dust } from './dust.js';
import { V, lerp, smooth, col } from './shapes.js';
import * as S from './sound.js';
import { NAME, CHAPTER, SHARDS, JOBS, wordsOf, faults, CLAIMS, FILM, GOALS, TALK, PEOPLE, SKILLS, LOOKS } from './story.js';

const $ = i => document.getElementById(i), show = (e, v = true) => { e.hidden = !v; }, nap = s => new Promise(r => setTimeout(r, s * 1000)), frame = () => new Promise(r => requestAnimationFrame(() => setTimeout(r, 0)));
const params = window.__test || {}; // set by the test tool only
const bar = async (k, t) => { $('bar').firstChild.style.width = k * 100 + '%'; $('loadText').textContent = t; await frame(); };

const canvas = $('view'), scene = new THREE.Scene(), cam = new THREE.PerspectiveCamera(56, 1, .14, 1400);
let pic, world, me, kan, dust, people = {}, beacon, dot, core, fleet = [], cells = {}, lamps8 = [], pool, wet;
const st = { step: 'start', got: {}, tries: 0, seen: {}, tod: ['day', 'day', 0], started: false, busy: true };
const pl = { p: V(-1, 0, 88), v: 0, yaw: Math.PI, vel: V(), idle: 0 };
const eye = { yaw: Math.PI, pitch: .13, dist: 3.4, pivot: V(), rest: 9, film: null };
const keys = new Set(), touch = { stick: null, look: null, x: 0, y: 0 }; let coarse = matchMedia('(pointer:coarse)').matches; if (coarse) document.body.classList.add('touch');

// ---- start up ----
async function boot(saved) {
  if (!saved?.step && (!params.manual || params.load)) try { const k = JSON.parse(localStorage.getItem('tqc-save')); if (GOALS[k?.step] && Number.isFinite(k.x + k.z)) saved = k; } catch { }
  document.title = NAME; for (const h of document.querySelectorAll('[data-name]')) h.textContent = NAME; $('title').querySelector('small').textContent = CHAPTER;
  try {
    await bar(.12, 'Loading the game'); await Promise.all([document.fonts.load('700 40px Mali'), document.fonts.load('700 40px Atkinson')]).catch(() => 0);
    await bar(.25, 'Building the canyon and the town'); world = buildWorld(scene);
    try { who = +localStorage.getItem('tqc-look') || 0; const s = localStorage.getItem('tqc-style'); style.pin = s === 'real' || s === 'drawn'; style.real = s !== 'drawn'; } catch { } if (params.style) style.real = params.style === 'real'; who = LOOKS[who] ? who : 0;
    kan = mascot(); scene.add(kan.root); cast(); extras(); dust = new Dust();
    pic = new Picture(canvas); let q = null; try { q = localStorage.getItem('tqc-quality'); if (localStorage.getItem('tqc-sound') === '0') S.setSound(false); if (localStorage.getItem('tqc-music') === '0') S.setMusic(false); } catch { } auto.pin = q !== null && LEVELS[+q] ? +q : -1; pic.setLevel(params.q ?? (auto.pin >= 0 ? auto.pin : coarse || (navigator.hardwareConcurrency || 8) <= 4 ? 1 : 2)); await restyle(style.real);
  } catch (e) { console.error(e); $('loadText').textContent = 'This browser could not start the 3D view. Please update it, or try Chrome, Edge or Safari on another device.'; return; }
  if (saved?.step && saved.step !== 'start') Object.assign(st, { step: saved.step, tries: saved.tries | 0, got: saved.got || {} }), pl.back = { x: saved.x, z: saved.z }, st.tod = saved.tod || st.tod;
  pl.p.set(3.2, 0, 97.6); pl.p.y = ground(pl.p.x, pl.p.z); pl.yaw = .45; pl.turnTo = null; stage(st.step);
  kan.root.position.copy(pl.p).add(V(1, 1, -1)); eye.pivot.copy(pl.p); setTime(...st.tod); eye.film = t => { const tall = innerWidth < innerHeight, y = ground(3.2, 97.6), k = Math.sin(t * .22) * .25; return tall ? { p: V(3.0 + k, y + 1.7, 103.4), l: V(3.0, y + .7, 90), f: 62 } : { p: V(1.9 + k, y + 1.55, 102.6), l: V(-.4, y + 2.35, 84), f: 46 }; };
  await bar(.95, 'Almost there'); tick(performance.now()); await frame(); requestAnimationFrame(tick); show($('load'), false); show($('title')); if (st.step !== 'start') { $('play').textContent = 'Continue'; show($('fresh')); } if (saved?.started) begin();
}
window.claude?.hot?.snapshot?.(() => ({ step: st.step, tries: st.tries, got: st.got, x: (pl.back || pl.p).x, z: (pl.back || pl.p).z, tod: st.tod, started: st.started }));

// The traveller. The looks are in story.js; the first one is ready from the start.
let who = 0;
/** Puts a body (drawn or realistic) in the place of the one before it. */
function swap(old, a) { if (old) { a.root.position.copy(old.root.position); a.root.rotation.y = old.root.rotation.y; for (const k of ['pose', 'lookY', 'reach', 'reachTo', 'ph', 'sp']) a[k] = old[k]; scene.remove(old.root); old.mesh.geometry.dispose(); } scene.add(a.root); return a; }
let fitting = 0;
async function dress(k) {
  who = LOOKS[k] ? k : 0; for (const b of document.querySelectorAll('[data-look]')) b.setAttribute('aria-pressed', +b.dataset.look === who);
  const mine = ++fitting, real = look.real, a = real ? await human(who) : person({ detail: 1.1, ...LOOKS[who].o }); if (mine !== fitting || real !== look.real) return; me = swap(me, a); me.step = onStep; me.root.position.copy(pl.p); me.root.rotation.y = pl.yaw; }

// The two looks of the game: realistic (the normal one) and drawn. Everything else, from the story to the controls, is shared.
const style = { real: true, pin: false, land: null };
async function restyle(real) {
  const phone = coarse; document.body.classList.toggle('real', real);
  if (real && !style.land) try {
    Object.assign(look, { frag: FRAG_REAL, vert: VERT_REAL, times: REAL_TIMES }); emptyLight(); await bar(.3, 'Carving the canyon'); makeTiles(pic.r, phone ? 512 : 1024); const light = loadLight().catch(e => console.warn('no baked light', e));
    let was = performance.now(); style.land = await buildLand(scene, ground, phone ? { fine: 2.1, leaf: .35, pebbles: 120 } : {}, async k => { if (performance.now() - was < 120) return; await bar(.3 + k * .35, 'Carving the canyon'); was = performance.now(); }); await bar(.7, 'Letting the light in'); await light;
  } catch (e) { console.warn('realistic look not available', e); real = false; document.body.classList.remove('real'); }
  await bar(.75, 'Calling the people'); const before = look.real; style.real = real; setLook(real, !phone); setTime(...st.tod); style.land?.show(real); beacon.material = mat(real ? KIND.LIVE : KIND.FLAT);
  try { await Promise.all([dress(who), ...Object.keys(people).map(async k => { const q = people[k]; q.a = swap(q.a, real ? await human(k) : person(q.o)); })]); } catch (e) { if (!real) throw e; console.warn('people did not load', e); setLook(false); return restyle(false); }
  await bar(.9, 'Mixing the colours'); pic.setLevel(Math.max(0, pic.level)); if (before !== real) Object.assign(auto, { n: 0, sum: 0, wait: 0, was: null, miss: 0 });
}
async function switchStyle(real, pin = true) {
  if (real === look.real || style.busy) return; style.busy = true; if (pin) { style.pin = true; try { localStorage.setItem('tqc-style', real ? 'real' : 'drawn'); } catch { } }
  show($('load')); await restyle(real); await bar(.97, 'Almost there'); await frame(); show($('load'), false); style.busy = false; last = 0;
}
let twirl = 0; const wear = i => { S.startSound(); dress(i).catch(() => 0); twirl = 1; S.click(); try { localStorage.setItem('tqc-look', i); } catch { } };
LOOKS.forEach((l, i) => { const b = document.createElement('button'), d = document.createElement('i'); b.dataset.look = i; d.style.background = l.dot; b.append(d, l.name); b.onclick = () => wear(i); $('looks').append(b); });
function cast() {
  // the drawn body is made from these settings; the realistic one is a file (humans.js)
  const put = (k, o, x, z, ry, pose, y = 0) => { const root = new THREE.Object3D(); root.position.set(x, y, z); root.rotation.y = ry; people[k] = { a: { root, pose, lookY: 0, reach: 0, ph: 0, sp: 0, mesh: { geometry: { dispose() { } } } }, o, x, z, ry, y }; return people[k]; };
  put('clerk', { skin: 0x9a5c3c, hairStyle: 'bun', hair: 0x2a1c20, top: 0xf0dfc4, apron: 0x46518f, legs: 0x5b4a62 }, 25.6, -18.25, 0, 'write');
  put('stall', { skin: 0xb8764c, hairStyle: 'scarf', cap: 0x5a74b8, top: 0xf0dfc4, belt: 0xb9543c, legs: 0x8b6a5a }, -12.2, 12.4, Math.PI / 2, 'write');
  put('pair', { skin: 0x8a5236, hairStyle: 'short', top: 0xf0dfc4, belt: 0xa9705a, legs: 0xb79a78 }, 6.6, -19.0, .9, 'talk'); put('pair2', { skin: 0xc08258, hairStyle: 'bun', hair: 0x4a2c28, top: 0x5b78b5, belt: 0xe8b48a, legs: 0xd8bd97 }, 7.6, -18.2, .9 + Math.PI, 'chat');
  put('carrier', { skin: 0xa9683f, hairStyle: 'cap', cap: 0x3f4a86, top: 0xf0dfc4, legs: 0x4a4356 }, 33, -9.4, Math.PI / 2, 'idle').walk = [22.5, 41];
  put('idris', { skin: 0x8f583a, hairStyle: 'short', hair: 0xa9a2a6, beard: 0xb5aeb0, glasses: true, top: 0xb88f6a, belt: 0x6d4838, shawl: 0x46518f, robe: true }, 49.6, -10.4, -Math.PI / 2 - .3, 'idle');
}
function extras() {
  const plain = (geo, c, kind = KIND.FLAT) => { const n = geo.attributes.position.count, k = col(c), a = new Float32Array(n * 3), x = new Float32Array(n * 2); for (let i = 0; i < n; i++) { a.set([k.r, k.g, k.b], i * 3); x[i * 2] = .35; } geo.setAttribute('aCol', new THREE.BufferAttribute(a, 3)); geo.setAttribute('aX', new THREE.BufferAttribute(x, 2)); return new THREE.Mesh(geo, mat(kind)); };
  for (const [x, z] of LOST) { const m = shard(); m.position.set(x, ground(x, z) + .8, z); m.visible = false; scene.add(m); lost.push(m); }
  core = new Core(); core.root.position.copy(world.core); core.y = world.core.y; scene.add(core.root); dot = new Drone(1); dot.tone = 3; scene.add(dot.root); fleet = world.dock.map((q, i) => { const d = new Drone([0, 2, 3, 0, 2, 3, 0, 2][i]); d.tone = [0, 2, 4, 5, 1, 3, 6, 2][i]; scene.add(d.root); return d; });
  ['grey', 'orange', 'blue'].forEach(k => { cells[k] = cell(k); scene.add(cells[k]); }); lamps8 = world.crate.map((q, i) => { const l = lantern(i % 2 === 1); scene.add(l); return l; }); pool = puddle(); pool.visible = false; scene.add(pool); wet = soil(); scene.add(wet);
  beacon = plain(new THREE.OctahedronGeometry(.2), 0xb9dc3f); beacon.scale.set(1, 1.35, 1); scene.add(beacon); beacon.visible = false;
}

// Memory shards on the way down. Walk into one to pick it up: each one names a part of a good instruction.
const LOST = [[-1.5, 74], [3.5, 62], [-2.5, 50], [1.5, 38]], lost = [];
function gather(t) { lost.forEach((m, i) => { const on = !st.got[i] && st.started && !film.on && ['walk', 'tree'].includes(st.step); m.visible = on; if (!on) return; m.rotation.y = t * 1.4 + i; m.position.y = ground(LOST[i][0], LOST[i][1]) + .95 + Math.sin(t * 2.2 + i) * .1; if (!st.busy && Math.hypot(m.position.x - pl.p.x, m.position.z - pl.p.z) < 1.35) { st.got[i] = true; dust.burst(m.position.clone(), .56, .94, .88); const n = Object.keys(st.got).length - 1; S.shard(n); const [a, b] = SHARDS[n]; hint(`${a}: ${b}.`, 'Memory shard'); goal(); } }); }
/** Puts every machine where it belongs at a step of the story. */
function stage(step) {
  const n = ['start', 'walk', 'tree', 'hall', 'mira', 'cell', 'lights', 'check', 'balcony', 'free'].indexOf(step), s = world.spots; for (const d of [dot, ...fleet]) { d.hold = null; d.spin = 0; d.look = null; d.mood = 'ok'; d.yaw = d.face = Math.PI; }
  dot.follow = n >= 3; if (n < 3) { dot.put(s.dot.x, s.dot.y, s.dot.z); dot.spin = 2.2; dot.mood = 'lost'; } else dot.put(pl.p.x - 1, pl.p.y + 1.9, pl.p.z + .5); fleet.forEach((d, i) => { const q = world.dock[i]; d.put(q.x, q.y, q.z); d.mood = 'off'; });
  ['grey', 'orange', 'blue'].forEach((k, i) => { cells[k].position.copy(world.cells[2 - i]); cells[k].rotation.set(0, 0, 0); }); if (n >= 6) cells.blue.position.copy(world.socket); core.want = n >= 7 ? 1 : n === 6 ? .45 : 0; glow.want = n >= 7 ? 1 : n === 6 ? .4 : 0; lamps8.forEach((l, i) => { l.position.copy(n >= 7 ? row(i) : world.crate[i]); l.hang(n >= 7 ? 7.75 : 0); }); pool.visible = false; const q = s.tree; wet.position.set(q.x, .245, q.z); wet.visible = n >= 3; wet.scale.set(.93, 1, .93);
}
const row = (i, y = 4.1) => V(22.6 + i * 2.75, y, -12), glow = { v: 0, want: 0 };
/** Moves the machines, and lets story code wait in game time, so that a pause also pauses the show. */
const waits = []; const wait = s => new Promise(r => waits.push([s, r])); const jobs = new Set(); // jobs: things that happen on every frame for a while
function machines(dt) {
  if (!st.started) { twirl = Math.max(0, twirl - dt / 1.8); pl.yaw = .45 + smooth(0, 1, twirl) * Math.PI * 2; } // the traveller turns once to show the new clothes
  for (let i = waits.length - 1; i >= 0; i--) if ((waits[i][0] -= dt) <= 0) waits.splice(i, 1)[0][1](); for (const f of [...jobs]) f(dt);
  for (const d of fleet) if (d.round) { d.goal = d.round(time); d.speed = 2.6; }
  if (dot.follow && !dot.act) { const s = V(-Math.cos(pl.yaw), 0, Math.sin(pl.yaw)), q = pl.p.clone().addScaledVector(s, -1.7).add(V(Math.sin(pl.yaw) * 1.7, 1.7, Math.cos(pl.yaw) * 1.7)); push(q, .3); dot.goal = q; dot.speed = 6.5; dot.look = null; }
  for (const d of [dot, ...fleet]) { const far = Math.hypot(d.p.x - cam.position.x, d.p.z - cam.position.z); d.root.visible = far < 75 && !(eye.film && !dot.act && d === dot && far < 3 && st.started && !film.on); d.update(dt); } core.update(dt, pl.p); glow.v += (glow.want - glow.v) * (1 - Math.exp(-1.4 * dt)); U.uCore.value.set(world.core.x, world.core.y, world.core.z + 1.6, glow.v < .01 ? 0 : glow.v);
}

// ---- the opening film ----
const film = { on: false, t: 0, done: null, end() { if (!this.on) return; this.on = false; eye.film = null; pl.auto = 0; show($('cap'), false); show($('skip'), false); show($('menuBtn')); this.done?.(); } };
$('skip').onclick = () => film.end();
function shots(t) {
  const tall = innerWidth < innerHeight, p = pl.p, q = (x, y, z) => { const v = p.clone().add(V(x, y, z)); v.y = Math.max(v.y, ground(v.x, v.z) + .35); return v; };
  if (t < 6.6) { const k = smooth(0, 7, t); return { p: V(11 - k * 3, 23.5 - k * 3, 109.5 - k * 2), l: V(0, 7 - k, 62), f: tall ? 78 : 54 }; }
  if (t < 11.8) { const k = (t - 6.6) / 5.2; return { p: q(2.5 - k * 1.1, .55 + k * .3, -4.6), l: p.clone().add(V(-.5, 1.75, 0)), f: tall ? 58 : 42 }; }
  const k = smooth(11.8, 16.5, t); return { p: q(-1.2 + k * 1.0, 2.5 - k * .5, 6.2 - k * 1.9), l: V(1, 9.5, 34), f: tall ? 74 : 52 };
}
async function opening() {
  st.busy = true; film.on = true; film.t = 0; show($('menuBtn'), false); show($('skip')); show($('goal'), false); pl.p.set(1.5, ground(1.5, 99), 99); pl.yaw = eye.yaw = Math.PI; pl.auto = 1.5; eye.film = () => shots(film.t); kan.root.visible = false; kan.root.position.set(7, 19, 58);
  dot.follow = false; for (const [i, d] of [dot, ...fleet].entries()) { d.put(20 + (i % 3) * 5, 12 + (i * 5) % 7, 58 + i * 5); d.root.scale.setScalar(3.6); d.mood = 'lost'; d.spin = (i % 2 ? 1 : -1) * (2 + i * .3); d.to(V(-34 + (i % 4) * 4, 15 + (i * 3) % 9, 78 + i * 3), 9); } film.blown = false;
  await new Promise(r => film.done = r); kan.root.visible = true; for (const d of [dot, ...fleet]) d.root.scale.setScalar(1); stage('walk'); eye.first = true; eye.rest = 0; eye.dist = 3.7;
}
function reel(dt) { if (!film.on) return; film.t += dt; if (film.t > 6.4 && !film.blown) { film.blown = true; const p = pl.p; for (const [i, d] of fleet.entries()) { d.root.scale.setScalar(1.25); d.put(p.x + 7 + i * 1.6, p.y + 1 + (i * 7) % 5 * .62, p.z - 2 + (i * 5) % 8); d.to(V(p.x - 12, p.y + 1.5 + (i * 3) % 5 * .7, p.z - 10 + (i * 5) % 8), 5.2); } } const c = FILM.find(([a, b]) => film.t > a && film.t < b); show($('cap'), !!c); if (c) $('cap').textContent = c[2]; if (film.t > 11.8) kan.root.visible = true; if (film.t > 16.5) film.end(); }

// ---- controls ----
const act = () => { if (film.on) film.end(); else if (talk.open) talk.next(); else if (near) { S.click(); near.go(); } };
addEventListener('keydown', e => { if (e.repeat && !['ArrowUp', 'ArrowDown', 'ArrowLeft', 'ArrowRight'].includes(e.key)) return; if (e.key === 'Escape') { if (st.started) menu(); return; } const inBtn = document.activeElement?.tagName === 'BUTTON' && (e.key === 'Enter' || e.key === ' '); if (inBtn) return; keys.add(e.code); if (['KeyE', 'Space', 'Enter'].includes(e.code)) { e.preventDefault(); act(); } if (/^Arrow/.test(e.code)) e.preventDefault(); if (talk.open && /^[1-3]$/.test(e.key)) talk.pick?.(+e.key - 1); });
addEventListener('keyup', e => keys.delete(e.code)); addEventListener('blur', () => keys.clear()); for (const n of ['gesturestart', 'dblclick']) document.addEventListener(n, e => e.preventDefault()); canvas.addEventListener('contextmenu', e => e.preventDefault());
// Mouse look: the mouse is held by the game while you walk, and let go for answers and menus.
// Where the page's frame does not allow that, moving the mouse still turns the view, and the left and right edges keep turning it.
const mouse = { x: null, edge: 0, ours: false, no: false }; const locked = () => document.pointerLockElement === canvas, needMouse = () => !st.started || film.on || st.pause || !$('panel').hidden || (talk.open && !!talk.pick);
const turnBy = (dx, dy) => { eye.yaw -= dx * .0026; eye.pitch = Math.max(-.55, Math.min(1, eye.pitch + dy * .0021)); eye.rest = 0; };
function hold() { if (coarse || mouse.no || locked() || needMouse()) return; try { const q = canvas.requestPointerLock(); q?.catch?.(() => 0); } catch { mouse.no = true; } }
const free = () => { if (locked()) { mouse.ours = true; document.exitPointerLock(); } };
document.addEventListener('pointerlockchange', () => { mouse.x = null; mouse.edge = 0; if (locked()) { mouse.ours = false; show($('hint'), false); if (needMouse()) return free(); } else if (!mouse.ours && st.started && !st.pause && $('panel').hidden) menu(); mouse.ours = false; });
document.addEventListener('mousemove', e => { if (coarse || touch.look) return; if (locked()) { if (Math.abs(e.movementX) < 400) turnBy(e.movementX, e.movementY); return; } if (needMouse() || e.target !== canvas) { mouse.x = null; mouse.edge = 0; return; } if (mouse.x !== null) turnBy((e.clientX - mouse.x) * 1.5, (e.clientY - mouse.y) * 1.3); mouse.x = e.clientX; mouse.y = e.clientY; const k = e.clientX / innerWidth; mouse.edge = k < .06 ? -1 : k > .94 ? 1 : 0; });
document.documentElement.addEventListener('mouseleave', () => { mouse.x = null; mouse.edge = 0; });
document.addEventListener('click', e => { if (e.target.closest?.('button,#talk')) setTimeout(hold, 0); });
canvas.addEventListener('pointerdown', e => { document.activeElement?.blur?.(); S.startSound(); if (e.pointerType === 'touch' && !coarse) { coarse = true; document.body.classList.add('touch'); } try { canvas.setPointerCapture(e.pointerId); } catch { } if (film.on) return; if (talk.open) { talk.next(); return; } if (!st.started) return; if (e.pointerType === 'mouse') { if (locked()) { if (near) act(); return; } hold(); } if (e.pointerType === 'touch' && e.clientX < innerWidth * .5 && !touch.stick) { touch.stick = { id: e.pointerId, x: e.clientX, y: e.clientY }; const k = $('stick'); k.style.left = e.clientX + 'px'; k.style.top = e.clientY + 'px'; show(k); } else if (!touch.look) touch.look = { id: e.pointerId, x: e.clientX, y: e.clientY }; });
canvas.addEventListener('pointermove', e => { if (touch.stick?.id === e.pointerId) { let x = (e.clientX - touch.stick.x) / 52, y = (e.clientY - touch.stick.y) / 52; const l = Math.hypot(x, y); if (l > 1) { x /= l; y /= l; } touch.x = x; touch.y = y; $('stick').firstChild.style.transform = `translate(${x * 40}px,${y * 40}px)`; } else if (touch.look?.id === e.pointerId && !locked()) { const k = e.pointerType === 'touch' ? .0062 : .0046; eye.yaw -= (e.clientX - touch.look.x) * k; eye.pitch = Math.max(-.55, Math.min(1.0, eye.pitch + (e.clientY - touch.look.y) * k * .8)); touch.look.x = e.clientX; touch.look.y = e.clientY; eye.rest = 0; } });
const up = e => { if (touch.stick?.id === e.pointerId) { touch.stick = null; touch.x = touch.y = 0; $('stick').firstChild.style.transform = ''; show($('stick'), false); } if (touch.look?.id === e.pointerId) touch.look = null; }; canvas.addEventListener('pointerup', up); canvas.addEventListener('pointercancel', up);
$('act').onclick = act; $('talk').onclick = e => { if (e.target.closest('.opts')) return; talk.next(); };
let padWas = false; function pad() { const g = [...(navigator.getGamepads?.() || [])].find(Boolean); if (!g) return [0, 0, 0]; const d = v => Math.abs(v) > .15 ? v : 0, b = g.buttons[0]?.pressed; if (b && !padWas) act(); padWas = b; const lx = d(g.axes[2] || 0), ly = d(g.axes[3] || 0); if (lx || ly) { eye.yaw -= lx * .045; eye.pitch = Math.max(-.55, Math.min(1, eye.pitch + ly * .03)); eye.rest = 0; } return [d(g.axes[0] || 0), d(g.axes[1] || 0), g.buttons[7]?.value > .3 || g.buttons[5]?.pressed ? 1 : 0]; }

// ---- talking ----
const talk = {
  open: false, res: null, pick: null, full: '', n: 0,
  say(who, text, opts) { this.open = true; show($('talk')); $('talk').querySelector('p').textContent = opts ? text : ''; $('talk').querySelector('.name').textContent = who; const o = $('talk').querySelector('.opts'); o.replaceChildren(); show($('talk').querySelector('.next'), !opts); this.full = text; this.n = opts ? text.length : 0; this.pick = null; this.who = who; return new Promise(r => { this.res = r; if (opts) { this.pick = i => { if (!opts[i]) return; this.pick = null; S.click(); this.close(); r(i); }; opts.forEach((t, i) => { const b = document.createElement('button'); b.textContent = t; b.onclick = () => this.pick?.(i); o.append(b); }); free(); } }); },
  next() { if (this.pick) return; if (this.n < this.full.length) { this.n = this.full.length; return; } const r = this.res; this.res = null; this.close(); S.click(); r?.(); },
  close() { this.open = false; show($('talk'), false); },
  tick(dt) { if (!this.open) return; const was = this.n | 0; this.n = Math.min(this.full.length, this.n + dt * 46); if ((this.n | 0) > was) S.voice(this.who, this.full[(this.n | 0) - 1], this.full.at(-1)); $('talk').querySelector('p').textContent = this.full.slice(0, this.n | 0); },
};
async function lines(list) { st.busy = true; for (const [w, t] of list) await talk.say(w, t); st.busy = false; }
const STEP = { start: 'walk' }; function goal() { const n = LOST.filter((_, i) => st.got[i]).length, k = STEP[st.step] || st.step; $('goal').textContent = GOALS[k] + (k === 'walk' ? ` (${n} of ${LOST.length})` : k === 'check' ? ` (${Object.keys(st.seen.claims || {}).length} of ${CLAIMS.length})` : ''); show($('goal'), st.started); }
const LOOKAT = { lanterns: [30.5, -12, 2.8], cell: [34.6, -15.4, 1.9], balcony: [44.2, -12, 3] }, VIEW = { lanterns: [43.6, 2.3, -9.4], cell: [36.5, 1.75, -14.3], balcony: [45.7, 1.8, -13.2] }, SUBJECT = { lanterns: V(30, 3.4, -12), cell: V(34.7, 1.05, -17.2), balcony: V(49.6, -.1, -10.7) };
const target = () => { const s = world.spots; if (st.step === 'check') { const c = CLAIMS.find(c => !st.seen.claims?.[c.id]); return c && V(LOOKAT[c.id][0], 0, LOOKAT[c.id][1]); } return ({ walk: V(0, 0, 26), tree: s.dot, hall: s.hall, mira: V(25.6, 0, -16), cell: world.bench, lights: s.screen, balcony: V(48.6, 0, -10.6) })[st.step]; };
const step = k => { st.step = k; goal(); };

// ---- the story ----
async function begin() {
  if (st.started) return; st.started = true; S.startSound(); show($('title'), false); show($('menuBtn')); eye.film = null; eye.first = true; eye.yaw = Math.PI; canvas.focus();
  if (pl.back) { pl.p.set(pl.back.x, ground(pl.back.x, pl.back.z), pl.back.z); pl.back = null; pl.yaw = Math.PI; kan.root.position.copy(pl.p).add(V(1, 1, -1)); stage(st.step); }
  if (st.step === 'start') { await opening(); st.step = 'walk'; await nap(.5); await lines(TALK.start); st.busy = true; if (await talk.say('You', 'What do you say?', ['I will help. Show me the way.', 'What is the AI Core?'])) await lines(TALK.what); await lines(TALK.go); goal(); hint(coarse ? 'Slide your left thumb to walk, right thumb to look around. Slide further to run.' : 'W A S D or arrow keys to walk. Shift to run. Move the mouse to look.'); }
  else { st.busy = false; goal(); }
}
$('play').onclick = begin; $('fresh').onclick = () => { pl.back = null; again(); st.step = 'start'; show($('goal'), false); begin(); };
let hintT = 0; function hint(t, head) { $('hint').replaceChildren(...(head ? [el('b', '', head), document.createElement('br')] : []), t); show($('hint')); hintT = 7; }
async function arrive() { // moving into a place moves the story on
  if (st.busy) return; const p = pl.p;
  if (st.step === 'walk' && p.z < 27) { st.step = 'tree'; await lines(TALK.gate); goal(); }
  else if (st.step === 'hall' && p.x > 19.6 && p.z < -4) { step('mira'); S.good(); }
}
async function mira() { await lines(TALK.mira); if (Object.keys(st.got).length) await lines(TALK.shards); step('cell'); }

// Writing an instruction: one card for each part. A part may stay empty, and then the drones have to guess.
const plans = { tree: {}, cell: {}, lights: {} };
function write(name) {
  const J = JOBS[name], plan = plans[name]; return new Promise(done => {
    const screen = el('p', 'inst'), send = el('button', 'main', J.send), kids = [el('h2', '', J.title), screen], fresh = () => { screen.replaceChildren(el('small', '', `To ${J.to}:`), wordsOf(name, plan) || 'Choose your words below.'); send.disabled = !plan.goal; };
    for (const [k, [label, cards]] of Object.entries(J.parts)) { const box = el('div', cards.length === 3 ? 'cards three' : 'cards'); box.setAttribute('role', 'group'); box.setAttribute('aria-label', label); const bs = cards.map(([id, t]) => { const b = el('button', '', t); b.dataset.card = id; b.onclick = () => { plan[k] = plan[k] === id ? null : id; mark(); S.card(!!plan[k]); fresh(); }; return b; }), mark = () => bs.forEach((b, i) => b.setAttribute('aria-pressed', plan[k] === cards[i][0])); mark(); box.append(...bs); kids.push(el('div', 'lab', label), box); }
    send.onclick = () => { show($('panel'), false); S.send(); canvas.focus(); done(); }; fresh(); S.open(); panel(...kids, send);
  });
}
/** Write, watch, hear what went wrong, change the words, and try again until it works. */
async function job(name, act) {
  st.busy = true; const J = JOBS[name], plan = plans[name];
  for (; ;) {
    await write(name); st.tries++; const bad = faults(name, plan); $('strip').replaceChildren(el('b', '', `To ${J.to}:`), wordsOf(name, plan)); show($('strip')); show($('goal'), false); await act(plan, bad);
    show($('strip'), false); if (!bad.length) { S.good(); kan.happy = 1; await lines([['Kanan', J.yes]]); show($('goal')); st.busy = true; return; }
    await lines(bad.slice(0, name === 'lights' && bad[0] !== 'goal' ? 2 : 1).map(k => ['Kanan', plan[k] ? J.why[plan[k]] : J.blank[k]])); show($('goal')); st.busy = true; stage(st.step); cut();
  }
}
// The camera while the drones work: it stands still and turns after them.
function watch(p, look, f = 52) { const at = V(...p), tall = innerWidth < innerHeight; let l = null, was = 0; eye.film = t => { const q = look(); if (!l) l = q.clone(); else l.lerp(q, 1 - Math.exp(-4 * Math.min(.1, t - was))); was = t; return { p: at, l, f: tall ? f + 18 : f }; }; }
const cut = () => { eye.film = null; eye.first = true; eye.rest = 0; }, stand = (x, z, yaw) => { pl.p.set(x, ground(x, z), z); pl.yaw = yaw; pl.turnTo = null; kan.root.position.set(x + .9, pl.p.y + 1.1, z); };
const above = (v, h) => v.clone().add(V(0, h, 0));

// 1. The thirsty tree: a clear goal, and when to stop.
async function treeJob() {
  st.busy = true; dot.spin = 0; dot.look = pl.p; face(dot.p); if (!st.seen.tree) await lines(TALK.tree); st.seen.tree = true; st.busy = true;
  await job('tree', async plan => {
    const s = world.spots, on = { some: kan.root.position, plant: s.pot, tree: s.tree }[plan.goal]; stand(-2.2, -3.4, -2.4); dot.spin = 0; dot.mood = 'ok'; dot.look = null; watch({ some: [-3.4, 2.3, .4], plant: [1.2, 2.4, -6.2], tree: [-5.6, 2.3, -1.9] }[plan.goal], () => dot.p.clone().lerp(on, .35).add(V(0, -.3, 0)), 50);
    await dot.to(above(s.pool, 1.6), 3.2); await dot.to(above(s.pool, .62), 2); S.splash(s.pool); splash(s.pool, 14); await wait(.7); await dot.to(above(s.pool, 1.9), 2.4); await dot.to(above(on, plan.goal === 'tree' ? 1.35 : 1.7).add(plan.goal === 'tree' ? V(.72, 0, .54) : V()), 3);
    const T = plan.goal === 'some' ? 2.2 : { little: .35, wet: 2.8 }[plan.limit] || 6.5; const tree = plan.goal === 'tree'; let t = 0, k = 0, drip = 0; const pour = dt => { t += dt; k += dt * 46; if ((drip -= dt) < 0) { drip = .09; S.pour(dot.p); } while (k > 1) { k--; const q = dot.p; dust.add(3, q.x + (Math.random() - .5) * .14, q.y - .3, q.z + (Math.random() - .5) * .14, (Math.random() - .5) * .3 - (tree ? .55 : 0), -.6, (Math.random() - .5) * .3 - (tree ? .41 : 0), .06, .62, .9, .95, .95, tree ? .52 : .75); }
      if (tree) { wet.visible = true; const r = Math.min(.93, .25 + t * .3); wet.scale.set(r, 1, r); } if (plan.goal === 'tree' && t > 2.6) { pool.visible = true; pool.position.set(s.tree.x, .012, s.tree.z); const r = Math.min(3.6, 1.15 + (t - 2.6) * .75); pool.scale.set(r, 1, r); } }; jobs.add(pour);
    if (plan.goal === 'some') { await wait(.9); kan.happy = 1; S.bad(); } if (T > 5) { await wait(4); S.chirp(4, dot.p, true); } await wait(T > 5 ? 2.5 : T); jobs.delete(pour); await wait(.7);
  });
  pool.visible = false; await lines(TALK.treeDone); dot.act = false; dot.follow = true; cut(); step('hall');
}
const splash = (p, n) => { for (let i = 0; i < n; i++) dust.add(3, p.x, p.y + .05, p.z, (Math.random() - .5) * 2, 1.2 + Math.random(), (Math.random() - .5) * 2, .05, .8, .97, .97, .9, .6); };

// 2. The power cell: tell the drone what it cannot know, and how to behave.
async function cellJob() {
  await job('cell', async (plan, bad) => {
    const c = cells[{ any: 'grey', best: 'orange', blue: 'blue' }[plan.goal]], dev = people.carrier, D = V(35.0, 0, -11.2); dot.act = true; dev.still = true; dev.a.root.position.copy(D); dev.a.root.rotation.y = -1.2; stand(40.2, -15.6, -1.4); dot.put(37.4, 1.8, -9.4); dot.mood = 'ok';
    watch([29.7, 2.7, -11.6], () => dot.p.clone().lerp(V(35, 1.3, -11.5), .25), 46); await wait(.5); const grab = above(c.position, c.grip); await dot.to(above(grab, .7), 2.6); await dot.to(grab, 1.4); dot.take(c); S.grab(c.position); await wait(.35); await dot.to(above(grab, .8), 1.6);
    if (plan.limit === 'care') { dot.mood = 'lost'; const q = dot.p.clone(); for (let i = 0; i < 7; i++) { await dot.to(above(q, .04).add(V((i % 2 ? .12 : -.12), 0, -.05 * i)), .5); if (i % 2) S.chirp(1, dot.p, true); } await wait(.4); dev.still = false; return; }
    if (plan.limit !== 'slow') { S.whoosh(dot.p); await dot.to(above(D, 1.62), 7.5); S.crash(D); S.chirp(3, dot.p, true); dust.burst(above(D, 1.6), 1, .85, .55); dot.drop(); dot.spin = 9; dot.mood = 'lost'; dot.to(above(D, 2.7).add(V(-1.6, 0, .8)), 3); let vy = 1.6, x = -1.1; const fall = dt => { const o = c.position; vy -= 9 * dt; o.y += vy * dt; o.x += x * dt; o.z -= .5 * dt; c.rotation.z += 5 * dt * (Math.abs(x) > .05 ? 1 : 0); if (o.y < .14) { o.y = .14; vy = Math.abs(vy) > .8 ? -vy * .35 : 0; x *= .6; if (Math.abs(x) < .05) { c.rotation.z = Math.PI / 2; x = 0; } } }; jobs.add(fall); await wait(1.8); await talk.say('Dev', 'Hey! Watch where you fly!'); jobs.delete(fall); dev.still = false; return; }
    await dot.to(V(37.6, 2.5, -9.6), 1.7); await dot.to(V(37.2, 2.5, -13.4), 1.7); await dot.to(above(world.socket, c.grip + .8), 1.7); await dot.to(above(world.socket, c.grip), 1.1); dot.drop(); c.position.copy(world.socket); S.plug(world.socket); dot.to(above(world.socket, 2.2).add(V(-1.4, 0, 1)), 1.6);
    if (bad.length) { await wait(.5); plan.goal === 'best' ? S.fizz(world.socket) : S.empty(world.socket); if (plan.goal === 'best') for (let i = 0; i < 3; i++) { dust.burst(above(world.socket, .5), .42, .36, .42); await wait(.35); } else { core.want = .1; await wait(.9); core.want = 0; } await wait(.8); dev.still = false; return; }
    dust.burst(above(world.socket, .5), .5, .8, 1); watch([35.6, 1.7, -11.4], () => V(37.6, 2.6, -16.8), 58); core.want = .45; glow.want = .4; S.wake(false); await wait(2.6); dev.still = false;
  });
  stage('lights'); await lines(TALK.cellDone); cut(); dot.act = false; step('lights'); st.busy = false;
}

// 3. The lantern evening: all four parts together, for eight drones at once.
async function lightsJob() {
  await job('lights', async (plan, bad) => {
    const wild = plan.goal !== 'row', y = plan.context === 'under' ? 4.1 : 1.75, order = plan.example === 'like' ? [0, 1, 2, 3, 4, 5, 6, 7] : [0, 2, 4, 6, 1, 3, 5, 7], mess = [V(25.6, 2.5, -17.9), V(29, .24, -11.4), V(29.5, .24, -12.3), V(28.5, .24, -12.5), V(33, 5.4, -9), V(24.2, 1.3, -8), V(31.2, .24, -13.8), V(35.6, 3, -12)];
    dot.act = true; dot.put(41.4, 2.3, -13.6); stand(38.2, -13.4, -2.0); watch([21.3, wild ? 3.6 : 2.7, wild ? -13.4 : -14.9], () => V(31.5, wild ? 1.6 : y > 3 ? 3.5 : 2.2, -12), 58);
    await Promise.all(fleet.map(async (d, i) => {
      await wait(.3 + i * .32); d.mood = 'ok'; S.chirp(2, d.p); await d.to(above(d.p, 1.5 + (i % 3) * .3), 2.4); const stolen = i === 1 && !wild && plan.limit !== 'crate', l = lamps8[order[i]], to = wild ? mess[i] : row(i, y);
      if (stolen) { await d.to(above(kan.root.position, .75), 6); kan.held = d; S.chirp(4, kan.root.position, true); await d.to(above(to, .75), 4.2); return; }
      await d.to(above(l.position, 1.5), 5.5); await d.to(above(l.position, l.grip), 2.6); d.take(l); S.grab(l.position); await d.to(above(l.position, 1.6), 3); await d.to(above(to, l.grip), wild ? 4 + i % 3 : 5.2); d.drop(); l.position.copy(to); l.rotation.y = 0; if (!wild) l.hang(7.75); wild ? S.empty(to) : S.lamp(i, to); if (wild) { d.mood = 'lost'; d.spin = 3 + i % 3; } else await d.to(above(to, 1.5).add(V(0, 0, 1.8)), 2.5);
    })); await wait(1.4); kan.held = null; if (!bad.length) { watch([35.2, 1.9, -11.3], () => V(37.6, 2.75, -16.8), 56); core.want = 1; glow.want = 1; S.wake(true); await wait(2.6); }
  });
  stage('check'); await lines(TALK.report); cut(); dot.act = false; st.seen.claims = {}; step('check'); st.busy = false;
}

// 4. The Core sounds sure about three things. The player goes and looks.
async function claim(c) {
  st.busy = true; const q = SUBJECT[c.id]; watch(VIEW[c.id], () => q, 48); face(q); await wait(1.9); const i = await talk.say('Kanan', `${c.ask} Is that true?`, ['Yes, it is true', 'No, it is wrong']); const ok = (i === 0) === c.right; ok ? S.good() : S.bad(); await lines([['Kanan', ok ? c.yes : c.no]]); cut(); if (!ok) return;
  (st.seen.claims ??= {})[c.id] = true; goal(); if (CLAIMS.every(q => st.seen.claims[q.id])) { await lines(TALK.checked); S.grand(); step('balcony'); fleetOut(); sunset(); }
}
/** After the lesson the drones know what to do: four of them fly their rounds over the town. */
function fleetOut() { [[0, 4, 9, 6.2, .22], [-4, -9, 6, 5.2, -.3], [6, -20, 7, 6.8, .26], [2, 14, 7, 5.6, -.24]].forEach(([x, z, r, y, w], i) => { const d = fleet[i]; d.mood = 'ok'; d.round = t => V(x + Math.cos(t * w + i) * r, y + Math.sin(t * .5 + i) * .4, z + Math.sin(t * w + i) * r); }); }
const el = (t, c, x) => { const e = document.createElement(t); if (c) e.className = c; if (x) e.textContent = x; return e; };
function panel(...kids) { const c = el('div', 'card'); c.append(...kids); $('panel').replaceChildren(c); show($('panel')); free(); document.activeElement?.blur?.(); c.querySelector('.main:not(:disabled)')?.focus({ preventScroll: true }); $('panel').scrollTop = 0; }
let todRun = null; function fade(a, b, dur) { todRun = { a, b, t: 0, dur }; } const sunset = () => fade('day', 'sunset', 14);
async function idris() {
  if (st.step !== 'balcony') return chat('idris'); face(V(49.6, 0, -10.4)); await lines(TALK.balcony); step('free'); S.grand(); fade('sunset', 'night', 16); await nap(1.2); st.busy = true;
  const ul = el('ul'); for (const t of SKILLS) ul.append(el('li', '', t)); const p = el('p', 'lab', 'New AI skill: clear instructions'), s = el('p', '', st.tries <= 3 ? 'Your drones understood you the first time, every time.' : `It took you ${st.tries} instructions to finish three jobs. Every mistake showed you which words were missing.`); s.style.marginBottom = '16px'; const row = el('div', 'row'), a = el('button', 'main', 'Walk around at night'), b = el('button', '', 'Play again'); a.onclick = () => { show($('panel'), false); st.busy = false; canvas.focus(); }; b.onclick = () => { again(); }; row.append(a, b); panel(el('h2', '', 'Chapter 1 complete'), p, ul, s, row);
}
function again() { show($('panel'), false); todRun = null; st.tod = ['day', 'day', 0]; setTime('day'); Object.assign(st, { step: 'walk', tries: 0, busy: false, got: {}, seen: {} }); for (const k in plans) plans[k] = {}; pl.p.set(1.5, ground(1.5, 84), 84); pl.yaw = eye.yaw = Math.PI; eye.first = true; eye.film = eye.look = null; kan.held = null; for (const d of fleet) d.round = null; dot.act = false; stage('walk'); kan.root.position.copy(pl.p).add(V(1, 1, -1)); show($('strip'), false); goal(); canvas.focus(); }
const said = {}; async function chat(k) { const [n, t] = PEOPLE[k]; const i = said[k] = (said[k] ?? -1) + 1; st.busy = true; await talk.say(n, t[i % t.length]); st.busy = false; }
function face(p) { pl.turnTo = Math.atan2(p.x - pl.p.x, p.z - pl.p.z); }

function menu() {
  if (!$('panel').hidden) { if ($('panel').dataset.menu) { show($('panel'), false); delete $('panel').dataset.menu; st.pause = false; canvas.focus(); } return; } st.pause = true; const row = (label, items, cur, f) => { const d = el('div', 'row'), bs = items.map((t, i) => { const b = el('button', '', t); b.setAttribute('aria-pressed', i === cur); b.onclick = () => { f(i); bs.forEach((x, k) => x.setAttribute('aria-pressed', k === i)); S.click(); }; return b; }); d.append(...bs); const g = el('div', 'set'); g.append(el('div', 'lab', label), d); return [g]; };
  const back = el('button', 'main', 'Back to the game'); back.onclick = () => menu(); const re = el('button', '', 'Start again'); re.onclick = () => { delete $('panel').dataset.menu; st.pause = false; talk.close(); again(); }; const last = el('div', 'row'); last.append(back, re); const pt = ['day', 'sunset', 'night'];
  panel(el('h2', '', 'Paused'), ...row('Traveller', LOOKS.map(l => l.name), who, wear), ...row('Look', ['Realistic', 'Drawn'], look.real ? 0 : 1, i => switchStyle(i === 0)), ...row('Graphics', ['Auto', ...LEVELS.map(l => l.name)], auto.pin + 1, i => { auto.pin = i - 1; pic.dyn = 1; Object.assign(auto, { n: 0, sum: 0, wait: 0, was: null, miss: 0 }); try { i ? localStorage.setItem('tqc-quality', i - 1) : localStorage.removeItem('tqc-quality'); } catch { } if (i) pic.setLevel(i - 1); }), ...row('Time of day', ['Day', 'Sunset', 'Night'], pt.indexOf(st.tod[2] > .5 ? st.tod[1] : st.tod[0]), i => { todRun = null; st.tod = [pt[i], pt[i], 0]; setTime(...st.tod); }), ...row('Sound', ['All', 'No music', 'Off'], !S.on ? 2 : S.musicOn ? 0 : 1, i => { S.startSound(); S.setSound(i < 2); S.setMusic(i === 0); try { localStorage.setItem('tqc-sound', i < 2 ? '1' : '0'); localStorage.setItem('tqc-music', i === 0 ? '1' : '0'); } catch { } }), last); $('panel').dataset.menu = 1;
} $('menuBtn').onclick = () => { if ($('panel').hidden) menu(); };

// ---- what is close enough to use ----
let near = null; function find() {
  near = null; if (st.busy || st.pause || talk.open) return; const at = (x, z, r) => Math.hypot(pl.p.x - x, pl.p.z - z) < r, C = [];
  if (st.step === 'tree' && at(dot.p.x, dot.p.z, 3)) C.push([0, { label: 'Talk to Dot', go: treeJob }]);
  if (st.step === 'cell' && at(world.bench.x, world.bench.z, 2.3)) C.push([0, { label: 'Tell Dot what to bring', go: cellJob }]);
  if (st.step === 'lights' && at(38.2, -13.6, 2)) C.push([0, { label: 'Write to the Core', go: lightsJob }]);
  if (st.step === 'check') for (const c of CLAIMS) { const [x, z, r] = LOOKAT[c.id]; if (!st.seen.claims?.[c.id] && at(x, z, r)) C.push([0, { label: c.look, go: () => claim(c) }]); }
  if (at(25.6, -16.2, 2.9)) C.push([1, { label: 'Talk to Mira', go: ['mira', 'hall'].includes(st.step) ? mira : () => chat(['check', 'balcony', 'free'].includes(st.step) ? 'clerkDone' : 'clerk') }]);
  for (const [k, x, z, r] of [['stall', -10.6, 12.4, 2.6], ['pair', 7, -18.6, 2.4], ['carrier', people.carrier.a.root.position.x, people.carrier.a.root.position.z, 1.9], ['idris', 49.6, -10.4, 2.6]]) if (at(x, z, r)) C.push([2, { label: 'Talk to ' + PEOPLE[k][0], go: k === 'idris' ? idris : () => chat(k) }]);
  C.sort((a, b) => a[0] - b[0]); near = C[0]?.[1] || null;
}
let label = ''; function prompt() { const t = near && !talk.open ? near.label : ''; if (t === label) return; label = t; show($('act'), !!t); if (t) { $('act').innerHTML = '<kbd>E</kbd><span></span>'; $('act').lastChild.textContent = t; show($('hint'), false); } }

// ---- every frame ----
const turn = (a, b, k) => { let d = (b - a) % (Math.PI * 2); if (d > Math.PI) d -= Math.PI * 2; if (d < -Math.PI) d += Math.PI * 2; return a + d * k; };
function move(dt) {
  if (mouse.edge && !needMouse() && !locked()) { eye.yaw -= mouse.edge * 1.5 * dt; eye.rest = 0; } if (locked() && needMouse()) free();
  let [x, y, r] = pad(); if (keys.has('KeyW') || keys.has('ArrowUp')) y -= 1; if (keys.has('KeyS') || keys.has('ArrowDown')) y += 1; if (keys.has('KeyA') || keys.has('ArrowLeft')) x -= 1; if (keys.has('KeyD') || keys.has('ArrowRight')) x += 1; x += touch.x; y += touch.y; let l = Math.hypot(x, y); if (st.busy || st.pause || talk.open || !st.started) l = 0; if (l > 1) { x /= l; y /= l; l = 1; }
  const run = keys.has('ShiftLeft') || keys.has('ShiftRight') || r || (touch.stick && l > .93), top = run ? 5.4 : 3.0, want = pl.auto || (l > .08 ? top * Math.max(.4, l) : 0), was = pl.yaw; if (want) { const a = pl.auto ? Math.PI : eye.yaw + Math.atan2(-x, -y); pl.yaw = turn(pl.yaw, a, 1 - Math.exp(-11 * dt)); pl.idle = 0; pl.turnTo = null; } else { pl.idle += dt; if (pl.turnTo != null) pl.yaw = turn(pl.yaw, pl.turnTo, 1 - Math.exp(-8 * dt)); }
  pl.v += (want - pl.v) * (1 - Math.exp(-(want > pl.v ? 7 : 12) * dt)); const o = pl.p.clone(); pl.p.x += Math.sin(pl.yaw) * pl.v * dt; pl.p.z += Math.cos(pl.yaw) * pl.v * dt; push(pl.p, .34); pl.p.z = Math.min(100, Math.max(-37, pl.p.z)); pl.p.x = Math.min(edge(pl.p.z) - 2.6, Math.max(-28, pl.p.x)); const g = ground(pl.p.x, pl.p.z); pl.p.y += (g - pl.p.y) * (1 - Math.exp(-16 * dt)); const real = Math.hypot(pl.p.x - o.x, pl.p.z - o.z) / Math.max(dt, .001);
  me.root.position.copy(pl.p); me.root.rotation.y = pl.yaw; let d = pl.yaw - was; if (d > 3.2) d -= 6.283; if (d < -3.2) d += 6.283; me.reach += ((me.reachTo || 0) - me.reach) * (1 - Math.exp(-12 * dt)); me.update(dt, Math.min(real, pl.v + .2), d / Math.max(dt, .001)); return real;
}
function view(dt, t) {
  const tall = innerWidth < innerHeight; let P, L, f = tall ? 74 : 54; eye.rest += dt;
  if (pl.v > .8 && eye.rest > 1.6 && !eye.look) { let d = (pl.yaw - eye.yaw) % 6.2832; if (d > Math.PI) d -= 6.2832; if (d < -Math.PI) d += 6.2832; if (Math.abs(d) < 2.35) eye.yaw += Math.sin(d) * .85 * Math.min(1, (eye.rest - 1.6) * 1.5) * dt; eye.pitch += (.13 - eye.pitch) * dt * .5; }
  if (eye.look) eye.yaw = turn(eye.yaw, Math.atan2(eye.look.x - pl.p.x, eye.look.z - pl.p.z), 1 - Math.exp(-4 * dt));
  if (eye.first) eye.pivot.copy(pl.p); eye.pivot.lerp(pl.p, 1 - Math.exp(-16 * dt)); eye.first = false;
  if (eye.film) { const s = eye.film(t); P = s.p; L = s.l; f = s.f; }
  else {
    const c = Math.cos(eye.pitch), dir = V(Math.sin(eye.yaw) * c, -Math.sin(eye.pitch), Math.cos(eye.yaw) * c), side = V(-Math.cos(eye.yaw), 0, Math.sin(eye.yaw)), o = eye.pivot.clone().add(V(0, 1.5, 0)).addScaledVector(side, tall ? .12 : .42); if (blocked(o.x, o.y, o.z, .12)) o.copy(eye.pivot).add(V(0, 1.5, 0)); const want = (tall ? 4.5 : 3.7) + pl.v * .12; let d = .5; while (d < want) { const q = o.clone().addScaledVector(dir, -d); if (blocked(q.x, q.y, q.z, .22)) break; d += .16; } d = Math.min(d, want) - (d < want ? .12 : 0); eye.dist += (d - eye.dist) * (1 - Math.exp(-(d < eye.dist ? 22 : 3.5) * dt)); P = o.clone().addScaledVector(dir, -eye.dist); L = o.clone().addScaledVector(dir, 4);
  }
  if (params.cam) [P, L, f] = [V(...params.cam[0]), V(...params.cam[1]), params.cam[2] || 50]; cam.position.copy(P); cam.lookAt(L); if (cam.fov !== f || cam.aspect !== innerWidth / innerHeight) { cam.fov = f; cam.aspect = innerWidth / innerHeight; cam.updateProjectionMatrix(); } me.root.visible = !!eye.film || eye.dist > .75;
}
function friends(dt, t, speed) {
  // the mascot keeps to the front right, and drifts towards the goal when the player waits
  const f = V(Math.sin(pl.yaw), 0, Math.cos(pl.yaw)), s = V(-Math.cos(pl.yaw), 0, Math.sin(pl.yaw)), w = pl.p.clone().addScaledVector(s, .95).addScaledVector(f, .75), g = target(); if (g && pl.idle > 3 && !talk.open) { const d = g.clone().sub(pl.p).setY(0); if (d.length() > 3) w.copy(pl.p).addScaledVector(d.normalize(), 1.9); } const wp = w.clone(); push(wp, .3); wp.y = ground(wp.x, wp.z) + 1.02; if (Math.hypot(wp.x - pl.p.x, wp.z - pl.p.z) < .5) wp.y += .9; const k = kan.root.position, was = k.clone(); if (kan.held) k.copy(kan.held.p).add(V(0, -.55, 0)); else k.lerp(wp, 1 - Math.exp(-3.6 * dt)); const v = k.distanceTo(was) / Math.max(dt, .001); const look = talk.open || pl.idle > 1.2 ? Math.atan2(cam.position.x - k.x, cam.position.z - k.z) : Math.atan2(cam.position.x - k.x, cam.position.z - k.z) + Math.min(1, speed / 3) * .55; kan.root.rotation.y = turn(kan.root.rotation.y, look, 1 - Math.exp(-6 * dt)); kan.update(dt, v);
  for (const n in people) { const q = people[n], a = q.a; const far = Math.hypot(a.root.position.x - cam.position.x, a.root.position.z - cam.position.z) > 60; a.root.visible = !far; if (far) continue; let sp = 0;
    if (q.walk) { const p = a.root.position, stop = q.still || Math.hypot(p.x - pl.p.x, p.z - pl.p.z) < 1.7; q.dir ??= 1; if (!stop) { p.x += q.dir * 1.15 * dt; sp = 1.15; if (p.x > q.walk[1]) q.dir = -1; if (p.x < q.walk[0]) q.dir = 1; } a.root.rotation.y = turn(a.root.rotation.y, q.still ? a.root.rotation.y : stop ? Math.atan2(pl.p.x - p.x, pl.p.z - p.z) : q.dir * Math.PI / 2, 1 - Math.exp(-5 * dt)); }
    else { const dx = pl.p.x - q.x, dz = pl.p.z - q.z, d = Math.hypot(dx, dz); let y = 0; if (d < 4.5) { y = Math.atan2(dx, dz) - q.ry; y = Math.max(-1, Math.min(1, Math.atan2(Math.sin(y), Math.cos(y)))); } a.lookY += (y - a.lookY) * (1 - Math.exp(-5 * dt)); if (n === 'clerk') a.pose = d < 4 ? 'talk' : 'write'; if (n === 'idris') a.pose = d < 3.5 ? 'talk' : 'idle'; } a.update(dt, sp); }
  const b = target(); beacon.visible = !!b && st.started && !eye.film; if (b) { const y = { walk: 5.2, tree: 2.5, hall: 7.6, mira: 2.5, cell: 2.6, lights: 2.7, check: 2.4, balcony: 2.4 }[st.step]; beacon.position.set(st.step === 'balcony' ? 49.6 : b.x, y + Math.sin(t * 2.4) * .14, { mira: -18.2, balcony: -10.4, cell: -5.7, lights: -14.6 }[st.step] ?? b.z); const s = Math.max(1, Math.min(5, beacon.position.distanceTo(cam.position) * .045)); beacon.scale.set(s, s * 1.35, s); beacon.rotation.y = t * 1.8; }
}
const spot = V(); let arrowOn = null; function pointer() {
  const e = $('arrow'); let on = beacon.visible && !talk.open && !st.busy; if (on) { spot.copy(beacon.position).applyMatrix4(cam.matrixWorldInverse); const back = spot.z > 0; spot.applyMatrix4(cam.projectionMatrix); let x = spot.x, y = spot.y; if (back) { x = -x; y = -y; } on = back || Math.abs(x) > .94 || Math.abs(y) > .94; if (on) { const right = x > 0; const a = back || Math.abs(x) > Math.abs(y) * .6 ? (right ? 0 : 180) : (y > 0 ? -90 : 90); e.style.left = a === 180 ? '34px' : a === 0 ? 'calc(100% - 34px)' : '50%'; e.style.top = a === -90 ? ($('strip').hidden ? '96px' : '190px') : '45%'; e.style.transform = `translate(-50%,-50%) rotate(${a}deg)`; } } if (on !== arrowOn) show(e, arrowOn = on);
}
function lampsNear() { const c = pl.p; world.lamps.sort((a, b) => Math.hypot(a[0] - c.x, a[2] - c.z) - Math.hypot(b[0] - c.x, b[2] - c.z)); U.uLights.value.forEach((v, i) => { const l = world.lamps[i]; l ? v.set(...l) : v.set(0, -999, 0, 1); }); }
// Auto graphics: watches the real frame time, first lowers the sharpness, then the level.
const auto = { pin: -1, sum: 0, n: 0, wait: 0, was: null };
function tune(ms) {
  if (params.q !== undefined || document.hidden || ms > 250 || st.pause) return; auto.wait += ms; if (auto.wait < 1400) return; auto.sum += ms; if (++auto.n < 45) return; const m = auto.sum / auto.n, w = auto.was; auto.sum = auto.n = 0;
  if (w && m > w.m * .93) { pic.setLevel(w.level); pic.dyn = w.dyn; auto.was = null; if (++auto.miss >= 2) return void (auto.wait = -1e9); auto.wait = -8000; return; } // no faster: the limit is elsewhere, so take the sharper picture back
  auto.was = null; if (m <= (coarse ? 37 : 24)) return; const now = { m, level: pic.level, dyn: pic.dyn };
  if (pic.dyn > .8) pic.dyn = .78; else if (auto.pin < 0 && pic.level > 0) { pic.setLevel(pic.level - 1); pic.dyn = 1; } else if (pic.dyn > .6) pic.dyn = .6; else { if (look.real && !style.pin && m > 60 && !st.busy) { switchStyle(false, false); hint('This device was slow with the realistic look, so the drawn look is on. You can change it in the menu.'); } return; } auto.was = now; auto.wait = 0;
} auto.miss = 0;

let last = 0, time = 0;
function tick(now) {
  const ms = last ? now - last : 16; last = now; const dt = Math.min(.05, ms / 1000) * (params.speed || 1); if (!params.manual) requestAnimationFrame(tick); sim(dt); draw(); tune(ms);
}
const look3 = V(), camYaw = () => { cam.getWorldDirection(look3); return Math.atan2(look3.x, look3.z); };
function sim(dt) {
  if (st.pause) dt = 0; time += dt; U.uTime.value = time; reel(dt); const sp = move(dt); gather(time); machines(dt); view(dt, time); friends(dt, time, sp); talk.tick(dt); if (st.started) { arrive(); find(); prompt(); } if (hintT > 0 && (hintT -= dt) <= 0) show($('hint'), false);
  if (todRun) { todRun.t += dt / todRun.dur; const k = Math.min(1, todRun.t); st.tod = k >= 1 ? [todRun.b, todRun.b, 0] : [todRun.a, todRun.b, smooth(0, 1, k)]; setTime(...st.tod); if (k >= 1) todRun = null; }
  const hall = cam.position.x > 19 && cam.position.x < 45.5 && cam.position.z < -4 && cam.position.z > -20; dust.gain.value = look.real ? .32 - .26 * U.uStars.value : 1; dust.update(dt, cam, { hall, dune: pl.p.z > 34, ground, spout: world.spout }); const late = st.tod[2] > .5 ? st.tod[1] : st.tod[0]; S.world({ cam: cam.position, yaw: eye.film ? camYaw() : eye.yaw, hall, dune: cam.position.z > 34, night: late === 'night', sunset: late === 'sunset', awake: glow.v, core: world.core, spout: world.spout, drones: [dot, ...fleet], talking: talk.open, paused: st.pause }); lampsNear(); pointer(); keep(dt);
}
// remembers where the player is, for the next visit
let keepT = 0; function keep(dt) { if (!st.started || st.pause || (keepT += dt) < 3) return; keepT = 0; try { st.step === 'start' ? 0 : localStorage.setItem('tqc-save', JSON.stringify({ step: st.step, tries: st.tries, got: st.got, x: pl.p.x, z: pl.p.z, tod: todRun ? [todRun.b, todRun.b, 0] : st.tod })); } catch { } }
function draw() { pic.resize(innerWidth, innerHeight); pic.render(scene, cam, V(6, pl.p.y, pl.p.z - 14), dust.scene); } // shadows follow the player's place, never the camera, so turning around cannot switch far shadows on and off
const onStep = run => { if (!st.started) return; const sand = pl.p.z > 34.3; S.step(run, sand, pl.p.x > 19 && pl.p.x < 45 && pl.p.z < -4); if (sand) dust.puff(pl.p, run); };
canvas.addEventListener('webglcontextlost', e => { e.preventDefault(); $('loadText').textContent = 'The graphics stopped. Please reload the page.'; show($('load')); });
if (params.manual) window.game = { film, auto, style, switchStyle, plans, dress, stage, step, dot: () => dot, core: () => core, fleet: () => fleet, st, pl, eye, talk, sim, draw, S, begin, act, world: () => world, near: () => near, pic: () => pic, setTime, cam, params, kan: () => kan };
const start = d => boot(d); if (window.claude?.hot?.ready) window.claude.hot.ready(start); else start(window.claude?.hot?.data);
