"""The carpet of the study: a woven field with a medallion and borders. Own design, drawn here."""
import math, numpy as np
from PIL import Image, ImageDraw, ImageFilter
W, H = 768, 984; im = Image.new('RGB', (W, H), (74, 17, 22)); d = ImageDraw.Draw(im)
NAVY, RED, CREAM, OCHRE, TEAL = (22, 30, 56), (96, 22, 26), (196, 172, 128), (170, 112, 44), (34, 74, 78)
def star(x, y, r, n, inner, col, turn=0):
    d.polygon([(x + math.cos(turn + k * math.pi / n) * (r if k % 2 == 0 else r * inner), y + math.sin(turn + k * math.pi / n) * (r if k % 2 == 0 else r * inner)) for k in range(2 * n)], fill=col)
def rhomb(x, y, a, b, col): d.polygon([(x - a, y), (x, y - b), (x + a, y), (x, y + b)], fill=col)
def band(o, w, col): d.rectangle([o, o, W - 1 - o, H - 1 - o], fill=col)
band(0, 0, NAVY); band(14, 0, OCHRE); band(20, 0, NAVY)
for k in range(17): # outer border: stars and leaves
    pass
def along(o, step, f):
    nx = round((W - 2 * o) / step); ny = round((H - 2 * o) / step)
    for i in range(nx + 1): x = o + (W - 2 * o) * i / nx; f(x, o, i); f(x, H - o, i)
    for j in range(1, ny): y = o + (H - 2 * o) * j / ny; f(o, y, j); f(W - o, y, j)
def one(x, y, i):
    if i % 2 == 0: star(x, y, 23, 8, .52, CREAM); star(x, y, 15, 8, .5, RED); star(x, y, 6, 8, .6, OCHRE)
    else: rhomb(x, y, 14, 14, TEAL); rhomb(x, y, 7, 7, CREAM)
along(54, 45, one); band(88, 0, OCHRE); band(93, 0, CREAM); band(98, 0, NAVY)
def two(x, y, i): rhomb(x, y, 9, 9, OCHRE if i % 2 else CREAM); rhomb(x, y, 4, 4, RED)
along(111, 21, two); band(124, 0, CREAM); band(128, 0, RED)
for j in range(-1, 24): # field of small flowers
    for i in range(-1, 14):
        x, y = 150 + i * 42 + (j % 2) * 21, 156 + j * 30
        if not (142 < x < W - 142 and 142 < y < H - 142): continue
        star(x, y, 8, 4, .4, OCHRE if (i + j) % 3 else CREAM, .78); d.ellipse([x - 2, y - 2, x + 2, y + 2], fill=NAVY)
cx, cy = W / 2, H / 2
for cxx, cyy in ((128, 128), (W - 129, 128), (128, H - 129), (W - 129, H - 129)): # corners
    for r, c in ((150, OCHRE), (143, NAVY), (118, CREAM), (112, TEAL), (70, OCHRE), (64, RED)):
        q = Image.new('L', (W, H), 0); g = ImageDraw.Draw(q); g.polygon([(cxx + math.cos(k * math.pi / 32) * r * (1 + .07 * math.cos(k * math.pi / 32 * 12)), cyy + math.sin(k * math.pi / 32) * r * (1 + .07 * math.cos(k * math.pi / 32 * 12))) for k in range(64)], fill=255)
        m = Image.new('L', (W, H), 0); ImageDraw.Draw(m).rectangle([128, 128, W - 129, H - 129], fill=255); im.paste(c, (0, 0), Image.fromarray(np.minimum(np.array(q), np.array(m))))
d = ImageDraw.Draw(im)
def medal(a, b, col, n=16, w=.08): d.polygon([(cx + math.cos(k * math.pi / 64) * a * (1 + w * math.cos(k * math.pi / 64 * n)), cy + math.sin(k * math.pi / 64) * b * (1 + w * math.cos(k * math.pi / 64 * n))) for k in range(128)], fill=col)
for a, b, c in ((190, 262, OCHRE), (182, 253, NAVY), (150, 214, CREAM), (144, 207, RED), (104, 150, OCHRE), (98, 143, TEAL), (58, 84, CREAM), (52, 77, NAVY)): medal(a, b, c)
for k in range(16): t = k * math.pi / 8; star(cx + math.cos(t) * 165, cy + math.sin(t) * 232, 11, 6, .5, CREAM); star(cx + math.cos(t) * 122, cy + math.sin(t) * 177, 10, 4, .4, OCHRE)
star(cx, cy, 44, 8, .55, OCHRE); star(cx, cy, 28, 8, .5, CREAM); star(cx, cy, 12, 8, .6, RED)
rng = np.random.default_rng(3); a = np.asarray(im.filter(ImageFilter.GaussianBlur(.7))).astype(float); lines = rng.normal(1, .09, (H, 1, 1)); knots = rng.normal(1, .10, (H, W, 1))
worn = np.asarray(Image.fromarray((rng.random((9, 7)) * 255).astype('uint8')).resize((W, H), Image.BICUBIC)).astype(float)[..., None] / 255
a = a * lines * knots * (.72 + .42 * worn); a = a * .93 + np.array([96, 84, 66]) * .07
Image.fromarray(np.clip(a, 0, 255).astype('uint8')).save('../WizWorld/Assets/Academy/Art/Tex/rug_c.jpg', quality=88); print('rug', W, H)
