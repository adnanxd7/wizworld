"""The surf below the cliffs: three free wave recordings (CC0, jasinski, freesound pack 18363) laid over each other as one loop without a seam."""
import sys; sys.path.insert(0, 'pylib'); import av, numpy as np, wave
D = '../_downloads/sfx/wave_0%d_cc0-18363__jasinski__alkaibeach.flac'; HZ = 32000; L = 28 * HZ; out = np.zeros((L, 2)); rng = np.random.default_rng(5)
def load(f):
    c = av.open(f); r = av.AudioResampler(format='fltp', layout='stereo', rate=HZ); a = [x.to_ndarray() for fr in c.decode(audio=0) for x in r.resample(fr)]; return np.concatenate(a, 1).T
for k in range(3):
    a = load(D % (k + 1)); a = a / (np.sqrt((a ** 2).mean()) + 1e-6) * .1; n = len(a); f = min(n // 4, 2 * HZ); w = np.ones(n); w[:f] = np.sin(np.linspace(0, np.pi / 2, f)); w[-f:] = np.cos(np.linspace(0, np.pi / 2, f)); a = a * w[:, None]
    at = int(k * 3.1 * HZ)
    while at < L + k * 3.1 * HZ: i = (at + np.arange(n)) % L; np.add.at(out, i, a * rng.uniform(.6, 1)); at += int((n - f) * 1.0)
    print(k + 1, '%.1f s' % (n / HZ))
out *= .10 / np.sqrt((out ** 2).mean()); out = np.tanh(out * 1.1) / 1.1
with wave.open('../WizWorld/Assets/Academy/Art/Sound/loop_surf.wav', 'wb') as w: w.setnchannels(2); w.setsampwidth(2); w.setframerate(HZ); w.writeframes((np.clip(out, -1, 1) * 32767).astype('<i2').tobytes())
print('loop', L / HZ, 'peak %.2f' % np.abs(out).max(), 'jump %.4f' % np.abs(out[0] - out[-1]).max())
