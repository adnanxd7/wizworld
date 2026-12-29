import json,urllib.request,base64,sys,os,concurrent.futures as cf; import chirp,gvoice,opening_script as o; from voice_check import c
def hear(q):
    n,i=q; f='voice_new/lines/%s_%d.wav'%(n,i)
    b={"contents":[{"role":"user","parts":[{"inlineData":{"mimeType":"audio/wav","data":base64.b64encode(open(f,'rb').read()).decode()}},{"text":"Write down exactly the words you hear, including cut-off words at the start or end. Only the words. If there is no speech write NONE."}]}],"generationConfig":{"temperature":0}}
    for k in range(3):
        try: return q,json.load(urllib.request.urlopen(urllib.request.Request('https://aiplatform.googleapis.com/v1/projects/%s/locations/global/publishers/google/models/gemini-3.5-flash:generateContent'%gvoice.P,data=json.dumps(b).encode(),headers={'x-goog-api-key':chirp.key(),'Content-Type':'application/json'}),timeout=30))['candidates'][0]['content']['parts'][0]['text'].strip()
        except Exception as e: x='FAILED '+type(e).__name__
    return q,x
Q=[(n,i) for n in (sys.argv[1:] or o.T) for i in range(len(o.T[n][1]))]; ok=0
with cf.ThreadPoolExecutor(8) as ex:
    for (n,i),t in ex.map(hear,Q):
        if c(t)==c(o.T[n][1][i][1]): ok+=1
        else: print(n,i,'| wanted:',o.T[n][1][i][1],'| heard:',t)
print(ok,'of',len(Q),'exactly right')
