import * as THREE from '../vendor/three.module.js';
import { U, setTime, mat, KIND } from './look.js';
import { Picture, LEVELS } from './picture.js';
import { buildWorld, ground, push, blocked, edge } from './world.js';
import { person, mascot } from './people.js';
import { Dust } from './dust.js';
import { V, lerp, smooth, col } from './shapes.js';
import * as S from './sound.js';
import { LETTERS, CARDS, TESTS, follow, CHECK, FILM, GOALS, TALK, PEOPLE } from './story.js';

const $ = i => document.getElementById(i), show = (e, v = true) => { e.hidden = !v; }, nap = s => new Promise(r => setTimeout(r, s * 1000)), frame = () => new Promise(r => requestAnimationFrame(() => setTimeout(r, 0)));
const params = window.__test || {}; // set by the test tool only
const bar = async (k, t) => { $('bar').firstChild.style.width = k * 100 + '%'; $('loadText').textContent = t; await frame(); };

const canvas = $('view'), scene = new THREE.Scene(), cam = new THREE.PerspectiveCamera(56, 1, .08, 1400);
let pic, world, me, kan, dust, people = {}, papers = [], beacon, heldLetter;
const st = { step: 'start', letter: 0, first: 0, tries: 0, got: {}, tests: 0, tod: ['day', 'day', 0], started: false, busy: true };
const pl = { p: V(-1, 0, 88), v: 0, yaw: Math.PI, vel: V(), idle: 0 };
const eye = { yaw: Math.PI, pitch: .13, dist: 3.4, pivot: V(), rest: 9, film: null };
const keys = new Set(), touch = { stick: null, look: null, x: 0, y: 0 }; let coarse = matchMedia('(pointer:coarse)').matches; if (coarse) document.body.classList.add('touch');

// ---- start up ----
async function boot(saved) {
  if (!saved?.step && !params.manual) try { const k = JSON.parse(localStorage.getItem('kd-save')); if (GOALS[{ town: 'hall' }[k?.step] || k?.step] && k.letter < LETTERS.length && Number.isFinite(k.x + k.z)) saved = k; } catch { }
  try {
    await bar(.12, 'Loading the game'); await Promise.all([document.fonts.load('700 40px Mali'), document.fonts.load('700 40px Atkinson')]).catch(() => 0);
    await bar(.25, 'Building the canyon and the town'); world = buildWorld(scene);
    await bar(.6, 'Calling the people'); try { who = localStorage.getItem('kd-who') || who; } catch { } dress(who); kan = mascot(); scene.add(kan.root); cast(); extras(); dust = new Dust();
    await bar(.8, 'Mixing the colours'); pic = new Picture(canvas); let q = null; try { q = localStorage.getItem('kd-quality'); if (localStorage.getItem('kd-sound') === '0') S.setSound(false); } catch { } auto.pin = q !== null && LEVELS[+q] ? +q : -1; pic.setLevel(params.q ?? (auto.pin >= 0 ? auto.pin : coarse || (navigator.hardwareConcurrency || 8) <= 4 ? 1 : 2));
  } catch (e) { console.error(e); $('loadText').textContent = 'This browser could not start the 3D view. Please update it, or try Chrome, Edge or Safari on another device.'; return; }
  if (saved?.step && saved.step !== 'start') Object.assign(st, { step: saved.step, letter: saved.letter | 0, first: saved.first | 0 }), pl.p.set(saved.x, ground(saved.x, saved.z), saved.z), st.tod = saved.tod || st.tod;
  else pl.p.y = ground(pl.p.x, pl.p.z);
  kan.root.position.copy(pl.p).add(V(1, 1, -1)); eye.pivot.copy(pl.p); setTime(...st.tod); eye.film = t => { const tall = innerWidth < innerHeight; return { p: V(7 + Math.sin(t * .07) * 2, ground(7, 104) + 5.5, 105.5), l: V(-1, 12.5, 40), f: tall ? 74 : 54 }; };
  await bar(.95, 'Almost there'); tick(performance.now()); await frame(); requestAnimationFrame(tick); show($('load'), false); show($('title')); if (st.step !== 'start') { $('play').textContent = 'Continue'; show($('fresh')); } if (saved?.started) begin();
}
window.claude?.hot?.snapshot?.(() => ({ step: st.step, letter: st.letter, first: st.first, x: pl.p.x, z: pl.p.z, tod: st.tod, started: st.started }));

// The player: a young man by default, or a young woman.
let who = 'boy'; const LOOKS = { boy: { hairStyle: 'short', top: 0x3f4c8c, height: 1.03 }, girl: { hairStyle: 'bob' } };
function dress(k) {
  who = LOOKS[k] ? k : 'boy'; const old = me; me = person({ bag: 0x8c9468, cape: 0xf3e4c9, detail: 1.1, ...LOOKS[who] }); me.step = onStep; me.root.position.copy(pl.p); me.root.rotation.y = pl.yaw; scene.add(me.root); if (heldLetter) me.b.handR.add(heldLetter); if (old) { scene.remove(old.root); old.mesh.geometry.dispose(); }
  for (const b of document.querySelectorAll('[data-who]')) b.setAttribute('aria-pressed', b.dataset.who === who); }
