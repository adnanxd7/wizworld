"""sheet.py OUT COLS files... : contact sheet"""
import sys
from PIL import Image,ImageDraw
out,c=sys.argv[1],int(sys.argv[2]); F=sys.argv[3:]; W,H=480,270; r=-(-len(F)//c); s=Image.new('RGB',(W*c,H*r))
for i,f in enumerate(F): im=Image.open(f).resize((W,H)); ImageDraw.Draw(im).text((6,4),f.split('/')[-1][:-4],fill='yellow'); s.paste(im,((i%c)*W,(i//c)*H))
s.save(out,quality=88)
