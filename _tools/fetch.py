"""python fetch.py jobs.json  -> downloads [{url,dest,size?}] with resume, 5 at a time; prints a summary."""
import json,sys,os,time,urllib.request,urllib.parse,concurrent.futures as cf
UA={"User-Agent":"asset-lookup"}
def one(j):
    dest=j['dest']; os.makedirs(os.path.dirname(dest),exist_ok=True)
    if os.path.exists(dest) and (not j.get('size') or os.path.getsize(dest)==j['size']): return ('have',j,os.path.getsize(dest))
    tmp=dest+'.part'
    for k in range(6):
        try:
            have=os.path.getsize(tmp) if os.path.exists(tmp) else 0
            h=dict(UA)
            if have: h['Range']='bytes=%d-'%have
            r=urllib.request.urlopen(urllib.request.Request(j['url'],headers=h),timeout=60)
            mode='ab' if have and r.status==206 else 'wb'
            with open(tmp,mode) as f:
                while True:
                    b=r.read(1<<18)
                    if not b: break
                    f.write(b)
            sz=os.path.getsize(tmp)
            if j.get('size') and sz!=j['size']:
                if sz>j['size']: os.remove(tmp)
                raise IOError('size %d != %d'%(sz,j['size']))
            os.replace(tmp,dest); return ('ok',j,sz)
        except Exception as e:
            err=e; time.sleep(2+3*k)
    return ('FAIL %r'%err,j,0)
jobs=json.load(open(sys.argv[1],encoding='utf-8')); t=time.time(); tot=0; bad=0
with cf.ThreadPoolExecutor(5) as ex:
    for i,(s,j,n) in enumerate(ex.map(one,jobs)):
        tot+=n
        if s.startswith('FAIL'): bad+=1; print(s,j['url'],flush=True)
        elif n>2e7 or i%25==0: print('%4d/%d %s %.1fMB %s'%(i+1,len(jobs),s,n/1e6,os.path.basename(j['dest'])),flush=True)
print('DONE files',len(jobs),'bad',bad,'%.1f MB'%(tot/1e6),'%.0fs'%(time.time()-t))