for (const b of document.querySelectorAll('[data-who]')) b.onclick = () => { dress(b.dataset.who); try { localStorage.setItem('kd-who', who); } catch { } };
function cast() {
  const put = (k, o, x, z, ry, pose, y = 0) => { const a = person(o); a.root.position.set(x, y, z); a.root.rotation.y = ry; a.pose = pose; scene.add(a.root); people[k] = { a, x, z, ry, y }; return people[k]; };
  put('clerk', { skin: 0x9a5c3c, hairStyle: 'bun', hair: 0x2a1c20, top: 0xf0dfc4, apron: 0x46518f, legs: 0x5b4a62 }, 25.6, -18.25, 0, 'write');
  put('stall', { skin: 0xb8764c, hairStyle: 'scarf', cap: 0x5a74b8, top: 0xf0dfc4, belt: 0xb9543c, legs: 0x8b6a5a }, -12.2, 12.4, Math.PI / 2, 'write');
  put('pair', { skin: 0x8a5236, hairStyle: 'short', top: 0xf0dfc4, belt: 0xa9705a, legs: 0xb79a78 }, 6.6, -19.0, .9, 'talk'); put('pair2', { skin: 0xc08258, hairStyle: 'bun', hair: 0x4a2c28, top: 0x5b78b5, belt: 0xe8b48a, legs: 0xd8bd97 }, 7.6, -18.2, .9 + Math.PI, 'chat');
  put('carrier', { skin: 0xa9683f, hairStyle: 'cap', cap: 0x3f4a86, top: 0xf0dfc4, legs: 0x4a4356 }, 33, -9.4, Math.PI / 2, 'idle').walk = [22.5, 41];
  put('idris', { skin: 0x8f583a, hairStyle: 'short', hair: 0xa9a2a6, beard: 0xb5aeb0, glasses: true, top: 0xb88f6a, belt: 0x6d4838, shawl: 0x46518f, robe: true }, 49.6, -10.4, -Math.PI / 2 - .3, 'idle');
}
function extras() {
  const plain = (geo, c, kind = KIND.FLAT) => { const n = geo.attributes.position.count, k = col(c), a = new Float32Array(n * 3), x = new Float32Array(n * 2); for (let i = 0; i < n; i++) { a.set([k.r, k.g, k.b], i * 3); x[i * 2] = .35; } geo.setAttribute('aCol', new THREE.BufferAttribute(a, 3)); geo.setAttribute('aX', new THREE.BufferAttribute(x, 2)); return new THREE.Mesh(geo, mat(kind)); };
  for (let i = 0; i < 26; i++) { const m = plain(new THREE.BoxGeometry(.34, .02, .23), i % 3 ? 0xfaf0dc : 0xf6d7a0); m.visible = false; scene.add(m); papers.push({ m, t: -1 }); }
  for (const [x, z] of LOST) { const m = plain(new THREE.BoxGeometry(.42, .03, .28), 0xfdf6e6); m.position.set(x, ground(x, z) + .5, z); m.visible = false; scene.add(m); lost.push(m); }
  heldLetter = plain(new THREE.BoxGeometry(.24, .015, .16), 0xfaf0dc); heldLetter.visible = false; me.b.handR.add(heldLetter); heldLetter.position.set(-.02, -.07, .06); heldLetter.rotation.set(1.2, 0, .2);
  beacon = plain(new THREE.OctahedronGeometry(.2), 0xb9dc3f); beacon.scale.set(1, 1.35, 1); scene.add(beacon); beacon.visible = false;
}

// Lost letters on the way down. Walk into one to pick it up.
const LOST = [[-1.5, 74], [3.5, 62], [-2.5, 50], [1.5, 38]], lost = [];
function gather(t) { let n = 0; lost.forEach((m, i) => { const on = !st.got[i] && st.started && !film.on && ['walk', 'town'].includes(st.step); m.visible = on; if (st.got[i]) n++; if (!on) return; m.rotation.set(.5, t * 1.4 + i, Math.sin(t * 2 + i) * .3); m.position.y = ground(LOST[i][0], LOST[i][1]) + .6 + Math.sin(t * 2.2 + i) * .1; if (!st.busy && Math.hypot(m.position.x - pl.p.x, m.position.z - pl.p.z) < 1.35) { st.got[i] = true; S.good(); dust.burst(m.position.clone(), .99, .95, .85); goal(); } }); return n; }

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
  for (let i = 0; i < 9; i++) fly(V(16 + (i % 3) * 3, 13 + (i * 5) % 6, 60 + i * 4), V(-22 + (i % 4) * 3, 17 + (i * 3) % 7, 82 + i * 2), 5, .3 + i * .3, 2.5); film.blown = false;
  await new Promise(r => film.done = r); kan.root.visible = true; eye.first = true; eye.rest = 0; eye.dist = 3.7;
}
function reel(dt) { if (!film.on) return; film.t += dt; if (film.t > 6.4 && !film.blown) { film.blown = true; const p = pl.p; for (let i = 0; i < 13; i++) fly(p.clone().add(V(6.5 + i % 3, .5 + (i * 7) % 5 * .62, -1.5 + (i * 5) % 9)), p.clone().add(V(-7.5, 1.4 + (i * 3) % 5 * .7, -9 + (i * 5) % 9)), 2.3, .15 + i * .3, .7); } const c = FILM.find(([a, b]) => film.t > a && film.t < b); show($('cap'), !!c); if (c) $('cap').textContent = c[2]; if (film.t > 11.8) kan.root.visible = true; if (film.t > 16.5) film.end(); }

