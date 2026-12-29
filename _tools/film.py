# film.py FOLDER OUT.mp4 [crf 20] [sheet.jpg every_seconds columns width]: turns the pictures of FilmMaker.cs into a film while they are made, adds the words, then the sound
import sys, os, re, time, glob; sys.path.insert(0, r'C:\Users\addu3\Desktop\wizworld\_tools\pylib'); import av, numpy as np; from fractions import Fraction; from PIL import Image, ImageDraw, ImageFont, ImageFilter
D, OUT = sys.argv[1:3]; CRF = sys.argv[3] if len(sys.argv) > 3 else '20'; SHEET = sys.argv[4] if len(sys.argv) > 4 else ''; EV, COL, WD = (float(sys.argv[5]), int(sys.argv[6]), int(sys.argv[7])) if len(sys.argv) > 7 else (2, 5, 480)
R = 'C:/Users/addu3/Desktop/wizworld/_downloads/fonts/'
t0 = time.time()
while not os.path.exists(D + '/meta.txt') or not os.path.exists(D + '/f00000.raw'):
    time.sleep(.2)
    if time.time() - t0 > 300: sys.exit('no pictures came')
W, H, FPS, HZ, CH = map(int, open(D + '/meta.txt').read().split()); S = H / 1080
def font(n, px, w=None):
    f = ImageFont.truetype(R + n + '.ttf', max(8, round(px * S)))
    if w: f.set_variation_by_axes([w])
    return f
TALK, TITLE, UNDER = font('AlegreyaSans-Medium', 37), font('Cinzel', 68, 400), font('Cinzel', 38, 400)
def layer(draw):          # letters with a soft shadow, as colour and cover
    a = Image.new('L', (W, H), 0); c = Image.new('RGB', (W, H), (0, 0, 0)); draw(ImageDraw.Draw(a), ImageDraw.Draw(c)); m = np.asarray(a).astype(np.float32) / 255; sh = np.asarray(a.filter(ImageFilter.GaussianBlur(3.2 * S))).astype(np.float32) / 255; sh = np.clip(np.roll(sh, (int(2 * S) + 1, int(1 * S)), (0, 1)) * 1.5, 0, .85); k = np.maximum(m, sh * (1 - m)); ys = np.where(k.max(1) > .003)[0]
    if len(ys) == 0: return None
    y0, y1 = ys[0], ys[-1] + 1; return y0, y1, m[y0:y1, :, None], sh[y0:y1, :, None], np.asarray(c)[y0:y1].astype(np.float32)
def talk(s):
    parts = [(p[1] or '#FAF7F0', p[2] or p[3]) for p in re.finditer(r'<color=(#\w+)>(.*?)</color>|([^<]+)', s)]; full = ''.join(t for _, t in parts); words, lines, cur = [], [[]], 0
    for c, t in parts:
        for w in re.findall(r'\s*\S+|\s+$', t): words.append((c, w))
    for c, w in words:
        l = TALK.getlength(w)
        if cur + l > W * .66 and lines[-1]: lines.append([]); cur = 0; w = w.lstrip(); l = TALK.getlength(w)
        lines[-1].append((c, w)); cur += l
    def go(a, c):
        y = H - 118 * S - 44 * S * len(lines)
        for ln in lines:
            x = (W - sum(TALK.getlength(w) for _, w in ln)) / 2
            for q, w in ln: a.text((x, y), w, font=TALK, fill=255); c.text((x, y), w, font=TALK, fill=q, stroke_width=2, stroke_fill=q); x += TALK.getlength(w)
            y += 44 * S
    return layer(go)
def title(s):
    ls = [re.sub(r'<.*?>', '', x) for x in s.split('|')]
    def go(a, c):
        y = H * .46 - 40 * S
        for i, l in enumerate(ls):
            f = TITLE if i == 0 else UNDER
            for d, v in ((a, 255), (c, '#FAEDD1')): d.text(((W - f.getlength(l)) / 2, y), l, font=f, fill=v)
            y += (92 if i == 0 else 50) * S
    return layer(go)
memo = {}
def put(x, kind, s, a):
    if a < .004 or not s.strip(): return x
    if (kind, s) not in memo: memo[kind, s] = (talk if kind == 't' else title)(s)
    l = memo[kind, s]
    if l is None: return x
    y0, y1, m, sh, c = l; r = x[y0:y1].astype(np.float32); r *= 1 - sh * a; r += (c - r) * (m * a); x[y0:y1] = r + .5; return x
