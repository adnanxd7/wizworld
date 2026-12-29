# acted voices from Google (key in _tools/keys, never printed): make(text, voice, how, out.wav)
import chirp,json,urllib.request,urllib.error,base64,wave
P='111794738807'
def make(text,voice,how,out,model='gemini-2.5-flash-tts'):
    b={"contents":[{"role":"user","parts":[{"text":how+' Speak only the line itself:\n"'+text+'"'}]}],"generationConfig":{"responseModalities":["AUDIO"],"speechConfig":{"languageCode":"en-GB","voiceConfig":{"prebuiltVoiceConfig":{"voiceName":voice}}}}}
    r=urllib.request.Request('https://aiplatform.googleapis.com/v1/projects/%s/locations/global/publishers/google/models/%s:generateContent'%(P,model),data=json.dumps(b).encode(),headers={'x-goog-api-key':chirp.key(),'Content-Type':'application/json'})
    try: d=json.load(urllib.request.urlopen(r,timeout=45))
    except urllib.error.HTTPError as e: raise SystemExit('refused %d %s'%(e.code,e.read().decode('utf8','ignore').replace(chirp.key(),'***')[:300]))
    a=base64.b64decode(d['candidates'][0]['content']['parts'][0]['inlineData']['data']); w=wave.open(out,'wb'); w.setnchannels(1); w.setsampwidth(2); w.setframerate(24000); w.writeframes(a); w.close(); return len(a)/48000
def talk(style,lines,voices,out,model='gemini-2.5-pro-tts',temp=1.2):
    """two people in one take: lines=[(name,text)], voices={name:voice}"""
    sp=[{"speaker":n,"voiceConfig":{"prebuiltVoiceConfig":{"voiceName":v}}} for n,v in voices.items()]
    b={"contents":[{"role":"user","parts":[{"text":style+"\n\n"+"\n".join("%s: %s"%l for l in lines)}]}],"generationConfig":{"temperature":temp,"responseModalities":["AUDIO"],"speechConfig":{"languageCode":"en-GB","multiSpeakerVoiceConfig":{"speakerVoiceConfigs":sp}}}}
    r=urllib.request.Request('https://aiplatform.googleapis.com/v1/projects/%s/locations/global/publishers/google/models/%s:generateContent'%(P,model),data=json.dumps(b).encode(),headers={'x-goog-api-key':chirp.key(),'Content-Type':'application/json'})
    try: d=json.load(urllib.request.urlopen(r,timeout=90))
    except urllib.error.HTTPError as e: raise SystemExit('refused %d %s'%(e.code,e.read().decode('utf8','ignore').replace(chirp.key(),'***')[:300]))
    a=base64.b64decode(d['candidates'][0]['content']['parts'][0]['inlineData']['data']); w=wave.open(out,'wb'); w.setnchannels(1); w.setsampwidth(2); w.setframerate(24000); w.writeframes(a); w.close(); return len(a)/48000
