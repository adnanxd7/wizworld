// All sound is made on the spot, no recordings: a composed theme that follows the place and the hour,
// the places themselves (wind, water, night, echo), and a voice for every person and machine.
let A, N = null, timer = 0; export let on = true, musicOn = true;
const { random: R, min, max, sin, cos, PI, hypot, exp } = Math, hz = m => 440 * 2 ** ((m - 69) / 12), pick = a => a[R() * a.length | 0];

// ---- the mixer ----
export function build(ctx) { // also used by the test tool, with an offline context
  A = ctx; const g = (v, to) => { const x = A.createGain(); x.gain.value = v; if (to) x.connect(to); return x; }; const rate = A.sampleRate;
  const lim = A.createDynamicsCompressor(); lim.threshold.value = -12; lim.knee.value = 8; lim.ratio.value = 8; lim.attack.value = .004; lim.release.value = .2; lim.connect(A.destination);
  N = { all: g(on ? .9 : 0, lim) }; N.music = g(musicOn ? 1 : 0, N.all); N.duck = g(1, N.music); N.fx = g(1, N.all); N.place = g(1, N.all);
  // two rooms to echo in: the wide canyon and the round hall
  const room = (sec, dark) => { const n = sec * rate | 0, b = A.createBuffer(2, n, rate); for (let c = 0; c < 2; c++) { const d = b.getChannelData(c); let lp = 0; for (let i = 0; i < n; i++) { const t = i / n, k = dark * (1 - t * .8); lp += (R() * 2 - 1 - lp) * k; d[i] = lp * (1 - t) ** 2.6 * min(1, i / (rate * .012)); } for (let e = 0; e < 7; e++) d[(.013 + R() * .07) * rate | 0] += (R() - .5) * .9; } return b; };
  for (const [k, s, d] of [['canyon', 3.4, .32], ['hall', 2.1, .5]]) { const c = A.createConvolver(); c.buffer = room(s, d); N[k] = g(k === 'canyon' ? .5 : 0, c); c.connect(g(.85, N.all)); }
  N.send = g(1, N.canyon); N.send.connect(N.hall); N.wet = g(.5, N.send); N.duck.connect(g(.42, N.send));
  const nb = A.createBuffer(1, rate * 4, rate), d = nb.getChannelData(0); for (let i = 0; i < d.length; i++) d[i] = R() * 2 - 1; N.noise = nb; N.strings = new Map();
  // ---- the place: wind in two layers, water, a deep hum from the Core, drone rotors ----
  const loop = (type, f, q, to, r = 1) => { const s = A.createBufferSource(), b = A.createBiquadFilter(), v = g(0, to); s.buffer = nb; s.loop = true; s.playbackRate.value = r; b.type = type; b.frequency.value = f; b.Q.value = q; s.connect(b); b.connect(v); s.start(0, R() * 3); return { v: v.gain, b }; };
  const sway = (param, f, depth) => { const o = A.createOscillator(), x = g(depth); o.frequency.value = f; o.connect(x); x.connect(param); o.start(); };
  N.low = loop('lowpass', 260, .4, N.place, .7); N.howl = loop('bandpass', 620, 5, N.place); N.air = loop('highpass', 3200, .3, N.place); sway(N.low.b.frequency, .09, 110); sway(N.howl.b.frequency, .061, 210); sway(N.howl.b.frequency, .17, 70);
  N.water = loop('bandpass', 950, .55, N.place); N.water2 = loop('highpass', 2600, .4, N.place, .8); sway(N.water.b.frequency, .7, 160);
  const hum = (f, type) => { const o = A.createOscillator(), b = A.createBiquadFilter(), v = g(0), p = A.createStereoPanner(); o.type = type; o.frequency.value = f; b.type = 'lowpass'; b.frequency.value = f * 4; o.connect(b); b.connect(v); v.connect(p); p.connect(N.place); o.start(); return { o: o.frequency, v: v.gain, p: p.pan, b }; };
  N.core = [hum(55, 'triangle'), hum(82.5, 'sine'), hum(110.4, 'triangle')]; N.rotors = [0, 1, 2].map(() => { const a = hum(168, 'triangle'), b = hum(253, 'sine'); return { a, b }; });
  bar = { i: 0, at: A.currentTime + .15, mood: 'dune', n: 0 }; return N;
}
export function startSound() {
  if (A) { if (A.state === 'suspended' && !document.hidden) A.resume?.(); return; } try { build(new (window.AudioContext || window.webkitAudioContext)()); } catch { A = null; return; } A.resume?.();
  timer = setInterval(() => { if (A.state === 'running') compose(A.currentTime + 1.6); }, 300); document.addEventListener('visibilitychange', () => document.hidden ? A.suspend() : A.resume());
}
const glide = (p, v, s = .25) => p.setTargetAtTime(v, A.currentTime, s);
export function setSound(v) { on = v; if (N) glide(N.all.gain, v ? .9 : 0, .08); } export function setMusic(v) { musicOn = v; if (N) glide(N.music.gain, v ? 1 : 0, .2); }

