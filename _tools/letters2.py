"""letters2.py [OUT.amesh] : the metal names again, straight from the logo curves: exact corners, smooth rounds, an even polished edge. No Blender needed."""
import sys,re; R='C:/Users/addu3/Desktop/wizworld/'; sys.path[:0]=[R+'_tools',R+'_tools/pylib']
import numpy as np, amesh, shapely; from shapely.geometry import Polygon; from shapely.ops import unary_union
from fontTools.ttLib import TTFont; from fontTools.pens.recordingPen import DecomposingRecordingPen,RecordingPen; from fontTools.svgLib.path import parse_path
def rings(rec,scale,flip):
    """curves to fine polygons; steps are chosen so that no flat piece can be seen"""
    out=[];cur=[];P=lambda q:np.array([q[0],-q[1] if flip else q[1]],float)
    for op,a in rec:
        if op=='moveTo': cur=[P(a[0])]
        elif op=='lineTo': cur.append(P(a[0]))
        elif op in('curveTo','qCurveTo'):
            pts=[P(q) for q in a]; segs=[]
            if op=='curveTo': segs=[[cur[-1]]+pts]
            else:
                s=cur[-1]
                for i in range(len(pts)-1): e=pts[-1] if i==len(pts)-2 else (pts[i]+pts[i+1])/2; segs.append([s,s+(pts[i]-s)*2/3,e+(pts[i]-e)*2/3,e]); s=e
            for s in segs:
                d=(np.linalg.norm(s[1]-s[0])+np.linalg.norm(s[2]-s[1])+np.linalg.norm(s[3]-s[2]))*scale; n=int(np.clip(np.ceil(d/.12),4,40)); t=np.arange(1,n+1)[:,None]/n; cur.extend((1-t)**3*s[0]+3*(1-t)**2*t*s[1]+3*(1-t)*t*t*s[2]+t**3*s[3])
        elif op in('closePath','endPath'):
            if len(cur)>2: out.append(np.array(cur))
            cur=[]
    return out
def shape(rs):
    g=Polygon()
    for r in rs: g=g.symmetric_difference(Polygon(r).buffer(0))
    return g
def joined(rs):
    """font letters: strokes may overlap, holes run the other way round"""
    ar=lambda r: float(np.sum(r[:,0]*np.roll(r[:,1],-1)-np.roll(r[:,0],-1)*r[:,1])); main=np.sign(ar(max(rs,key=lambda r:abs(ar(r))))); return unary_union([Polygon(r).buffer(0) for r in rs if ar(r)*main>0]).difference(unary_union([Polygon(r).buffer(0) for r in rs if ar(r)*main<0]))
def svg(f):
    t=open(R+'_tools/brand/'+f,encoding='utf8').read(); vb=[float(x) for x in re.search(r'viewBox="([^"]+)"',t)[1].split()]; g=[]
    for d in re.findall(r'<path[^>]*? d="([^"]+)"',t):
        p=RecordingPen(); parse_path(d,p); g.append(shape(rings(p.value,46/vb[2],True)))
    g=unary_union(g); big=max(p.area for p in polys(g)); return unary_union([p for p in polys(g) if f!='kanan-wordmark.svg' or p.area>big*.06])      # without the tiny registered sign
def word(t,font):
    f=TTFont(R+font); gs=f.getGlyphSet(location={'wght':600}) if 'fvar' in f else f.getGlyphSet(); cm=f.getBestCmap(); x=0; g=[]
    for c in t: n=cm[ord(c)]; p=DecomposingRecordingPen(gs); gs[n].draw(p); g.append(shapely.affinity.translate(joined(rings(p.value,.012,False)),x)); x+=gs[n].width+18
    return unary_union(g)
import shapely.affinity
def polys(g): return [p for p in (g.geoms if hasattr(g,'geoms') else [g]) if p.geom_type=='Polygon' and p.area>1e-4]
def flat(g):
    T=[]
    for p in polys(g):
        for t in shapely.constrained_delaunay_triangles(p).geoms: T.append(np.array(t.exterior.coords)[:3])
    return np.array(T)
