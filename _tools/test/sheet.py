import sys,os
from PIL import Image
out,cols,W=sys.argv[1],int(sys.argv[2]),int(sys.argv[3]); fs=sys.argv[4:]
ims=[Image.open(f).convert('RGB') for f in fs]; ims=[i.resize((W,int(i.height*W/i.width))) for i in ims]; h=max(i.height for i in ims)
S=Image.new('RGB',(cols*W,((len(ims)+cols-1)//cols)*h)); [S.paste(i,((k%cols)*W,(k//cols)*h)) for k,i in enumerate(ims)]; S.save(out,quality=85); print(out,S.size)
