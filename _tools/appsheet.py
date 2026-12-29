from PIL import Image;import glob
f=sorted(glob.glob('_tools/out/app?.png'));o=Image.new('RGB',(1920,540*((len(f)+1)//2)))
for i,p in enumerate(f):o.paste(Image.open(p).convert('RGB').resize((960,540),3),(i%2*960,i//2*540))
o.save('_tools/out/app.jpg')
