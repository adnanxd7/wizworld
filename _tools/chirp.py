# Google voices. The key is read from _tools/keys and never printed.
import os,sys,json,base64,urllib.request,urllib.error,glob,re
D=os.path.join(os.path.dirname(os.path.abspath(__file__)),'keys')
def key():
    for f in sorted(glob.glob(D+'/*')):
        t=open(f,encoding='utf-8-sig',errors='ignore').read().strip().strip('"\'')
        t=t.split('=',1)[1].strip().strip('"\'') if re.match(r'^\w+\s*=',t) else t
        if t: return t
    raise SystemExit('no key file with text in it')
def call(path,body=None):
    r=urllib.request.Request('https://texttospeech.googleapis.com/v1/'+path,data=None if body is None else json.dumps(body).encode(),headers={'X-Goog-Api-Key':key(),'Content-Type':'application/json'})
    try: return json.load(urllib.request.urlopen(r,timeout=40))
    except urllib.error.HTTPError as e:
        t=e.read().decode('utf8','ignore').replace(key(),'***')
        try: q=json.loads(t)['error']; print('refused:',e.code,q.get('status'),q.get('message','')[:300])
        except Exception: print('refused:',e.code)
        raise SystemExit(1)
def say(text,voice,out,lang='en-GB',**cfg):
    d=call('text:synthesize',{'input':{'markup' if '[' in text else 'text':text},'voice':{'languageCode':lang,'name':voice},'audioConfig':{'audioEncoding':'LINEAR16','sampleRateHertz':24000,**cfg}}); open(out,'wb').write(base64.b64decode(d['audioContent']))
if __name__=='__main__':
    k=key(); print('key found, %d characters, usual Google form: %s'%(len(k),k.startswith('AIza')))
    v=call('voices?languageCode=en-GB')['voices']; c=[x for x in v if 'Chirp3-HD' in x['name']]; print(len(v),'British voices,',len(c),'Chirp 3 HD'); print(' '.join(x['name'].split('-')[-1]+'/'+x['ssmlGender'][0] for x in c))
