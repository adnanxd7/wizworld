import numpy as np
from PIL import Image
from scipy import ndimage as nd
import colorsys
D='C:/Users/addu3/Desktop/wizworld/_downloads/'; RB=D+'rocketbox/'; O='C:/Users/addu3/Desktop/wizworld/WizWorld/Assets/Academy/Characters/Textures/'
def L(p,m='RGB'): return np.asarray(Image.open(p).convert(m)).astype(np.float32)/255
def S(a,p): Image.fromarray((np.clip(a,0,1)*255+.5).astype(np.uint8)).save(O+p,compress_level=4)
def lin(x): return np.where(x<=.04045,x/12.92,((x+.055)/1.055)**2.4)
def srgb(x): x=np.clip(x,0,1); return np.where(x<=.0031308,x*12.92,1.055*x**(1/2.4)-.055)
def lum(x): return x@np.array([.2126,.7152,.0722],np.float32)
def tile(img,n,size=2048):
    k=size//n; k+=(size%n>0); im=Image.fromarray((img*255).astype(np.uint8)).resize((k,k),Image.LANCZOS); a=np.asarray(im).astype(np.float32)/255
    return np.tile(a,(n,n)+((1,) if a.ndim==3 else ()))[:size,:size]
c=L(RB+'Medical_Male_03/m153_body_color.tga'); n=L(RB+'Medical_Male_03/m153_body_normal.tga'); s=L(RB+'Medical_Male_03/m153_body_specular.tga','L')
H,W=s.shape; yy,xx=np.mgrid[0:H,0:W]/2048.
mx=c.max(2); mn=c.min(2); sat=(mx-mn)/np.maximum(mx,1e-3); L0=lum(c)
hsv_blue=(c[...,2]-c[...,0])>.10
bottom=yy>.878
tie=nd.binary_closing((yy>.872)&(xx>.36)&(xx<.665)&(mx>.17)&~((xx>.395)&(xx<.565)&(yy>.962)),iterations=8)
badge=((xx>.655)&(xx<.76)&(yy>.93))|((xx>.24)&(xx<.36)&(yy>.93))
coat=(sat<.16)&(mx>.33)&~hsv_blue&~bottom
coat|=(bottom&(xx>.40)&(xx<.56)&(yy>.968))
coat=nd.binary_closing(coat,iterations=3)&~hsv_blue&~tie
shirt=hsv_blue&~tie&~badge&(yy>.36)&(yy<.80)
skin=(c[...,0]-c[...,2]>.12)&(yy>.80)&((xx<.27)|(xx>.74))
shoes=(yy>.68)&(((xx>.21)&(xx<.375))|((xx>.625)&(xx<.79)))&(mx<.30)&~coat
trous=(mx<.33)&(yy<.50)&~coat&~shirt
F=lambda m,r=1.2: nd.gaussian_filter(m.astype(np.float32),r)
# --- coat: warm brown travelling wool with a fine herringbone weave
hb=lum(tile(L(D+'polyhaven/textures/poly_wool_herringbone/poly_wool_herringbone_diff_2k.jpg'),5)); hb=hb/nd.gaussian_filter(hb,40)
lo=nd.gaussian_filter(L0,30)/np.maximum(nd.gaussian_filter(coat.astype(np.float32),30),.05); det=np.clip(L0/np.maximum(nd.gaussian_filter(L0*coat,6)/np.maximum(nd.gaussian_filter(coat.astype(np.float32),6),.05),.05),.4,1.6)
shade=np.clip((L0/.86),.25,1.15)**1.9*det**1.7
brown=lin(np.array([.40,.275,.178],np.float32))
cl=brown*(shade*hb**.8)[...,None]
rng=np.random.default_rng(4); wear=nd.gaussian_filter(rng.standard_normal((H,W)).astype(np.float32),24); wear=wear/wear.std(); cl*= (1+.07*wear)[...,None]
# lapels/collar a deeper tone
lap=(((xx>.272)&(xx<.352)&(yy>.535)&(yy<.845))|((xx>.648)&(xx<.728)&(yy>.535)&(yy<.845)))
cl=np.where((lap&coat)[...,None],cl*np.array([.50,.47,.47],np.float32),cl)
base=lin(c); out=base.copy()
def mix(m,new): 
    global out
    k=F(m)[...,None]; out=out*(1-k)+new*k