// ---- controls ----
const act = () => { if (film.on) film.end(); else if (talk.open) talk.next(); else if (near) { S.click(); near.go(); } };
addEventListener('keydown', e => { if (e.repeat && !['ArrowUp', 'ArrowDown', 'ArrowLeft', 'ArrowRight'].includes(e.key)) return; if (e.key === 'Escape') { if (st.started) menu(); return; } const inBtn = document.activeElement?.tagName === 'BUTTON' && (e.key === 'Enter' || e.key === ' '); if (inBtn) return; keys.add(e.code); if (['KeyE', 'Space', 'Enter'].includes(e.code)) { e.preventDefault(); act(); } if (/^Arrow/.test(e.code)) e.preventDefault(); if (talk.open && /^[1-3]$/.test(e.key)) talk.pick?.(+e.key - 1); });
addEventListener('keyup', e => keys.delete(e.code)); addEventListener('blur', () => keys.clear()); for (const n of ['gesturestart', 'dblclick']) document.addEventListener(n, e => e.preventDefault()); canvas.addEventListener('contextmenu', e => e.preventDefault());
// Mouse look: the mouse is held by the game while you walk, and let go for answers and menus.
// Where the page's frame does not allow that, moving the mouse still turns the view, and the left and right edges keep turning it.
const mouse = { x: null, edge: 0, ours: false, no: false }; const locked = () => document.pointerLockElement === canvas, needMouse = () => !st.started || film.on || st.pause || !$('panel').hidden || !$('mail').hidden || (talk.open && !!talk.pick);
const turnBy = (dx, dy) => { eye.yaw -= dx * .0026; eye.pitch = Math.max(-.55, Math.min(1, eye.pitch + dy * .0021)); eye.rest = 0; };
function hold() { if (coarse || mouse.no || locked() || needMouse()) return; try { const q = canvas.requestPointerLock(); q?.catch?.(() => 0); } catch { mouse.no = true; } }
const free = () => { if (locked()) { mouse.ours = true; document.exitPointerLock(); } };
document.addEventListener('pointerlockchange', () => { mouse.x = null; mouse.edge = 0; if (locked()) { mouse.ours = false; show($('hint'), false); if (needMouse()) return free(); } else if (!mouse.ours && st.started && !st.pause && $('panel').hidden) menu(); mouse.ours = false; });
document.addEventListener('mousemove', e => { if (coarse || touch.look) return; if (locked()) { if (Math.abs(e.movementX) < 400) turnBy(e.movementX, e.movementY); return; } if (needMouse() || e.target !== canvas) { mouse.x = null; mouse.edge = 0; return; } if (mouse.x !== null) turnBy((e.clientX - mouse.x) * 1.5, (e.clientY - mouse.y) * 1.3); mouse.x = e.clientX; mouse.y = e.clientY; const k = e.clientX / innerWidth; mouse.edge = k < .06 ? -1 : k > .94 ? 1 : 0; });
document.documentElement.addEventListener('mouseleave', () => { mouse.x = null; mouse.edge = 0; });
document.addEventListener('click', e => { if (e.target.closest?.('button,#talk')) setTimeout(hold, 0); });
canvas.addEventListener('pointerdown', e => { document.activeElement?.blur?.(); if (st.started) S.startSound(); if (e.pointerType === 'touch' && !coarse) { coarse = true; document.body.classList.add('touch'); } try { canvas.setPointerCapture(e.pointerId); } catch { } if (film.on) return; if (talk.open) { talk.next(); return; } if (!st.started) return; if (e.pointerType === 'mouse') { if (locked()) { if (near) act(); return; } hold(); } if (e.pointerType === 'touch' && e.clientX < innerWidth * .5 && !touch.stick) { touch.stick = { id: e.pointerId, x: e.clientX, y: e.clientY }; const k = $('stick'); k.style.left = e.clientX + 'px'; k.style.top = e.clientY + 'px'; show(k); } else if (!touch.look) touch.look = { id: e.pointerId, x: e.clientX, y: e.clientY }; });
canvas.addEventListener('pointermove', e => { if (touch.stick?.id === e.pointerId) { let x = (e.clientX - touch.stick.x) / 52, y = (e.clientY - touch.stick.y) / 52; const l = Math.hypot(x, y); if (l > 1) { x /= l; y /= l; } touch.x = x; touch.y = y; $('stick').firstChild.style.transform = `translate(${x * 40}px,${y * 40}px)`; } else if (touch.look?.id === e.pointerId && !locked()) { const k = e.pointerType === 'touch' ? .0062 : .0046; eye.yaw -= (e.clientX - touch.look.x) * k; eye.pitch = Math.max(-.55, Math.min(1.0, eye.pitch + (e.clientY - touch.look.y) * k * .8)); touch.look.x = e.clientX; touch.look.y = e.clientY; eye.rest = 0; } });
const up = e => { if (touch.stick?.id === e.pointerId) { touch.stick = null; touch.x = touch.y = 0; $('stick').firstChild.style.transform = ''; show($('stick'), false); } if (touch.look?.id === e.pointerId) touch.look = null; }; canvas.addEventListener('pointerup', up); canvas.addEventListener('pointercancel', up);
$('act').onclick = act; $('talk').onclick = e => { if (e.target.closest('.opts')) return; talk.next(); };
let padWas = false; function pad() { const g = [...(navigator.getGamepads?.() || [])].find(Boolean); if (!g) return [0, 0, 0]; const d = v => Math.abs(v) > .15 ? v : 0, b = g.buttons[0]?.pressed; if (b && !padWas) act(); padWas = b; const lx = d(g.axes[2] || 0), ly = d(g.axes[3] || 0); if (lx || ly) { eye.yaw -= lx * .045; eye.pitch = Math.max(-.55, Math.min(1, eye.pitch + ly * .03)); eye.rest = 0; } return [d(g.axes[0] || 0), d(g.axes[1] || 0), g.buttons[7]?.value > .3 || g.buttons[5]?.pressed ? 1 : 0]; }

