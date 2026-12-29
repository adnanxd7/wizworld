# python3 test/wander.py PART SECONDS SEED OUT : random real keys in one part of the chapter, a picture every 2 s; prints where the student was
import random, subprocess, sys, time, os
part, secs, seed, out = sys.argv[1], int(sys.argv[2]), int(sys.argv[3]), sys.argv[4]; random.seed(seed)
T = '/mnt/c/Users/addu3/Desktop/wizworld/_tools/'; os.chdir(T)
def u(*a, wait=20): return subprocess.run(['python.exe', 'u.py', '--wait', str(wait), *a], capture_output=True, text=True).stdout.replace('\r', '')
def pt(c): return u('call|Academy.EditorTools.PlayTest.' + c)
u('stop', wait=30); time.sleep(1); u('play', wait=60); time.sleep(5); pt('At|' + part); time.sleep(float(sys.argv[5]) if len(sys.argv) > 5 else 2)
ks, t = ['0.2 down W'], .4
while t < secs:
    ks.append(f'{t:.1f} yaw {random.randrange(360)}')
    if random.random() < .4: ks.append(f'{t + .2:.1f} down LeftShift'); ks.append(f'{t + 1.4:.1f} up LeftShift')
    if random.random() < .35: ks.append(f'{t + random.uniform(.3, 1.2):.1f} tap Space')
    t += random.uniform(1.2, 2.6)
ks.append(f'{secs:.1f} up W'); ks.append(f'{secs + .3:.1f} say end'); ks.sort(key=lambda x: float(x.split()[0]))
pt('Keys|' + ';'.join(ks)); s = time.time(); n = 0; os.makedirs('out/new/w', exist_ok=True)
for f in os.listdir('out/new/w'): os.remove('out/new/w/' + f)
while time.time() - s < secs: pt(f'Shot|C:/Users/addu3/Desktop/wizworld/_tools/out/new/w/{n:02d}.png'); n += 1; time.sleep(max(0, 2 * n - (time.time() - s)))
time.sleep(1); r = pt('KeysReport'); open('out/new/w/report.txt', 'w').write(r)
import re
ys = [(m.group(1), float(m.group(3)), m.group(2) + ',' + m.group(4)) for m in re.finditer(r'(?m)^([\d.]+s [^:]+): at \(([-\d.]+), ([-\d.]+), ([-\d.]+)\)', r)]
print('heights', sorted({round(y, 1) for _, y, _ in ys})); print('waits', re.findall(r'took (\d+) ms', r)); print(u('logs|80').count('Exception'), 'exceptions')
subprocess.run(['python.exe', '-I', 'test/sheet.py', out, '5', '480', *sorted('out/new/w/' + f for f in os.listdir('out/new/w') if f.endswith('.png'))])