// ---- instruments ----
function note(type, f, t, len, v, { to = N.fx, at = .008, end = f, wet = .3, pan = 0, cut = 0, q = .7, fall = true } = {}) {
  const o = A.createOscillator(), g = A.createGain(); o.type = type; o.frequency.setValueAtTime(f, t); if (end !== f) o.frequency.exponentialRampToValueAtTime(end, t + len); g.gain.value = 0; g.gain.setValueAtTime(0, t); g.gain.linearRampToValueAtTime(v, t + at); fall ? g.gain.exponentialRampToValueAtTime(.0003, t + len) : (g.gain.setValueAtTime(v, t + max(at, len * .7)), g.gain.linearRampToValueAtTime(0, t + len));
  let x = o; if (cut) { const b = A.createBiquadFilter(); b.type = 'lowpass'; b.frequency.value = cut; b.Q.value = q; x.connect(b); x = b; } x.connect(g); place(g, to, pan, wet); o.start(t); o.stop(t + len + .05); return o;
}
function place(g, to, pan, wet) { let x = g; if (pan) { const p = A.createStereoPanner(); p.pan.value = max(-1, min(1, pan)); g.connect(p); x = p; } x.connect(to); if (wet && to !== N.duck) { const w = A.createGain(); w.gain.value = wet; x.connect(w); w.connect(N.send); } }
function hiss(t, len, v, type, f, end = f, q = .8, { to = N.fx, pan = 0, wet = .2, at = .005 } = {}) { const s = A.createBufferSource(), b = A.createBiquadFilter(), g = A.createGain(); s.buffer = N.noise; b.type = type; b.Q.value = q; b.frequency.setValueAtTime(f, t); if (end !== f) b.frequency.exponentialRampToValueAtTime(end, t + len); g.gain.value = 0; g.gain.setValueAtTime(0, t); g.gain.linearRampToValueAtTime(v, t + at); g.gain.exponentialRampToValueAtTime(.0003, t + len); s.connect(b); b.connect(g); place(g, to, pan, wet); s.start(t, R() * 3, len + .05); }
/** A plucked string, worked out like a real one: a short burst that runs round and round and loses its edge. */
export function string(m, t, v, { to = N.duck, pan = 0, wet = .3, soft = .5 } = {}) {
  let b = N.strings.get(m); if (!b) { const sr = A.sampleRate, f = hz(m), L = sr / f - .61, n = sr * 2.6 | 0, k = L | 0, fr = L - k; b = A.createBuffer(1, n, sr); const d = b.getChannelData(0); let lp = 0; for (let i = 0; i <= k + 1; i++) { lp += ((R() * 2 - 1) - lp) * .55; d[i] = lp - (i > k * .18 | 0 ? d[i - (k * .18 | 0)] * .45 : 0); } const loss = .9965 - max(0, m - 62) * .00022; let y = 0; for (let i = k + 2; i < n; i++) { const a = d[i - k] * (1 - fr) + d[i - k - 1] * fr; y = a * .62 + y * .38; d[i] = y * loss; } let p = 0; for (let i = 0; i < n; i++) p = max(p, Math.abs(d[i])); for (let i = 0; i < n; i++) d[i] *= min(1, (n - i) / (sr * .3)) * .9 / p; N.strings.set(m, b); }
  const s = A.createBufferSource(), c = A.createBiquadFilter(), g = A.createGain(); s.buffer = b; c.type = 'lowpass'; c.frequency.value = 900 + (1 - soft) * 4200; g.gain.value = v; s.connect(c); c.connect(g); place(g, to, pan, wet); s.start(t);
}
const glass = (m, t, v, o = {}) => { note('sine', hz(m), t, o.len || 1.8, v, { to: N.duck, ...o }); note('sine', hz(m) * 2.756, t, .5, v * .22, { to: N.duck, ...o, len: 0 }); note('sine', hz(m + 12), t, .9, v * .25, { to: N.duck, ...o, len: 0 }); };
function flute(m, t, len, v) { const o = note('triangle', hz(m), t, len + .25, v, { to: N.duck, at: .09, cut: 1900, fall: false, pan: .12 }), l = A.createOscillator(), d = A.createGain(); l.frequency.value = 5.1; d.gain.value = 0; d.gain.setValueAtTime(0, t); d.gain.linearRampToValueAtTime(hz(m) * .007, t + min(.6, len)); l.connect(d); d.connect(o.frequency); l.start(t); l.stop(t + len + .3); note('sine', hz(m + 12), t, len + .2, v * .12, { to: N.duck, at: .1, fall: false }); hiss(t, min(.5, len), v * .16, 'bandpass', hz(m) * 2, hz(m) * 2, 3, { to: N.duck, at: .05 }); }
function pad(ms, t, len, v, cut) { ms.forEach((m, i) => { for (const d of [-.06, .07]) { const o = A.createOscillator(), b = A.createBiquadFilter(), g = A.createGain(); o.type = 'sawtooth'; o.frequency.value = hz(m + d); b.type = 'lowpass'; b.Q.value = .4; b.frequency.setValueAtTime(cut * .6, t); b.frequency.linearRampToValueAtTime(cut, t + len * .5); b.frequency.linearRampToValueAtTime(cut * .55, t + len * 1.25); g.gain.value = 0; g.gain.setValueAtTime(0, t); g.gain.linearRampToValueAtTime(v, t + len * .35); g.gain.setValueAtTime(v, t + len * .8); g.gain.linearRampToValueAtTime(0, t + len * 1.3); o.connect(b); b.connect(g); place(g, N.duck, (i % 2 ? .5 : -.5) * (d > 0 ? 1 : .6), 0); o.start(t); o.stop(t + len * 1.35); } }); }
const bass = (m, t, len, v) => { note('sine', hz(m), t, len, v, { to: N.duck, at: .015 }); note('triangle', hz(m), t, len * .7, v * .35, { to: N.duck, at: .01, cut: 420 }); };
const drum = (t, v, f = 92) => { note('sine', f * 1.7, t, .34, v, { to: N.duck, end: f * .62, at: .003 }); hiss(t, .03, v * .4, 'lowpass', 1400, 1400, .5, { to: N.duck }); }, tap = (t, v, pan = .3) => { note('sine', 330, t, .09, v, { to: N.duck, end: 210, at: .002, pan }); hiss(t, .045, v * .6, 'bandpass', 1900, 1900, 1.2, { to: N.duck, pan }); }, shake = (t, v) => hiss(t, .07, v, 'highpass', 6200, 6200, .6, { to: N.duck, pan: -.35, at: .018 });