// ---- talking ----
const talk = {
  open: false, res: null, pick: null, full: '', n: 0,
  say(who, text, opts) { this.open = true; show($('talk')); $('talk').querySelector('p').textContent = opts ? text : ''; $('talk').querySelector('.name').textContent = who; const o = $('talk').querySelector('.opts'); o.replaceChildren(); show($('talk').querySelector('.next'), !opts); this.full = text; this.n = opts ? text.length : 0; this.pick = null; if (who === 'Kanan') S.chirp(3); return new Promise(r => { this.res = r; if (opts) { this.pick = i => { if (!opts[i]) return; this.pick = null; S.click(); this.close(); r(i); }; opts.forEach((t, i) => { const b = document.createElement('button'); b.textContent = t; b.onclick = () => this.pick?.(i); o.append(b); }); free(); } }); },
  next() { if (this.pick) return; if (this.n < this.full.length) { this.n = this.full.length; return; } const r = this.res; this.res = null; this.close(); S.click(); r?.(); },
  close() { this.open = false; show($('talk'), false); },
  tick(dt) { if (!this.open) return; this.n = Math.min(this.full.length, this.n + dt * 62); $('talk').querySelector('p').textContent = this.full.slice(0, this.n | 0); },
};
async function lines(list) { st.busy = true; for (const [w, t] of list) await talk.say(w, t); st.busy = false; }
function goal() { const n = LOST.filter((_, i) => st.got[i]).length; const t = GOALS[{ start: 'walk', walk: 'walk', town: 'hall', clerk: 'clerk', sort: 'sort', sorter: 'sorter', balcony: 'balcony', free: 'free' }[st.step]]; $('goal').textContent = t + (st.step === 'sort' ? ` (${st.letter + 1} of ${LETTERS.length})` : ['start', 'walk'].includes(st.step) ? ` (${n} of ${LOST.length})` : ''); show($('goal'), st.started); }
const target = () => ({ walk: V(0, 0, 26), town: world.spots.hall, clerk: V(25.6, 0, -16), sort: V(38.2, 0, -15), sorter: V(35.6, 0, -7.2), balcony: V(48.6, 0, -10.6) })[st.step];

