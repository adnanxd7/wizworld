# the same few lines in two accents, for the choice
import sys,gvoice
L=[("Pell","Look at this. They saw a dragon near the pass again."),("Professor","People see a dragon every winter, Pell. It's usually a cloud."),("Pell","Not this time. Three villages are gone. Three!"),("Student","Wait... Professor? What is that light?"),("Professor","I don't see any... oh no. Get down. Both of you, get down!")]
H={"indian":"Natural, educated Indian English accent, as spoken in Delhi or Mumbai today. Nobody exaggerates the accent.","neutral":"Neutral, modern international English with a light American colour, easy to understand. Nobody sounds British or theatrical."}
k=sys.argv[1]; two=[l for l in L if l[0]!="Student"]
S="Three people talk quietly in a carriage. "+H[k]+" They talk like real people in a film: relaxed, overlapping slightly in rhythm, small pauses, never reading aloud. Pell is worried; the professor is amused at first. %s Speak at an easy everyday pace."
V={"Professor":"Charon","Pell":"Iapetus"}; O="voice_new/accent/"
print(k,gvoice.talk(S%"",L[:3],V,O+k+"_1.wav"),gvoice.make(L[3][1],"Puck","A nineteen year old student, curious and a little uneasy, looking out of a window. "+H[k],O+k+"_2.wav",model='gemini-2.5-pro-tts'),gvoice.make(L[4][1],"Charon","An experienced teacher, calm at first, then he suddenly sees the danger and his voice breaks into fear. "+H[k],O+k+"_3.wav",model='gemini-2.5-pro-tts'))
import numpy as np,scipy.io.wavfile as w
p=[np.zeros(4000)]
for i in "123":
    sr,a=w.read(O+k+"_"+i+".wav"); a=a/32768; g=a[abs(a)>.01]; p+=[a*.1/np.sqrt((g*g).mean()),np.zeros(int(sr*.45))]
w.write(O+k+".wav",sr,(np.clip(np.concatenate(p),-.98,.98)*32767).astype(np.int16)); print(k,"ok")
