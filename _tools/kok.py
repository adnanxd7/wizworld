"""kok.py : the Kokoro voice model, run by the onnxruntime.dll that Windows itself ships. speak(ipa, voice, speed) -> samples at 24 kHz"""
import ctypes as C, numpy as np, os
H='C:/Users/addu3/Desktop/wizworld/_downloads/kokoro/'
V={k:v for k,v in zip(';:,.!?',range(1,7))}; V.update({'—':9,'…':10,' ':16,'A':24,'I':25,'O':31,'Q':33,'S':35,'T':36,'W':39,'Y':41,'ᵊ':42,'a':43,'b':44,'d':46,'e':47,'f':48,'h':50,'i':51,'j':52,'k':53,'l':54,'m':55,'n':56,'o':57,'p':58,'r':60,'s':61,'t':62,'u':63,'v':64,'w':65,'z':68,'ɑ':69,'ɐ':70,'ɒ':71,'æ':72,'ɔ':76,'ð':81,'ʤ':82,'ə':83,'ɚ':85,'ɛ':86,'ɜ':87,'ɡ':92,'ɪ':102,'ŋ':112,'θ':119,'ɹ':123,'ɾ':125,'ʃ':131,'ʧ':133,'ʊ':135,'ʌ':138,'ʒ':147,'ʔ':148,'ˈ':156,'ˌ':157,'ː':158,'ᵻ':177,'“':14,'”':15})
L=C.WinDLL('C:/Windows/System32/onnxruntime.dll')
class Base(C.Structure): _fields_=[('GetApi',C.CFUNCTYPE(C.c_void_p,C.c_uint32)),('Ver',C.CFUNCTYPE(C.c_char_p))]
L.OrtGetApiBase.restype=C.POINTER(Base); b=L.OrtGetApiBase().contents; tab=C.cast(b.GetApi(17),C.POINTER(C.c_void_p)); P=C.c_void_p
def fn(i,*t,res=P): return C.CFUNCTYPE(res,*t)(tab[i])
msg=fn(2,P,res=C.c_char_p)
def ok(s):
    if s: raise RuntimeError(msg(s).decode())
env,so,ses,mi=P(),P(),P(),P(); R=C.byref
ok(fn(3,C.c_int,C.c_char_p,P)(3,b'k',R(env))); ok(fn(10,P)(R(so))); ok(fn(24,P,C.c_int)(so,4)); ok(fn(69,C.c_int,C.c_int,P)(0,0,R(mi)))
def load():
    if not ses: ok(fn(7,P,C.c_wchar_p,P,P)(env,H+'kokoro-v1.0.onnx',so,R(ses)))
def ten(a,t):
    v=P(); d=(C.c_int64*a.ndim)(*a.shape); ok(fn(49,P,P,C.c_size_t,P,C.c_size_t,C.c_int,P)(mi,a.ctypes.data,a.nbytes,d,a.ndim,t,R(v))); return v
voices=np.load(H+'voices-v1.0.bin')
def names():
    load(); al=P(); ok(fn(78,P)(R(al))); n=C.c_size_t(); ok(fn(30,P,P)(ses,R(n))); o=[]
    for i in range(n.value): s=C.c_char_p(); ok(fn(36,P,C.c_size_t,P,P)(ses,i,al,R(s))); o.append(s.value)
    return o
def speak(ipa,voice='bm_george',speed=1.0):
    load(); bad=[c for c in ipa if c not in V]; assert not bad,bad
    ids=[V[c] for c in ipa]; st=voices[voice] if isinstance(voice,str) else sum(voices[k]*w for k,w in voice.items())
    a=np.array([[0]+ids+[0]],np.int64); s=np.ascontiguousarray(st[len(ids)].reshape(1,256),np.float32); q=np.array([speed],np.float32); nm=names()
    vals=[ten(a,7),ten(s,1),ten(q,1)]; I=(C.c_char_p*3)(*nm); O=(C.c_char_p*1)(outn()); out=(P*1)()
    ok(fn(9,P,P,P,P,C.c_size_t,P,C.c_size_t,P)(ses,None,I,(P*3)(*vals),3,O,1,out)); ti=P(); ok(fn(65,P,P)(out[0],R(ti))); n=C.c_size_t(); ok(fn(64,P,P)(ti,R(n))); d=P(); ok(fn(51,P,P)(out[0],R(d)))
    return np.ctypeslib.as_array(C.cast(d,C.POINTER(C.c_float)),(n.value,)).copy()
def outn():
    al=P(); ok(fn(78,P)(R(al))); s=C.c_char_p(); ok(fn(37,P,C.c_size_t,P,P)(ses,0,al,R(s))); return s.value
if __name__=='__main__':
    import time,scipy.io.wavfile as w
    print(b.Ver(),[v for v in voices.files if v[1]=='m' and v[0] in 'ab']); print(names(),outn()); t=time.time()
    a=speak('stˈA ɪnsˈId. sˈʌmθɪŋ ɪz fˈɒlQɪŋ ˌʌs.'); print(len(a)/24000,'s made in',time.time()-t,'peak',abs(a).max()); w.write('C:/Users/addu3/Desktop/wizworld/_tools/out/v0.wav',24000,(np.clip(a,-1,1)*32767).astype(np.int16))