// ---- the story ----
async function begin() {
  if (st.started) return; st.started = true; S.startSound(); show($('title'), false); show($('menuBtn')); eye.film = null; eye.first = true; eye.yaw = Math.PI; canvas.focus();
  if (st.step === 'start') { await opening(); st.step = 'walk'; await nap(.5); await lines(TALK.start); st.busy = true; if (await talk.say('You', 'What do you say?', ['I will help. Show me the way.', 'What is an AI sorter?'])) await lines(TALK.what); await lines(TALK.go); goal(); hint(coarse ? 'Slide your left thumb to walk, right thumb to look around. Slide further to run.' : 'W A S D or arrow keys to walk. Shift to run. Move the mouse to look.'); }
  else { st.busy = false; goal(); if (st.step === 'sort') openLetter(); }
}
$('play').onclick = begin; $('fresh').onclick = () => { again(); st.step = 'start'; show($('goal'), false); begin(); };
let hintT = 0; function hint(t) { $('hint').textContent = t; show($('hint')); hintT = 7; }
async function arrive() { // moving into a place moves the story on
  if (st.busy) return; const p = pl.p;
  if (st.step === 'walk' && p.z < 27) { st.step = 'town'; await lines(TALK.gate); goal(); }
  else if ((st.step === 'town' || st.step === 'walk') && p.x > 19.6 && p.z < -4) { st.step = 'clerk'; goal(); S.good(); }
}
async function clerk() { await lines(Object.keys(st.got).length ? TALK.letters : TALK.noletters); await lines(TALK.clerk); st.step = 'sort'; st.letter = 0; st.first = 0; st.tries = 0; goal(); openLetter(); }
function openLetter() { const l = LETTERS[st.letter], m = $('mail'); m.querySelector('small').textContent = 'From: ' + l.from; m.querySelector('h2').textContent = l.subject; m.querySelector('p').textContent = l.body; show(m); show($('strip'), false); st.busy = true; heldLetter.visible = true; S.whoosh(); }
$('mail').querySelector('button').onclick = () => { show($('mail'), false); const l = LETTERS[st.letter]; $('strip').innerHTML = '<b></b><span></span>'; $('strip').firstChild.textContent = l.subject; $('strip').lastChild.textContent = `From ${l.from}. Tap to read again.`; show($('strip')); st.busy = false; S.click(); canvas.focus(); }; $('strip').onclick = () => { if (!talk.open) openLetter(); };
function fly(from, to, dur = .7, delay = 0, h = 1.2) { const p = papers.find(q => q.t < 0) || papers[0]; Object.assign(p, { from: from.clone(), to: to.clone(), dur, t: 0, delay, h }); return nap(dur + delay); }
async function drop(b) {
  const l = LETTERS[st.letter]; st.busy = true; heldLetter.visible = false; face(b.pos); me.reachTo = 1; S.whoosh(); await fly(me.root.position.clone().add(V(0, 1.2, 0)), b.slot, .55, 0, .5); me.reachTo = 0;
  if (b.name === l.to) { S.good(); kan.happy = 1; dust.burst(b.slot.clone().add(V(0, .2, .3)), .73, .87, .25); if (!st.tries) st.first++; show($('strip'), false); await talk.say('Kanan', `${b.name}. Yes! ${l.why}`); st.letter++; st.tries = 0; if (st.letter < LETTERS.length) { goal(); openLetter(); } else { await lines(TALK.sorted); st.step = 'sorter'; st.letter = 0; goal(); } }
  else { S.bad(); st.tries++; await fly(b.slot, me.root.position.clone().add(V(0, 1.2, 0)), .6, 0, .9); heldLetter.visible = true; const help = { Reply: 'Reply is for letters where someone waits for an answer from us.', Archive: 'Archive means nobody has to do anything more.', Forward: 'Forward is for work that another team must do.' }[b.name]; await talk.say('Kanan', `Hmm, not ${b.name}. ${help} ${st.tries > 1 ? 'Read the last line of the letter once more.' : 'What does this letter need?'}`); st.busy = false; }
}
const plan = { job: null, rules: new Set(), unsure: null };
const words = () => [CARDS.job.cards.find(c => c[0] === plan.job), ...CARDS.rules.cards.filter(c => plan.rules.has(c[0])), CARDS.unsure.cards.find(c => c[0] === plan.unsure)].filter(Boolean).map((c, i, a) => i === a.length - 1 && plan.unsure ? 'If you are not sure: ' + c[1] : c[1]).join(' ');
function write() { // the player puts the instructions together from cards
  return new Promise(done => {
    const paper = el('p', 'inst'), test = el('button', 'main', `Test it with ${TESTS.length} letters`), kids = [el('h2', '', 'Write the instructions'), paper], fresh = () => { paper.textContent = words() || 'Your instructions will show here.'; test.disabled = !plan.job; };
    for (const [k, g] of Object.entries(CARDS)) { const box = el('div', 'cards'); box.setAttribute('role', 'group'); box.setAttribute('aria-label', g.label); const bs = g.cards.map(([id, t]) => { const b = el('button', '', t); b.dataset.card = id; b.onclick = () => { if (g.one) plan[k] = plan[k] === id ? null : id; else plan[k].has(id) ? plan[k].delete(id) : plan[k].add(id); mark(); S.click(); fresh(); }; return b; }); const mark = () => bs.forEach((b, i) => b.setAttribute('aria-pressed', g.one ? plan[k] === g.cards[i][0] : plan[k].has(g.cards[i][0]))); mark(); box.append(...bs); kids.push(el('div', 'lab', g.label), box); }
    test.onclick = () => { show($('panel'), false); S.click(); canvas.focus(); done(); }; fresh(); panel(...kids, test);
  });
}
function check() { // the machine wrote a letter: compare it with the facts
  return new Promise(done => {
    const f = el('div', 'fact', CHECK.fact), d = el('p', 'inst', CHECK.draft), note = el('p', 'lab', CHECK.ask), box = el('div', 'cards'), intro = el('p', '', 'The sorter also wrote an answer to Bela. Check it before it goes out.'); intro.style.marginBottom = '10px';
    CHECK.options.forEach((t, i) => { const b = el('button', '', t); b.dataset.part = i; b.onclick = () => { if (i !== CHECK.right) { S.bad(); st.slips = (st.slips | 0) + 1; b.disabled = true; note.textContent = CHECK.no; return; } S.good(); show($('panel'), false); canvas.focus(); done(); }; box.append(b); }); panel(el('h2', '', 'Check the machine'), intro, f, d, note, box);
  });
}
async function sorter() {
  st.busy = true; face(world.sorter.clone().add(V(0, 0, 2))); if (!st.taught) await talk.say('AI Mail Sorter', 'Ready. My instructions say only: "Sort the mail." I do not know what that means. Please write new ones.'); st.taught = true;
  const top = V(35.6, 3.9, -5.6); let r; do {
    await write(); st.tests++; r = follow(plan); for (const [, to, ok] of r.out) { const b = world.bins.find(q => q.name === to), at = b ? b.slot : V(27.2, 1.15, -17); S.whoosh(); eye.look = b ? b.pos : at; await fly(top, at, .8, 0, 2.2); dust.burst(at.clone().add(V(0, .2, .3)), ...(ok ? [.73, .87, .25] : [.9, .42, .3])); ok ? S.click() : S.bad(); await nap(.1); } eye.look = null; await result(r);
  } while (!r.good);
  S.grand(); kan.happy = 1; await check(); await lines([['Kanan', CHECK.yes]]); st.busy = true; world.bins.forEach((b, k) => { for (let j = 0; j < 5; j++) fly(top.clone().add(V((j % 3) - 1, 0, 0)), b.slot, 1.1, j * .28 + k * .12, 2.4); }); await lines(TALK.taught); st.step = 'balcony'; goal(); sunset();
}
const el = (t, c, x) => { const e = document.createElement(t); if (c) e.className = c; if (x) e.textContent = x; return e; };
function panel(...kids) { const c = el('div', 'card'); c.append(...kids); $('panel').replaceChildren(c); show($('panel')); free(); document.activeElement?.blur?.(); c.querySelector('.main:not(:disabled)')?.focus({ preventScroll: true }); $('panel').scrollTop = 0; }
function result(r) { return new Promise(done => { const ok = r.out.filter(o => o[2]).length, ol = el('ol'); for (const [n, to, g, why] of r.out) { const li = el('li'); li.append(el('b', '', n), document.createElement('br'), el('span', g ? 'ok' : 'no', `${to}: ${g ? 'right' : 'wrong'}. `), why); ol.append(li); } const p = el('p', '', r.note); p.style.marginBottom = '16px'; const b = el('button', 'main', r.good ? 'Great' : 'Fix the instructions'); b.onclick = () => { show($('panel'), false); S.click(); canvas.focus(); done(); }; panel(el('h2', '', `${ok} of ${r.out.length} letters sorted well`), ol, p, b); }); }
let todRun = null; function fade(a, b, dur) { todRun = { a, b, t: 0, dur }; } const sunset = () => fade('day', 'sunset', 14);
async function idris() {
  if (st.step !== 'balcony') return chat('idris'); face(V(49.6, 0, -10.4)); await lines(TALK.balcony); st.step = 'free'; goal(); S.grand(); fade('sunset', 'night', 16); await nap(1.2); st.busy = true;
  const ul = el('ul'); for (const t of ['Do the job by hand once, so you know what good work looks like.', 'Say what the job is, and give a rule for each kind of case.', 'Say what to do when it is not sure: ask a person.', 'Test it, read the mistakes, and fix your words.', 'Check the facts before you send what an AI wrote.']) ul.append(el('li', '', t)); const p = el('p', 'lab', 'New AI skill: clear instructions'), s = el('p', '', `You sorted ${st.first} of ${LETTERS.length} letters right on the first try, and your instructions worked after ${st.tests || 1} ${st.tests > 1 ? 'tests' : 'test'}.`); s.style.marginBottom = '16px'; const row = el('div', 'row'), a = el('button', 'main', 'Walk around at night'), b = el('button', '', 'Play again'); a.onclick = () => { show($('panel'), false); st.busy = false; canvas.focus(); }; b.onclick = () => { again(); }; row.append(a, b); panel(el('h2', '', 'Chapter 1 complete'), p, ul, s, row);
}
function again() { show($('panel'), false); todRun = null; st.tod = ['day', 'day', 0]; setTime('day'); Object.assign(st, { step: 'walk', letter: 0, first: 0, tries: 0, busy: false, taught: false, got: {}, tests: 0 }); Object.assign(plan, { job: null, rules: new Set(), unsure: null }); pl.p.set(1.5, ground(1.5, 84), 84); pl.yaw = eye.yaw = Math.PI; eye.first = true; kan.root.position.copy(pl.p).add(V(1, 1, -1)); show($('strip'), false); heldLetter.visible = false; goal(); canvas.focus(); }
const said = {}; async function chat(k) { const [n, t] = PEOPLE[k]; const i = said[k] = (said[k] ?? -1) + 1; st.busy = true; await talk.say(n, t[i % t.length]); st.busy = false; }
function face(p) { pl.turnTo = Math.atan2(p.x - pl.p.x, p.z - pl.p.z); }