part = OUT + '.video.mp4'; o = av.open(part, 'w'); v = o.add_stream('libx264', rate=FPS); v.width, v.height, v.pix_fmt = W, H, 'yuv420p'; v.options = {'crf': CRF, 'preset': 'medium', 'tune': 'film', 'profile': 'high', 'maxrate': '14M', 'bufsize': '28M'}; v.codec_context.gop_size = 60; v.codec_context.color_primaries = 1; v.codec_context.color_trc = 1; v.codec_context.colorspace = 1; v.codec_context.color_range = 1; v.time_base = Fraction(1, FPS)
i = 0; tiles = []; said = {}; log = open(D + '/words.tsv', encoding='utf-8'); idle = time.time()
while True:
    f = D + '/f%05d.raw' % i
    if not os.path.exists(f):
        if os.path.exists(D + '/done.txt') and not os.path.exists(f): break
        if time.time() - idle > 240: print('waited too long at picture', i); break
        time.sleep(.01); continue
    idle = time.time()
    for k in range(300):          # Windows may hold a new file for a moment
        try: x = np.fromfile(f, np.uint8).reshape(H, W, 3)[::-1].copy(); break
        except (PermissionError, ValueError): time.sleep(.02)
    else: sys.exit('cannot read ' + f)
    while i not in said:
        l = log.readline()
        if not l.endswith('\n'): time.sleep(.005); continue
        q = l.rstrip('\n').split('\t'); said[int(q[0])] = q
    _, black, ta, t, ca, c = said.pop(i)
    if float(black) > 0: x = (x * (1 - float(black)) + .5).astype(np.uint8)
    x = put(x, 't', t, float(ta)); x = put(x, 'c', c, float(ca)); fr = av.VideoFrame.from_ndarray(x, format='rgb24').reformat(format='yuv420p', dst_colorspace=1, src_color_range=2, dst_color_range=1); fr.pts = i; fr.time_base = Fraction(1, FPS)
    for p in v.encode(fr): o.mux(p)
    if SHEET and i % round(EV * FPS) == 0:
        q = Image.fromarray(x).resize((WD, round(WD * H / W)), Image.LANCZOS); ImageDraw.Draw(q).text((6, 4), '%.1f' % (i / FPS), fill=(255, 255, 0), font=ImageFont.truetype(R + 'AlegreyaSans-Medium.ttf', 18)); tiles.append(q)
    for k in range(300):
        try: os.remove(f); break
        except PermissionError: time.sleep(.02)
    i += 1
    if i % 300 == 0: print(i, 'pictures', round(time.time() - t0), 's', flush=True)
for p in v.encode(None): o.mux(p)
o.close()
if tiles:
    tw, th = tiles[0].size; n = (len(tiles) + COL - 1) // COL; pages = max(1, -(-n * th // 2300)); per = -(-n // pages)
    for k in range(pages):
        g = tiles[k * per * COL:(k + 1) * per * COL]; a = Image.new('RGB', (COL * tw, th * -(-len(g) // COL)))
        for j, q in enumerate(g): a.paste(q, (j % COL * tw, j // COL * th))
        a.save(SHEET.replace('.jpg', '_%d.jpg' % k if pages > 1 else '.jpg'), quality=88)
s = np.fromfile(D + '/sound.f32', np.float32); s = s[:len(s) // CH * CH].reshape(-1, CH); s = s if CH == 2 else np.repeat(s, 2, 1); need = round(i / FPS * HZ); s = s[:need] if len(s) >= need else np.pad(s, ((0, need - len(s)), (0, 0)))
lv = 20 * np.log10(np.sqrt((s ** 2).mean()) + 1e-9); pk = np.abs(s).max(); g = min(10 ** ((-19 - lv) / 20), 6) if pk > 0 else 1; y = s * g; over = np.abs(y) > .7; y[over] = np.sign(y[over]) * (.7 + .27 * np.tanh((np.abs(y[over]) - .7) / .27)); print('sound: level %.1f dB, peak %.2f, raised by %.1f dB, %.1f s' % (lv, pk, 20 * np.log10(g), len(s) / HZ))
ed = int(.4 * HZ); y[-ed:] *= np.linspace(1, 0, ed)[:, None]; src = av.open(part); o = av.open(OUT, 'w', options={'movflags': '+faststart'}); vs = o.add_stream_from_template(src.streams.video[0]); a = o.add_stream('aac', rate=HZ); a.bit_rate = 224000; a.cctx.layout = "stereo"
for p in src.demux(src.streams.video[0]):
    if p.dts is None: continue
    p.stream = vs; o.mux(p)
y = y.T.astype(np.float32).copy(order='C')
for k in range(0, y.shape[1], 1024):
    b = y[:, k:k + 1024].copy(order='C'); fr = av.AudioFrame.from_ndarray(b, format='fltp', layout='stereo'); fr.sample_rate = HZ; fr.pts = k; fr.time_base = Fraction(1, HZ)
    for p in a.encode(fr): o.mux(p)
for p in a.encode(None): o.mux(p)
o.close(); src.close(); os.remove(part); print('film ready:', OUT, i, 'pictures', round(i / FPS, 1), 's', round(os.path.getsize(OUT) / 1e6, 1), 'MB in', round(time.time() - t0), 's')
