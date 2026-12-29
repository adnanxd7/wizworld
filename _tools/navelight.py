"""Changes how much daylight the baked shade of the room behind the door lets in (no Blender needed): old and new are 'floor,share'."""
import sys; sys.path.insert(0,'C:/Users/addu3/Desktop/wizworld/_tools')
from rdmesh import read
import amesh,numpy as np
F='C:/Users/addu3/Desktop/wizworld/WizWorld/Assets/Academy/Art/Models/nave.amesh'; o=[float(v) for v in sys.argv[1].split(',')]; n=[float(v) for v in sys.argv[2].split(',')]; out=[]
for k,(V,N,C,uv,T,r) in read(F,True).items():
    if k!='shade': z=np.maximum(r[:,2]-1.0,0); h=np.abs(r[:,1]-2.6); d=1/(1+(z/3.4)**2+(h/9)**2); C=C.astype(np.float32)/255; C=C.copy(); C[:,0]=np.clip(C[:,0]/(o[0]+o[1]*d)*(n[0]+n[1]*d),0,1)
    out.append(amesh.Piece(k,V,T,N=N,C=C,uv=uv,rest=r))
amesh.write(F,out); print('written',len(out))
