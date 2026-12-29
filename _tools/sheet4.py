import sys
from PIL import Image
o='C:/Users/addu3/Desktop/wizworld/_tools/out/'; k=sys.argv[1]; n=int(sys.argv[2]); im=[Image.open(o+k+'_%d.png'%i).convert('RGB') for i in range(n)]; w,h=im[0].size; W=Image.new('RGB',(w*n,h))
for i,x in enumerate(im): W.paste(x,(i*w,0))
s=float(sys.argv[3]) if len(sys.argv)>3 else 1; W.resize((int(w*n*s),int(h*s)),Image.LANCZOS).save(o+k+'.jpg',quality=90)