// ---- the music: one theme of eight bars in D, played differently in every place ----
const CHORDS = [[50, 57, 60, 64, 65], [53, 57, 60, 64, 67], [48, 55, 60, 62, 64], [55, 59, 62, 64, 67], [46, 53, 58, 60, 65], [48, 55, 60, 64, 67], [45, 52, 57, 60, 67], [50, 57, 62, 64, 69]];
const THEME = [[[0, 69, 1.5], [1.5, 74, .5], [2, 76, 2]], [[0, 77, 1], [1, 76, .5], [1.5, 72, .5], [2, 69, 2]], [[0, 67, 1.5], [1.5, 72, .5], [2, 74, 1], [3, 76, 1]], [[0, 74, 3]], [[0, 77, 1.5], [1.5, 76, .5], [2, 74, 2]], [[0, 76, 1], [1, 74, .5], [1.5, 72, .5], [2, 67, 2]], [[0, 69, 1.5], [1.5, 72, .5], [2, 76, 1], [3, 72, 1]], [[0, 74, 4]]];
const MOODS = { dune: { bpm: 70, lead: 'flute' }, town: { bpm: 88, lead: 'string' }, sleep: { bpm: 58 }, awake: { bpm: 92, lead: 'glass' }, sunset: { bpm: 66, lead: 'flute' }, night: { bpm: 60, lead: 'glass' } };
let bar = null, want = 'dune'; export const mood = m => { want = m; };
export function compose(until) {
  if (bar.at < A.currentTime) bar.at = A.currentTime + .05; // after a pause, pick the tune up again
  while (bar.at < until) {
    if (bar.mood !== want && bar.i % 2 === 0) { bar.mood = want; bar.i = 0; bar.n = 0; } const k = bar.mood, M = MOODS[k], b = 60 / M.bpm, t = bar.at, i = bar.i % 8, c = CHORDS[i], round = bar.n, h = () => (R() - .5) * .014, q = () => .85 + R() * .3;
    const sing = M.lead && (round % 3 !== 2), rest = round % 3 === 2; // two rounds with the melody, one without, so that it never tires
    if (sing) for (const [at, m, len] of THEME[i]) { const T = t + at * b + h(); if (M.lead === 'flute') flute(m, T, len * b * .94, .055 * q()); else if (M.lead === 'string') string(m, T, .2 * q(), { pan: .18, soft: .3 }); else glass(m + (k === 'night' ? 0 : 12), T, (k === 'night' ? .05 : .036) * q(), { pan: .2 }); }
    if (k === 'dune' || k === 'sunset') { pad(c.slice(0, 4), t, 4 * b, .011, k === 'sunset' ? 1100 : 800); bass(c[0] - 12, t, 3.6 * b, .085); [0, 1, 1.5, 2.5, 3, 3.5].forEach((x, j) => { if (R() < (rest ? .85 : .62)) string(c[[0, 2, 3, 4, 2, 3][j]], t + x * b + h(), .13 * q(), { pan: -.28, soft: .65 }); }); if (k === 'dune' && round > 0) { drum(t, .07, 74); if (R() < .5) tap(t + 2.5 * b, .03); } }
    if (k === 'town') { pad(c.slice(1, 4), t, 4 * b, .013, 900); bass(c[0] - 12, t, 1.4 * b, .085); bass(c[0] - 12, t + 1.5 * b, .5 * b, .08); bass(c[1] - 12, t + 2.5 * b, 1.2 * b, .08); for (let j = 0; j < 8; j++) { string(c[[0, 2, 4, 2, 3, 2, 4, 3][j]], t + j * .5 * b + h(), (j % 4 ? .085 : .12) * q(), { pan: -.3, soft: .6 }); shake(t + j * .5 * b + h(), (j % 2 ? .016 : .009) * q()); } drum(t, .1); drum(t + 1.5 * b, .06); drum(t + 2.5 * b, .08); tap(t + b, .05); tap(t + 3 * b, .055); if (i % 4 === 3) { tap(t + 3.5 * b, .035, .1); tap(t + 3.75 * b, .04, .4); } }
    if (k === 'sleep') { pad([c[0] - 12, c[1], c[2]], t, 4 * b, .034, 520); if (R() < .6) glass(pick(c) + 24, t + pick([1, 2, 2.5]) * b, .036, { pan: R() - .5, len: 2.6 }); if (i % 4 === 0) string(c[0], t, .09, { soft: .9 }); }
    if (k === 'awake') { pad(c.slice(1, 5), t, 4 * b, .013, 1500); bass(c[0] - 12, t, 1.8 * b, .08); bass(c[0] - 12, t + 2 * b, 1.6 * b, .08); for (let j = 0; j < 16; j++) if (j % 4 === 0 || R() < .72) note('triangle', hz(c[[1, 2, 3, 4, 3, 2, 4, 3][j % 8]] + 12), t + j * .25 * b, .26, (j % 4 ? .013 : .02) * q(), { to: N.duck, pan: sin(j * .8) * .45, cut: 2600 }); drum(t, .09, 66); drum(t + 2 * b, .075, 66); for (const x of [.5, 1.5, 2.5, 3.5]) shake(t + x * b, .012); tap(t + 3 * b, .03); }
    if (k === 'night') { pad(c.slice(0, 3), t, 4 * b, .008, 600); bass(c[0] - 12, t, 3.8 * b, .06); [0, 1, 2, 3].forEach((x, j) => R() < .75 && string(c[[0, 2, 4, 3][j]], t + x * b + h(), .085 * q(), { pan: -.2, soft: .85 })); }
    bar.at += 4 * b; if (++bar.i % 8 === 0) bar.n++;
  }
}

