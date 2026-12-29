# splice.py OLD.mp4 NEW.mp4 OUT.mp4: puts the pictures of NEW in place of the first pictures of OLD and keeps the sound of OLD. OLD must have a key picture where NEW ends. Without NEW and OUT: lists the key pictures of the first 25 seconds.
import sys; sys.path.insert(0, r'C:\Users\addu3\Desktop\wizworld\_tools\pylib'); import av
old = av.open(sys.argv[1]); vs = old.streams.video[0]; fps = float(vs.average_rate); nr = lambda p: round(float(p.pts * p.time_base) * fps)
if len(sys.argv) < 4: print('key pictures:', [nr(p) for p in old.demux(vs) if p.dts is not None and p.is_keyframe and nr(p) < 25 * fps]); sys.exit()
new = av.open(sys.argv[2]); ns = new.streams.video[0]; first = [p for p in new.demux(ns) if p.dts is not None]; k = len(first); assert sorted(nr(p) for p in first) == list(range(k)), 'pictures missing in the new part'
rest, sound = [], []; seen = False
for p in old.demux(vs, old.streams.audio[0]):
    if p.dts is None: continue
    if p.stream.type == 'audio': sound.append(p); continue
    seen = seen or (p.is_keyframe and nr(p) == k)
    if seen: rest.append(p)
assert seen, 'no key picture at %d' % k; assert min(nr(p) for p in rest) == k
assert bytes(vs.codec_context.extradata) == bytes(ns.codec_context.extradata), 'the two were made with different settings'
o = av.open(sys.argv[3], 'w', options={'movflags': '+faststart'}); v = o.add_stream_from_template(vs); a = o.add_stream_from_template(old.streams.audio[0])
for p in first: p.pts = round(p.pts * p.time_base / vs.time_base); p.dts = round(p.dts * p.time_base / vs.time_base); p.time_base = vs.time_base
last = -10 ** 9
for p in first + rest: assert p.dts > last, 'order'; last = p.dts
for p in sorted(first + rest + sound, key=lambda p: float(p.dts * p.time_base)): p.stream = v if p.stream.type == 'video' else a; o.mux(p)
o.close(); c = av.open(sys.argv[3]); n = sum(1 for _ in c.decode(video=0)); print('spliced: %d new pictures, %d in all' % (k, n))
