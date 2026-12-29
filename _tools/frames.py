# frames.py FILM OUT.jpg COLS t1 t2 ... : single pictures of a film side by side
import sys; sys.path.insert(0, r'C:\Users\addu3\Desktop\wizworld\_tools\pylib'); import av; from PIL import Image
c = av.open(sys.argv[1]); want = sorted(map(float, sys.argv[4:])); got = []; n = int(sys.argv[3])
for f in c.decode(video=0):
    if want and float(f.pts * f.time_base) >= want[0]: got.append(f.to_image()); want.pop(0)
    if not want: break
w, h = got[0].size; a = Image.new('RGB', (w * n, h * -(-len(got) // n)))
for i, g in enumerate(got): a.paste(g, (i % n * w, i // n * h))
a.save(sys.argv[2], quality=90); print(a.size)