// ---- where the ear is, and everything that sounds from a place ----
const ear = { x: 0, z: 0, y: 0, yaw: 0 }; const hear = p => { if (!p) return { pan: 0, g: 1 }; const dx = p.x - ear.x, dz = p.z - ear.z, d = hypot(dx, dz, (p.y || 0) - ear.y); return { pan: d < .5 ? 0 : -sin(Math.atan2(dx, dz) - ear.yaw) * min(.85, d * .2), g: 1 / (1 + (d / 7) ** 2), d }; };
let nextLife = 0, steps = 0;
/** Called on every frame with what is around: { cam, yaw, hall, dune, night, sunset, awake, spout, drones, talking, paused } */
export function world(w) {
  if (!N || (A.state !== 'running' && !A.startRendering)) return; const T = A.currentTime; ear.x = w.cam.x; ear.y = w.cam.y; ear.z = w.cam.z; ear.yaw = w.yaw; if (++steps % 5) return; // twelve times a second is enough
  mood(w.night ? 'night' : w.sunset ? 'sunset' : w.hall ? w.awake > .6 ? 'awake' : 'sleep' : w.dune ? 'dune' : 'town');
  glide(N.duck.gain, w.paused ? .35 : w.talking ? .62 : 1, .35); glide(N.canyon.gain, w.hall ? .1 : .5, .5); glide(N.hall.gain, w.hall ? .75 : .05, .5);
  const gust = .75 + .25 * sin(T * .23) + .2 * sin(T * .57 + 1); glide(N.low.v, (w.hall ? .08 : w.dune ? .25 : .13) * gust, .5); glide(N.howl.v, (w.hall ? .015 : w.dune ? .11 : .05) * gust * gust, .5); glide(N.air.v, (w.hall ? .002 : w.dune ? .012 : .005) * gust, .5);
  const sp = hear(w.spout); glide(N.water.v, sp.d < 30 && !w.hall ? .12 * sp.g : 0); glide(N.water2.v, sp.d < 30 && !w.hall ? .026 * sp.g : 0);
  const ch = hear(w.core); N.core.forEach((h, i) => { glide(h.v, w.awake * [.05, .03, .016][i] * ch.g * (1 + .2 * sin(T * .8 + i)), .4); glide(h.p, ch.pan * .6); });
  const near = w.drones.map(d => ({ d, h: hear(d.p) })).filter(q => q.d.mood !== 'off' && q.d.root.visible && q.h.d < 26).sort((a, b) => a.h.d - b.h.d); N.rotors.forEach(({ a, b }, i) => { const q = near[i], v = q ? .034 * (1 / (1 + (q.h.d / 4) ** 2)) : 0, s = q ? q.d.v.length() : 0, f = q ? 150 + (q.d.tone || 0) * 14 + s * 11 + (q.d.spin ? 14 * sin(T * 5) : 0) : 150; glide(a.v, v * (1 + s * .12), .12); glide(b.v, v * .5, .12); glide(a.o, f, .12); glide(b.o, f * 1.502, .12); if (q) { glide(a.p, q.h.pan, .1); glide(b.p, q.h.pan, .1); } });
  if (T > nextLife && !w.paused) { // small signs of life, now and then
    nextLife = T + .8 + R() * (w.night ? 1.6 : 4.5); const pan = R() * 1.6 - .8, o = { to: N.place, pan, wet: .5 };
    if (w.hall) { if (w.awake > .6) { const f = 1100 + R() * 900; note('sine', f, T, .07, .009, o); note('sine', f * 1.34, T + .09, .07, .007, o); } else if (R() < .35) note('sine', 1900 + R() * 300, T, .05, .008, { ...o, end: 900 }); } // a drip, or quiet machine talk
    else if (w.night) { const f = 3900 + R() * 500; for (let i = 0; i < 3 + R() * 3; i++) for (let j = 0; j < 3; j++) note('sine', f, T + i * .19 + j * .028, .024, .0065, { to: N.place, pan, wet: .15 }); } // crickets
    else if (R() < .5) { const f = 1900 + R() * 900, n = 2 + R() * 3 | 0; for (let i = 0; i < n; i++) note('sine', f * (1 + .12 * (i % 2)), T + i * .13, .09, .010, { ...o, wet: .9, end: f * (i % 2 ? .86 : 1.22), at: .015 }); } // a small desert bird
    if (sp.d < 14 && !w.hall) for (let i = 0; i < 4; i++) { const f = 500 + R() * 900; note('sine', f, T + R() * .7, .05, .018 * sp.g, { to: N.place, pan: sp.pan, end: f * 1.7, wet: .1 }); }
  }
}

