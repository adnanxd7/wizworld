# writes down what is said in each take, with times: voice_new/NAME.json
import json,urllib.request,urllib.error,base64,re,sys,concurrent.futures as cf; import chirp,gvoice,opening_script as o
def hear(n):
    a=base64.b64encode(open('voice_new/%s.wav'%n,'rb').read()).decode()
    b={"contents":[{"role":"user","parts":[{"inlineData":{"mimeType":"audio/wav","data":a}},{"text":"Transcribe this dialogue exactly as spoken, one entry per speaker turn. JSON array of {speaker, text, start, end}, times in seconds with two decimals. Speakers are among: "+", ".join(dict.fromkeys(q[0] for q in o.T[n][1]))+". Write down any extra or missing words exactly as heard."}]}],"generationConfig":{"temperature":0,"responseMimeType":"application/json"}}
    e=''
    for m in ('gemini-3.5-flash','gemini-3.1-flash-lite'):
        try:
            d=json.load(urllib.request.urlopen(urllib.request.Request('https://aiplatform.googleapis.com/v1/projects/%s/locations/global/publishers/google/models/%s:generateContent'%(gvoice.P,m),data=json.dumps(b).encode(),headers={'x-goog-api-key':chirp.key(),'Content-Type':'application/json'}),timeout=50)); r=json.loads(d['candidates'][0]['content']['parts'][0]['text']); json.dump(r,open('voice_new/%s.json'%n,'w'),indent=1); return n,r
        except urllib.error.HTTPError as x: e=x.read().decode('utf8','ignore').replace(chirp.key(),'***')[:200]
        except Exception as x: e=str(x)[:120]
    return n,e
c=lambda s: re.sub(r"[^a-z' ]","",re.sub(r'\[.*?\]','',s.lower().replace('’',"'"))).split()
if __name__=='__main__':
    with cf.ThreadPoolExecutor(6) as ex:
        for n,r in ex.map(hear,sys.argv[1:] or list(o.T)):
            if isinstance(r,str): print(n,'FAILED',r); continue
            L=o.T[n][1]; bad=[(i,' '.join(c(h['text']))) for i,(l,h) in enumerate(zip(L,r)) if c(l[1])!=c(h['text']) or l[0]!=h['speaker']]
            print(n,len(r),'of',len(L),'turns','all as written' if not bad and len(r)==len(L) else bad, [ (q['start'],q['end']) for q in r])