function menu() {
  if (!$('panel').hidden) { if ($('panel').dataset.menu) { show($('panel'), false); delete $('panel').dataset.menu; st.pause = false; canvas.focus(); } return; } st.pause = true; const row = (label, items, cur, f) => { const d = el('div', 'row'), bs = items.map((t, i) => { const b = el('button', '', t); b.setAttribute('aria-pressed', i === cur); b.onclick = () => { f(i); bs.forEach((x, k) => x.setAttribute('aria-pressed', k === i)); S.click(); }; return b; }); d.append(...bs); const g = el('div', 'set'); g.append(el('div', 'lab', label), d); return [g]; };
  const back = el('button', 'main', 'Back to the game'); back.onclick = () => menu(); const re = el('button', '', 'Start again'); re.onclick = () => { delete $('panel').dataset.menu; st.pause = false; show($('mail'), false); talk.close(); again(); }; const last = el('div', 'row'); last.append(back, re); const pt = ['day', 'sunset', 'night'];
  panel(el('h2', '', 'Paused'), ...row('Graphics', ['Auto', ...LEVELS.map(l => l.name)], auto.pin + 1, i => { auto.pin = i - 1; pic.dyn = 1; Object.assign(auto, { n: 0, sum: 0, wait: 0, was: null, miss: 0 }); try { i ? localStorage.setItem('kd-quality', i - 1) : localStorage.removeItem('kd-quality'); } catch { } if (i) pic.setLevel(i - 1); }), ...row('Time of day', ['Day', 'Sunset', 'Night'], pt.indexOf(st.tod[2] > .5 ? st.tod[1] : st.tod[0]), i => { todRun = null; st.tod = [pt[i], pt[i], 0]; setTime(...st.tod); }), ...row('Sound', ['On', 'Off'], S.on ? 0 : 1, i => { S.setSound(!i); try { localStorage.setItem('kd-sound', i ? '0' : '1'); } catch { } }), last); $('panel').dataset.menu = 1;
} $('menuBtn').onclick = () => { if ($('panel').hidden) menu(); };