// ---- voices: every letter that appears may make a small sound, in the speaker's own way ----
const VOICE = { 'AI Skill Academy': { f: 880, k: 'bird' }, Dot: { f: 520, k: 'chip' }, 'The Core': { f: 147, k: 'deep' }, Mira: { f: 245 }, Idris: { f: 132 }, Noor: { f: 262 }, Dev: { f: 165 }, Sami: { f: 196 }, You: { f: 0 } }; let said = 0;
export function voice(who, ch, end) {
  if (!A || !N || !/[a-z0-9]/i.test(ch) || A.currentTime - said < .075) return; said = A.currentTime; const V = VOICE[who] || { f: 200 }, t = said; if (!V.f) return; const up = end === '?' ? 1.18 : 1, c = ch.toLowerCase().charCodeAt(0), f = V.f * 2 ** ([0, 2, -2, 3, 5, -3][c % 6] / 12) * up;
  if (V.k === 'bird') note('sine', f, t, .085, .06, { end: f * (c % 2 ? 1.28 : .84), at: .012, wet: .25 }); else if (V.k === 'chip') note('square', f * (c % 3 ? 1 : 1.5), t, .05, .034, { cut: 2100, wet: .15 }); else if (V.k === 'deep') { note('triangle', f, t, .24, .06, { at: .03, wet: .6 }); note('sine', f * 3.01, t, .2, .014, { at: .03, wet: .6 }); }
  else for (const [F, v, q] of [['aeiou'.includes(ch.toLowerCase()) ? 720 : 480, .2, 5], [1250 + (c % 5) * 190, .08, 7]]) { const o = A.createOscillator(), b = A.createBiquadFilter(), g = A.createGain(); o.type = 'sawtooth'; o.frequency.setValueAtTime(f * 1.03, t); o.frequency.linearRampToValueAtTime(f * .95, t + .08); b.type = 'bandpass'; b.frequency.value = F; b.Q.value = q; g.gain.value = 0; g.gain.setValueAtTime(0, t); g.gain.linearRampToValueAtTime(v, t + .014); g.gain.exponentialRampToValueAtTime(.0005, t + .1); o.connect(b); b.connect(g); place(g, N.fx, 0, .18); o.start(t); o.stop(t + .12); }
}

