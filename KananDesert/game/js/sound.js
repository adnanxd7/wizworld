// All sound is made on the spot: wind, steps, small chimes and a slow plucked tune.
let A, out, noiseBuf, windGain, musicOn = false; export let on = true;
export function startSound() {
  if (A) { A.resume?.(); return; } try { A = new (window.AudioContext || window.webkitAudioContext)(); } catch { return; }
  out = A.createGain(); out.gain.value = on ? .8 : 0; const rev = A.createDelay(1), fb = A.createGain(), lp = A.createBiquadFilter(); rev.delayTime.value = .31; fb.gain.value = .34; lp.frequency.value = 1800; out.connect(A.destination); const send = A.createGain(); send.gain.value = .3; out.send = send; send.connect(rev); rev.connect(lp); lp.connect(fb); fb.connect(rev); lp.connect(out);
  noiseBuf = A.createBuffer(1, A.sampleRate * 3, A.sampleRate); const d = noiseBuf.getChannelData(0); for (let i = 0; i < d.length; i++) d[i] = Math.random() * 2 - 1;
  const w = A.createBufferSource(); w.buffer = noiseBuf; w.loop = true; const f = A.createBiquadFilter(); f.type = 'bandpass'; f.frequency.value = 420; f.Q.value = .6; windGain = A.createGain(); windGain.gain.value = .03; w.connect(f); f.connect(windGain); windGain.connect(out); w.start(); const l = A.createOscillator(), lg = A.createGain(); l.frequency.value = .07; lg.gain.value = 190; l.connect(lg); lg.connect(f.frequency); l.start();
  musicOn = true; tune();
}
export function setSound(v) { on = v; if (out) out.gain.setTargetAtTime(v ? .8 : 0, A.currentTime, .1); }
export function wind(v) { if (windGain) windGain.gain.setTargetAtTime(v, A.currentTime, .8); }
function pluck(f, t, v = .12, len = 1.6, type = 'triangle') { if (!A) return; const o = A.createOscillator(), g = A.createGain(); o.type = type; o.frequency.value = f; g.gain.setValueAtTime(0, t); g.gain.linearRampToValueAtTime(v, t + .012); g.gain.exponentialRampToValueAtTime(.0004, t + len); o.connect(g); g.connect(out); g.connect(out.send); o.start(t); o.stop(t + len + .05); }
const S = [0, 2, 4, 7, 9], hz = n => 196 * 2 ** ((Math.floor(n / 5) * 12 + S[((n % 5) + 5) % 5]) / 12); let at = 4;
function tune() { if (!musicOn) return; const t = A.currentTime + .1; if (!document.hidden && on) { const b = [0, -3, -2, 1][Math.floor(Math.random() * 4)]; pluck(hz(b - 5), t, .07, 5, 'sine'); pluck(hz(b - 2), t + .05, .035, 5, 'sine'); for (let i = 0; i < 8; i++) if (Math.random() < .5) { at = Math.max(0, Math.min(11, at + Math.round((Math.random() - .5) * 4))); pluck(hz(at), t + i * .46, .04 + Math.random() * .025, 2.2); } } setTimeout(tune, 5200); }
export function step(run, sand) { if (!A || !on) return; const s = A.createBufferSource(), f = A.createBiquadFilter(), g = A.createGain(), t = A.currentTime; s.buffer = noiseBuf; f.type = sand ? 'lowpass' : 'bandpass'; f.frequency.value = (sand ? 900 : 1500) * (.85 + Math.random() * .3); g.gain.setValueAtTime(sand ? .10 : .075, t); g.gain.exponentialRampToValueAtTime(.0005, t + (sand ? .16 : .07)); s.connect(f); f.connect(g); g.connect(out); s.start(t, Math.random() * 2, .2); }
export function chirp(n = 3) { if (!A) return; for (let i = 0; i < n; i++) pluck(hz(9 + Math.floor(Math.random() * 6)), A.currentTime + i * .075, .035, .14, 'sine'); }
export const good = () => A && [7, 9, 12].forEach((n, i) => pluck(hz(n), A.currentTime + i * .09, .1, 1.1));
export const bad = () => A && [4, 2].forEach((n, i) => pluck(hz(n) * .97, A.currentTime + i * .14, .08, .5));
export const click = () => A && pluck(hz(8), A.currentTime, .04, .15, 'sine');
export const grand = () => A && [0, 4, 5, 7, 9, 12, 14].forEach((n, i) => pluck(hz(n), A.currentTime + i * .13, .1, 2.6));
export function whoosh() { if (!A || !on) return; const s = A.createBufferSource(), f = A.createBiquadFilter(), g = A.createGain(), t = A.currentTime; s.buffer = noiseBuf; f.type = 'bandpass'; f.Q.value = 1.4; f.frequency.setValueAtTime(500, t); f.frequency.exponentialRampToValueAtTime(2400, t + .35); g.gain.setValueAtTime(.001, t); g.gain.linearRampToValueAtTime(.09, t + .15); g.gain.exponentialRampToValueAtTime(.0005, t + .42); s.connect(f); f.connect(g); g.connect(out); s.start(t, 0, .5); }