// ---- what is close enough to use ----
let near = null; function find() {
  near = null; if (st.busy || st.pause || talk.open) return; const at = (x, z, r) => Math.hypot(pl.p.x - x, pl.p.z - z) < r, C = [];
  if (st.step === 'sort') for (const b of world.bins) if (at(b.pos.x, b.pos.z + .9, 1.45)) C.push([Math.hypot(pl.p.x - b.pos.x, pl.p.z - b.pos.z), { label: `Put it in ${b.name}`, go: () => drop(b) }]);
  if (st.step === 'sorter' && at(35.6, -7.2, 2.3)) C.push([0, { label: 'Give instructions', go: sorter }]);
  if (at(25.6, -16.2, 2.9)) C.push([1, { label: 'Talk to Mira', go: st.step === 'clerk' || st.step === 'town' ? clerk : () => chat(['balcony', 'free'].includes(st.step) ? 'clerkDone' : 'clerk') }]);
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
  if (params.cam) [P, L, f] = [V(...params.cam[0]), V(...params.cam[1]), params.cam[2] || 50]; cam.position.copy(P); cam.lookAt(L); if (cam.fov !== f || cam.aspect !== innerWidth / innerHeight) { cam.fov = f; cam.aspect = innerWidth / innerHeight; cam.updateProjectionMatrix(); } me.root.visible = eye.film || eye.dist > .75;
}
function friends(dt, t, speed) {
  // the mascot keeps to the front right, and drifts towards the goal when the player waits
  const f = V(Math.sin(pl.yaw), 0, Math.cos(pl.yaw)), s = V(-Math.cos(pl.yaw), 0, Math.sin(pl.yaw)), w = pl.p.clone().addScaledVector(s, .95).addScaledVector(f, .75), g = target(); if (g && pl.idle > 3 && !talk.open) { const d = g.clone().sub(pl.p).setY(0); if (d.length() > 3) w.copy(pl.p).addScaledVector(d.normalize(), 1.9); } const wp = w.clone(); push(wp, .3); wp.y = ground(wp.x, wp.z) + 1.02; if (Math.hypot(wp.x - pl.p.x, wp.z - pl.p.z) < .5) wp.y += .9; const k = kan.root.position, was = k.clone(); k.lerp(wp, 1 - Math.exp(-3.6 * dt)); const v = k.distanceTo(was) / Math.max(dt, .001); const look = talk.open || pl.idle > 1.2 ? Math.atan2(cam.position.x - k.x, cam.position.z - k.z) : Math.atan2(cam.position.x - k.x, cam.position.z - k.z) + Math.min(1, speed / 3) * .55; kan.root.rotation.y = turn(kan.root.rotation.y, look, 1 - Math.exp(-6 * dt)); kan.update(dt, v);
  for (const n in people) { const q = people[n], a = q.a; const far = Math.hypot(a.root.position.x - cam.position.x, a.root.position.z - cam.position.z) > 60; a.root.visible = !far; if (far) continue; let sp = 0;
    if (q.walk) { const p = a.root.position, stop = Math.hypot(p.x - pl.p.x, p.z - pl.p.z) < 1.7; q.dir ??= 1; if (!stop) { p.x += q.dir * 1.15 * dt; sp = 1.15; if (p.x > q.walk[1]) q.dir = -1; if (p.x < q.walk[0]) q.dir = 1; } a.root.rotation.y = turn(a.root.rotation.y, stop ? Math.atan2(pl.p.x - p.x, pl.p.z - p.z) : q.dir * Math.PI / 2, 1 - Math.exp(-5 * dt)); }
    else { const dx = pl.p.x - q.x, dz = pl.p.z - q.z, d = Math.hypot(dx, dz); let y = 0; if (d < 4.5) { y = Math.atan2(dx, dz) - q.ry; y = Math.max(-1, Math.min(1, Math.atan2(Math.sin(y), Math.cos(y)))); } a.lookY += (y - a.lookY) * (1 - Math.exp(-5 * dt)); if (n === 'clerk') a.pose = d < 4 ? 'talk' : 'write'; if (n === 'idris') a.pose = d < 3.5 ? 'talk' : 'idle'; } a.update(dt, sp); }
  const b = target(); beacon.visible = !!b && st.started && !eye.film; if (b) { const y = st.step === 'clerk' ? 2.5 : st.step === 'sort' ? 5.4 : st.step === 'sorter' ? 4.4 : st.step === 'town' ? 7.6 : st.step === 'walk' ? 5.2 : 2.4; beacon.position.set(st.step === 'sorter' ? 35.6 : b.x, y + Math.sin(t * 2.4) * .14, st.step === 'clerk' ? -18.2 : st.step === 'balcony' ? -10.4 : b.z); if (st.step === 'balcony') beacon.position.x = 49.6; const s = Math.max(1, Math.min(5, beacon.position.distanceTo(cam.position) * .045)); beacon.scale.set(s, s * 1.35, s); beacon.rotation.y = t * 1.8; }
  for (const p of papers) { if (p.t < 0) { p.m.visible = false; continue; } if (p.delay > 0) { p.delay -= dt; continue; } p.t += dt / p.dur; const u = Math.min(1, p.t), e = u * u * (3 - 2 * u); p.m.visible = true; p.m.scale.setScalar(film.on ? film.t < 6.6 ? 3.4 : 1.25 : 1); p.m.position.lerpVectors(p.from, p.to, e); p.m.position.y += Math.sin(u * Math.PI) * p.h; p.m.rotation.set(u * 5, u * 7, Math.sin(u * 9) * .6); if (u >= 1) p.t = -1; }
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
  if (pic.dyn > .8) pic.dyn = .78; else if (auto.pin < 0 && pic.level > 0) { pic.setLevel(pic.level - 1); pic.dyn = 1; } else if (pic.dyn > .6) pic.dyn = .6; else return; auto.was = now; auto.wait = 0;
} auto.miss = 0;

