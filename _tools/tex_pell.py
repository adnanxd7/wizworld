# Mr. Pell's skin, coat, boots and gloves
import re; src=open('C:/Users/addu3/Desktop/wizworld/_tools/tex_chars.py',encoding='utf8').read()
exec(src[:src.index("c=L(RB+'Medical_Male_03")]); i=src.index('def head('); exec(src[i:src.index("head('Male_Adult_02'")])
G='Gardener_Male_01'; head(G,'m106','Pell',(.97,.96,.98))
c=L(RB+G+'/m106_body_color.tga'); s=L(RB+G+'/m106_body_specular.tga','L'); H,W=s.shape; yy,xx=np.mgrid[0:H,0:W]/float(H); mx=c.max(2); mn=c.min(2)
F=lambda m,r=1.5: nd.gaussian_filter(m.astype(np.float32),r)[...,None]
boot=nd.binary_closing((c[...,0]-c[...,2]>.28)&(c[...,1]>.35),iterations=6); boot|=(yy>.86)&(((xx>.21)&(xx<.39))|((xx>.61)&(xx<.79)))&(mx>.03)
glove=nd.binary_closing((yy>.795)&((xx<.265)|(xx>.735))&(mx>.2),iterations=6)&~boot; shirt=nd.binary_closing((mx-mn<.09)&(mx>.38)&(xx>.3)&(xx<.7),iterations=4)
coat=(yy>.03)&~boot&~glove&~shirt&(mx>.03); trous=coat&(((xx<.30)|(xx>.70))&(yy<.345))
l=lum(lin(c)); hb=lum(tile(L(D+'polyhaven/textures/poly_wool_herringbone/poly_wool_herringbone_diff_2k.jpg'),5)); hb=hb/nd.gaussian_filter(hb,40)
def dye(m,col,wool=0,p=.9): 
    k=(l/np.median(l[m]))**p; return np.clip(k,.25,2.4)[...,None]*np.array(col,np.float32)*(1 if not wool else (1+wool*(hb-1))[...,None])
o=lin(c)
for m,col,wv,p in ((coat,(.017,.023,.040),.8,.9),(trous,(.040,.036,.034),.6,.9),(boot,(.045,.022,.011),0,.9),(glove,(.075,.040,.020),0,.75),(shirt,(.50,.45,.36),0,.8)): f=F(m); o=o*(1-f)+dye(m,col,wv,p)*f
S(srgb(o),'Pell_Body_Color.png'); Image.open(RB+G+'/m106_body_normal.tga').convert('RGB').save(O+'Pell_Body_Normal.png',compress_level=4)
sm=np.clip(.13+s*.4,0,.4); sm=np.where(boot,.46+s*.2,sm); sm=np.where(glove,.34,sm); S(np.dstack([s*0,s*0+1,s*0,sm]),'Pell_Body_Mask.png')
Z=Image.new('RGB',(1200,600)); [Z.paste(Image.open(O+n).convert('RGB').resize((600,600)),(k*600,0)) for k,n in enumerate(('Pell_Body_Color.png','Pell_Head_Mask.png'))]; Z.save('out/pell_tex.jpg',quality=88)
