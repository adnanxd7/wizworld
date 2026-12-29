"""see2.py name "x,y,z,tx,ty,tz,fov;..." [cols] : pictures of chapter 2 in its own measures (0,0,0 is the foot of the stairs), without playing"""
import sys,subprocess
X,Y,Z=-1.06,-59.41,199.41; n,v=sys.argv[1:3]; c=sys.argv[3] if len(sys.argv)>3 else '2'; o=[]
for q in v.split(';'): a=[float(k) for k in q.split(',')]; o.append(','.join('%.2f'%k for k in (a[0]+X,a[1]+Y,a[2]+Z,a[3]+X,a[4]+Y,a[5]+Z,a[6] if len(a)>6 else 60)))
f='C:/Users/addu3/Desktop/wizworld/_tools/out/%s.jpg'%n
print(subprocess.run([sys.executable,'C:/Users/addu3/Desktop/wizworld/_tools/u.py','--wait','100','call|Academy.EditorTools.Chapter.See|%s|960|540|%s|12|%s'%(f,c,';'.join(o))],capture_output=True,text=True,encoding='utf8').stdout[:300])