let last = 0, time = 0;
function tick(now) {
  const ms = last ? now - last : 16; last = now; const dt = Math.min(.05, ms / 1000) * (params.speed || 1); if (!params.manual) requestAnimationFrame(tick); sim(dt); draw(); tune(ms);
}
function sim(dt) {
  if (st.pause) dt = 0; time += dt; U.uTime.value = time; reel(dt); const sp = move(dt); gather(time); view(dt, time); friends(dt, time, sp); talk.tick(dt); if (st.started) { arrive(); find(); prompt(); } if (hintT > 0 && (hintT -= dt) <= 0) show($('hint'), false);
  if (todRun) { todRun.t += dt / todRun.dur; const k = Math.min(1, todRun.t); st.tod = k >= 1 ? [todRun.b, todRun.b, 0] : [todRun.a, todRun.b, smooth(0, 1, k)]; setTime(...st.tod); if (k >= 1) todRun = null; }
  const hall = cam.position.x > 19 && cam.position.x < 45.5 && cam.position.z < -4 && cam.position.z > -20; dust.update(dt, cam, { hall, dune: pl.p.z > 34, ground, spout: world.spout }); S.wind(hall ? .012 : pl.p.z > 34 ? .05 : .03); lampsNear(); pointer(); keep(dt);
}
// remembers where the player is, for the next visit
let keepT = 0; function keep(dt) { if (!st.started || st.pause || (keepT += dt) < 3) return; keepT = 0; try { st.step === 'start' ? 0 : localStorage.setItem('kd-save', JSON.stringify({ step: st.step, letter: st.letter, first: st.first, x: pl.p.x, z: pl.p.z, tod: todRun ? [todRun.b, todRun.b, 0] : st.tod })); } catch { } }
function draw() { pic.resize(innerWidth, innerHeight); const f = V(Math.sin(eye.yaw), 0, Math.cos(eye.yaw)); const c = eye.film ? cam.position.clone().addScaledVector(cam.getWorldDirection(V()), 36) : pl.p.clone().addScaledVector(f, 24); pic.render(scene, cam, c, dust.scene); }
const onStep = run => { if (!st.started) return; const sand = pl.p.z > 34.3; S.step(run, sand); if (sand) dust.puff(pl.p, run); };
canvas.addEventListener('webglcontextlost', e => { e.preventDefault(); $('loadText').textContent = 'The graphics stopped. Please reload the page.'; show($('load')); });
if (params.manual) window.game = { film, auto, plan, dress, st, pl, eye, talk, sim, draw, S, begin, act, world: () => world, near: () => near, pic: () => pic, setTime, cam, params, kan: () => kan };
const start = d => boot(d); if (window.claude?.hot?.ready) window.claude.hot.ready(start); else start(window.claude?.hot?.data);
