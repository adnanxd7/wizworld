"""voice_hear.py accent [ids] : writes down what is heard and lists the lines whose words differ"""
import sys,re,json,base64,urllib.request,concurrent.futures as cf,inspect
src=open('voice_lines_check.py').read(); i=src.index('def hear'); j=src.index('Q=['); hd=src[:i]; body=src[i:j].replace("n,i=q; f='voice_new/lines/%s_%d.wav'%(n,i)","f=O+q[0]+'.wav'"); a=sys.argv; sys.argv=[a[0]]+a[1:]
import record_all as r; O=r.O; exec(hd); exec(body)
Q=[q for q in r.L if not a[2:] or q[0] in a[2:]]; bad=[]
with cf.ThreadPoolExecutor(8) as ex:
    for q,t in ex.map(hear,Q):
        if c(t)!=c(q[1]): bad.append((q[0],q[1],t.strip()))
print(len(Q)-len(bad),'of',len(Q),'right'); [print(x[0],'|',x[1],'|',x[2][:200]) for x in bad]