// ---- single sounds ----
const fx = f => (...a) => { if (A && N && on && (A.state !== 'suspended' || A.startRendering)) f(A.currentTime + .005, ...a); };
export const step = fx((t, run, sand, hall) => { const v = (run ? 2.6 : 2.1) * (.85 + R() * .3), pan = (steps2 = -steps2) * .08; if (sand) { hiss(t, .17, .085 * v, 'lowpass', 1150, 420, .5, { pan, at: .02, wet: .05 }); hiss(t + .03, .1, .022 * v, 'highpass', 3600, 3600, .5, { pan, at: .02, wet: 0 }); } else { note('sine', 130, t, .06, .07 * v, { end: 70, pan, wet: hall ? .5 : .15 }); hiss(t, .045, .05 * v, 'bandpass', 1500 + R() * 500, 900, 1.1, { pan, wet: hall ? .6 : .2 }); hiss(t + .05, .035, .02 * v, 'bandpass', 2300, 1900, 1, { pan, wet: .2 }); } }); let steps2 = 1;
export const click = fx(t => { note('triangle', 620, t, .05, .05, { end: 480, wet: .08 }); hiss(t, .014, .03, 'bandpass', 2800, 2800, 1, { wet: .05 }); });
export const card = fx((t, set) => { string(set ? 74 : 69, t, .22, { to: N.fx, soft: .4, wet: .15 }); });
export const open = fx(t => { hiss(t, .2, .022, 'bandpass', 700, 2100, 1, { at: .08 }); glass(74, t + .04, .03, { to: N.fx, len: .8 }); glass(81, t + .11, .024, { to: N.fx, len: .9 }); });
export const send = fx(t => { for (let i = 0; i < 9; i++) note('square', hz([74, 81, 77, 86, 79, 84, 89, 86, 93][i]), t + i * .042, .05, .03, { cut: 3200, pan: -.5 + i * .12 }); hiss(t + .1, .45, .03, 'bandpass', 800, 4200, 1.4, { at: .2, wet: .4 }); });
export const chirp = fx((t, n = 2, p, lost) => { const h = hear(p); for (let i = 0; i < n; i++) { const f = 700 + R() * 500; note('triangle', f, t + i * .085, .07, .045 * h.g, { end: f * (lost ? .7 : 1.35), pan: h.pan, wet: .3 }); } });
export const good = fx(t => [74, 78, 81, 86].forEach((m, i) => { string(m, t + i * .075, .2, { to: N.fx, soft: .25, wet: .35 }); glass(m + 12, t + i * .075, .016, { to: N.fx }); }));
export const bad = fx(t => { string(57, t, .26, { to: N.fx, soft: .8 }); string(56, t + .17, .26, { to: N.fx, soft: .85 }); });
export const shard = fx((t, i = 0) => { [[74, 81], [77, 84], [79, 86], [81, 89]][i % 4].forEach((m, j) => { glass(m + 12, t + j * .11, .05, { to: N.fx, len: 2.6, wet: .7 }); string(m, t + j * .11, .16, { to: N.fx, soft: .3 }); }); hiss(t, .5, .014, 'highpass', 5000, 9000, .7, { at: .2, wet: .6 }); });
export const grand = fx(t => { pad([50, 57, 62, 66, 69], t, 2.2, .016, 2000); bass(38, t, 3, .15); [62, 66, 69, 74, 78, 81, 86].forEach((m, i) => { string(m, t + i * .1, .22, { to: N.fx, pan: -.4 + i * .13, soft: .2, wet: .5 }); }); glass(93, t + .75, .035, { to: N.fx, len: 3, wet: .7 }); drum(t, .2, 70); });
export const wake = fx((t, full) => { const L = full ? 2.4 : 1.5; for (const [m, v] of [[38, .11], [45, .07], [50, .05]]) note('sawtooth', hz(m) * .5, t, L + .8, v, { end: hz(m), at: L * .7, cut: full ? 1100 : 600, wet: .5 }); hiss(t, L, .05, 'bandpass', 220, full ? 3200 : 1300, 1.2, { at: L * .85, wet: .5 }); [62, 69, 74, 78, 81].forEach((m, i) => glass(m + (full ? 12 : 0), t + L * .8 + i * .09, .045, { to: N.fx, len: 2.8, wet: .8, pan: -.4 + i * .2 })); note('sine', 60, t + L * .8, .9, .3, { end: 38, wet: .4 }); });
export const whoosh = fx((t, p) => { const h = hear(p); hiss(t, .5, .11 * h.g, 'bandpass', 420, 2300, 1.3, { at: .2, pan: h.pan, wet: .3 }); });
export const grab = fx((t, p) => { const h = hear(p); note('square', 190, t, .06, .05 * h.g, { end: 120, cut: 900, pan: h.pan }); note('triangle', 1250, t + .05, .08, .04 * h.g, { pan: h.pan }); });
export const plug = fx((t, p) => { const h = hear(p); note('sine', 120, t, .18, .25 * h.g, { end: 55, pan: h.pan, wet: .4 }); hiss(t, .06, .11 * h.g, 'bandpass', 1300, 700, 1, { pan: h.pan, wet: .4 }); note('triangle', 880, t + .1, .2, .03 * h.g, { pan: h.pan }); });
export const crash = fx((t, p) => { const h = hear(p); note('sine', 170, t, .25, .3 * h.g, { end: 48, pan: h.pan, wet: .4 }); hiss(t, .22, .18 * h.g, 'lowpass', 3400, 500, .6, { pan: h.pan, wet: .4 }); for (const [d, f] of [[.0, 1480], [.33, 1130], [.56, 1320], [.7, 1210]]) { note('triangle', f, t + d, .16, .055 * h.g * (1 - d * .7), { pan: h.pan, wet: .5 }); note('sine', f * 2.43, t + d, .1, .025 * h.g * (1 - d * .7), { pan: h.pan, wet: .5 }); } });
export const fizz = fx((t, p) => { const h = hear(p); for (let i = 0; i < 9; i++) hiss(t + i * .11 + R() * .07, .05, .10 * h.g, 'highpass', 2600 + R() * 2400, 2600, .8, { pan: h.pan, wet: .3 }); note('sawtooth', 210, t, 1.1, .05 * h.g, { end: 44, cut: 700, pan: h.pan, wet: .4 }); });
export const empty = fx((t, p) => { const h = hear(p); note('triangle', 330, t, .7, .09 * h.g, { end: 110, cut: 900, pan: h.pan, wet: .5 }); });
export const splash = fx((t, p) => { const h = hear(p); hiss(t, .38, .17 * h.g, 'bandpass', 1500, 520, .6, { pan: h.pan, wet: .3 }); for (let i = 0; i < 6; i++) { const f = 420 + R() * 700; note('sine', f, t + .04 + R() * .3, .06, .05 * h.g, { end: f * 1.8, pan: h.pan }); } });
export const pour = fx((t, p) => { const h = hear(p), f = 600 + R() * 900; hiss(t, .16, .05 * h.g, 'bandpass', 2100, 1500, .7, { pan: h.pan, at: .04, wet: .15 }); note('sine', f, t, .05, .032 * h.g, { end: f * 1.6, pan: h.pan, wet: .15 }); });
/** Each lantern rings its own note, so a finished row plays a scale. */
export const lamp = fx((t, i, p) => { const h = hear(p), m = [62, 64, 66, 69, 71, 74, 76, 78][i % 8]; glass(m + 12, t, .075 * max(.45, h.g), { to: N.fx, len: 2.4, pan: h.pan, wet: .6 }); string(m, t, .15 * max(.45, h.g), { to: N.fx, pan: h.pan, soft: .4 }); });