def solid(g,width,deep,b):
    x0,y0,x1,y1=g.bounds; k=width/(x1-x0); g=shapely.affinity.scale(shapely.affinity.translate(g,-(x0+x1)/2,-(y0+y1)/2),k,k,origin=(0,0)); g=shapely.remove_repeated_points(g.simplify(.0015),.004); inn=g.buffer(-b,join_style='mitre',mitre_limit=3).simplify(.0015)
    z=deep/2; T=[];D=[]                                   # triangles and which way they face
    f=flat(inn); T.append(np.dstack([f,np.full(f.shape[:2],-z)])); D.append(np.tile([0,0,-1.],(len(f),1)))
    band=flat(g.difference(inn)); edge=shapely.boundary(inn); q=shapely.distance(shapely.points(band.reshape(-1,2)),edge).reshape(band.shape[:2])<1e-6; T.append(np.dstack([band,np.where(q,-z,-z+b)])); D.append(np.full((len(band),3),np.nan))
    for p in polys(g):
        for r,hole in [(p.exterior,0)]+[(h,1) for h in p.interiors]:
            c=np.array(r.coords); s=1 if r.is_ccw else -1; a,e=c[:-1],c[1:]; d=e-a; n=np.c_[d[:,1],-d[:,0]]*s*(-1 if hole else 1); n/=np.linalg.norm(n,axis=1)[:,None]; A=np.c_[a,np.full(len(a),-z+b)];B=np.c_[e,np.full(len(a),-z+b)];C=np.c_[e,np.full(len(a),z)];E=np.c_[a,np.full(len(a),z)]
            T+=[np.stack([A,B,C],1),np.stack([A,C,E],1)]; D+=[np.c_[n,np.zeros(len(n))]]*2
    back=flat(g); T.append(np.dstack([back,np.full(back.shape[:2],z)])); D.append(np.tile([0,0,1.],(len(back),1)))
    T=np.concatenate(T); D=np.concatenate(D); cr=np.cross(T[:,1]-T[:,0],T[:,2]-T[:,0]); ar=np.linalg.norm(cr,axis=1); ok=ar>1e-9; T,D,cr,ar=T[ok],D[ok],cr[ok],ar[ok]; want=np.where(np.isnan(D),np.array([0,0,-1.]),D); fl=(cr*want).sum(1)<0; T[fl]=T[fl][:,[0,2,1]]; cr[fl]*=-1; un=cr/ar[:,None]
    V=T.reshape(-1,3); _,idx=np.unique(np.round(V,3),axis=0,return_inverse=True); idx=idx.reshape(-1); by={}
    for i,v in enumerate(idx): by.setdefault(v,[]).append(i//3)
    N=np.zeros_like(V)
    for i,v in enumerate(idx):
        near=np.array(by[v]); near=near[un[near]@un[i//3]>.93]; s=cr[near].sum(0); N[i]=s/max(np.linalg.norm(s),1e-12)
    edge_=np.isnan(D[:,0]).repeat(3); return V,N,V[:,:2]/6,edge_
def weld(V,N,U,C):
    K=np.round(np.c_[V,N*40,C],3); _,a,b=np.unique(K,axis=0,return_index=True,return_inverse=True); return V[a],N[a],U[a],C[a],b.reshape(-1,3)
if __name__=='__main__':
    ps=[]; view=[]
    for n,g,w,d,b in (('WizWorld',word('WIZWORLD','_tools/web/page/Cinzel.ttf'),58,3.0,.12),('KananWord',svg('kanan-wordmark.svg'),46,3.4,.24),('KananMark',svg('kanan-mark.svg'),24,2.4,.07)):
        V,N,U,e=solid(g,w,d,b); view.append((n,V,N)); C=np.c_[np.ones(len(V)),np.where(e,.35,.0),np.zeros(len(V)),np.full(len(V),.5)].astype(np.float32); V,N,U,C,F=weld(V,N,U,C); print(n,len(V),'points',len(F),'triangles',V.min(0).round(2),V.max(0).round(2)); ps.append(amesh.Piece(n,V,{'Brass':F[:,[0,2,1]]},N=N,uv=U,C=C,rest=V))
    amesh.write(sys.argv[1] if len(sys.argv)>1 else R+'_tools/new/letters.amesh',ps)
    from PIL import Image,ImageDraw      # a quick look: from slightly below and the side, lit from the upper left
    s=4; im=Image.new('RGB',(1500*s,760*s),(120,140,165)); dr=ImageDraw.Draw(im); L=np.array([-.45,.6,-.66]); L/=np.linalg.norm(L); m=np.array([[.97,0,.24],[-.05,.98,.2],[-.235,-.206,.95]])
    for (n,V,N),cy in zip(view,(640,400,180)):
        q=V@m.T; T=q.reshape(-1,3,3); nn=(N.reshape(-1,3,3).mean(1))@m.T; o=np.argsort(-T[:,:,2].mean(1)); h=(L+np.array([0,0,-1]))/np.linalg.norm(L+np.array([0,0,-1])); sh=np.clip(nn@L,0,1)*.45+.28+np.clip(nn@h,0,1)**24*.4+.12*nn[:,1]
        for i in o:
            if nn[i,2]>0: continue
            c=int(np.clip(sh[i],0,1)*255); dr.polygon([((750+x*21)*s,(cy-y*21)*s) for x,y in T[i,:,:2]],fill=(int(c*.95),int(c*.98),c))
    im.resize((1500,760),Image.LANCZOS).save(R+'_tools/out/letters2.png')