mix(trous,np.array([1.02,.86,.72],np.float32)*(lum(base)[...,None]*2.3+.004))
mix(shoes,np.array([.115,.058,.030],np.float32)*np.clip(lum(base)/.020,.35,3.2)[...,None]**.8)
mix(coat,cl)
shd=np.clip(lum(base)/.36,.05,1.5)[...,None]
mix(shirt,lin(np.array([.80,.755,.67],np.float32))*shd**1.1)
# tie -> deep teal with a thin gold stripe
tl=L0/np.maximum(nd.gaussian_filter(L0,12),.05); tm=np.clip((tl-1.12)/.25,0,1)[...,None]
mix(tie,lin(np.array([.075,.20,.205],np.float32))*np.clip(tl,.5,1.3)[...,None]*(1-tm*.7)+lin(np.array([.55,.42,.20],np.float32))*tm*.45)
# hands: match the younger head's skin
h=lin(L(RB+'Male_Adult_02/m003_head_color.tga')); neck=h[1130:1500,700:1250].reshape(-1,3).mean(0); hand=base[skin].mean(0); r=np.clip(neck/hand,.6,1.7); print('skin ratio',r)
mix(skin,base*r*np.array([.93,.90,.90],np.float32))
edge=nd.binary_dilation(coat,iterations=7)&~coat&~nd.binary_dilation(shirt|skin|tie|trous|shoes|badge,iterations=2)
idx=nd.distance_transform_edt(~nd.binary_erosion(coat,iterations=4),return_distances=False,return_indices=True); out[edge]=out[idx[0],idx[1]][edge]
rim=coat&~nd.binary_erosion(coat,iterations=4); out[rim]=out[idx[0],idx[1]][rim]
S(srgb(out),'Student_Body_Color.png')
# normals: add weave on the coat
wn=tile(L(D+'polyhaven/textures/poly_wool_herringbone/poly_wool_herringbone_nor_gl_2k.jpg'),5)*2-1; N=n*2-1; k=F(coat)[...,None]*.55
N[...,:2]+=wn[...,:2]*k; N/=np.linalg.norm(N,axis=2,keepdims=True); S(N*.5+.5,'Student_Body_Normal.png')
# mask: R metal, G occlusion, B detail, A smoothness
btn=(s>.36)&(yy<.80); mb=F(btn,.8)
sm=np.full((H,W),.18,np.float32); sm=np.where(coat,.12+.10*np.clip(1-det,0,1),sm); sm=np.where(shirt,.22,sm); sm=np.where(shoes,.52,sm); sm=np.where(tie,.42,sm); sm=np.where(skin,.42+s*.5,sm); sm=sm*(1-mb)+.72*mb
ao=np.ones((H,W),np.float32)
S(np.dstack([mb,ao,F(skin,2),sm]),'Student_Body_Mask.png')
out2=np.asarray(Image.open(O+'Student_Body_Color.png')).astype(np.float32)/255
g=srgb(np.array([.60,.40,.14],np.float32)); S(out2*(1-mb[...,None])+g*mb[...,None],'Student_Body_Color.png')
# --- heads and hair
def head(folder,k,name,tint=(1,1,1)):
    a=lin(L(RB+folder+'/'+k+'_head_color.tga'))*np.array(tint,np.float32); S(srgb(a),name+'_Head_Color.png')
    Image.open(RB+folder+'/'+k+'_head_normal.tga').convert('RGB').save(O+name+'_Head_Normal.png',compress_level=4)
    sp=L(RB+folder+'/'+k+'_head_specular.tga','L'); print(name,'head spec mean',sp.mean(),np.percentile(sp,[5,50,95,99]))
    yy2,xx2=np.mgrid[0:sp.shape[0],0:sp.shape[1]]/float(sp.shape[0]); eye=((xx2-.263)**2+(yy2-.932)**2)<.0033; mouth=(yy2>.58)&(xx2<.21); hairy=nd.binary_closing((lum(a)<.085)&(yy2<.50)&~((yy2>.225)&(xx2>.36)&(xx2<.64)),iterations=4); sk=nd.gaussian_filter((~(eye|mouth|hairy)).astype(np.float32),2)
    smo=np.clip(.27+sp*1.0,0,.62); smo=np.where(eye,.88,smo); smo=np.where(mouth,.6,smo); smo=np.where(hairy,.12,smo); S(np.dstack([sp*0,np.where(mouth,.55,np.where(hairy,.6,1.)),sk,smo]),name+'_Head_Mask.png')
    o=Image.open(RB+folder+'/'+k+'_opacity_color.tga').convert('RGBA'); a=np.asarray(o).astype(np.float32)/255
    # bleed hair colour under the transparent area so edges stay dark
    m=a[...,3]>.35; idx=nd.distance_transform_edt(~m,return_distances=False,return_indices=True); a[...,:3]=a[...,:3][idx[0],idx[1]]; S(a,name+'_Hair_Color.png')
head('Male_Adult_02','m003','Student'); head('Male_Adult_03','m004','Professor')
c=lin(L(RB+'Male_Adult_03/m004_body_color.tga')); S(srgb(c),'Professor_Body_Color.png')
Image.open(RB+'Male_Adult_03/m004_body_normal.tga').convert('RGB').save(O+'Professor_Body_Normal.png',compress_level=4)
sp=L(RB+'Male_Adult_03/m004_body_specular.tga','L'); print('prof body spec',np.percentile(sp,[5,50,95,99.5])); sc=np.asarray(Image.open(O+'Professor_Body_Color.png')).astype(np.float32)/255; yy3,xx3=np.mgrid[0:2048,0:2048]/2048.; sk=((sc[...,0]-sc[...,2]>.10)&(yy3>.80)&((xx3<.26)|(xx3>.74))&(sc[...,0]>.45)).astype(np.float32); sk=nd.gaussian_filter(nd.binary_closing(sk>0,iterations=3).astype(np.float32),2); S(np.dstack([sp*0,sp*0+1,sk,np.clip(.15+sp*.9+sk*.24,0,.7)]),'Professor_Body_Mask.png')
im=[Image.open(O+x).convert('RGB').resize((900,900)) for x in ['Student_Body_Color.png','Professor_Body_Color.png']]; Z=Image.new('RGB',(1800,900)); Z.paste(im[0],(0,0)); Z.paste(im[1],(900,0)); Z.save('out/tex2.jpg',quality=88)
