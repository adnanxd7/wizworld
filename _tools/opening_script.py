# the new opening, two people a take.  python opening_script.py [names]  records what is missing
import sys,os,wave,concurrent.futures as cf; import gvoice
V={"Pell":"Iapetus","Professor":"Charon","Student":"Puck"}
S="Perform this as a real film scene, not a reading. Relaxed, normal everyday talking speed, about 150 words a minute. Never rush. Let people think: small breaths, a short natural beat before an answer, some words soft, some stressed. Warm and human, no announcer tone. "
T={
"town1":("Early foggy morning in an old town, beside a waiting carriage. The Professor is old, warm and dry. The Student is sixteen, polite, excited and nervous.",[
 ("Professor","Easy with that wand. It isn't a stick."),("Student","Sorry, sir. It feels... I don't know. Like it was always mine."),("Professor","Does it? Hm. That took me about two years."),("Student","Is that good?"),("Professor","It's unusual. Let's leave it at that for now.")]),
"town2":("The same street. Pell comes running up, out of breath, and is relieved that he caught them.",[
 ("Pell","Wait! Wait... oh, thank goodness. Room for one more?"),("Professor","Pell! You look dreadful. What's happened?"),("Pell","Not here. Please. Can we just go?"),("Professor","Well, get in then. Before the fog changes its mind.")]),
"ride1":("Inside the gently rattling carriage, high above the clouds. Old friends.",[
 ("Pell","So this is the one who's starting late."),("Professor","Late, yes. Slow, no. You'd be surprised.")]),
"ride2":("Inside the carriage. Pell unfolds a newspaper. He is worried but keeps his voice down. The Professor teases him a little, until the last line.",[
 ("Pell","Here. This morning's Lantern. Look at that."),("Professor","Dragon over the North Pass. Oh, they see something every winter."),("Pell","Not like this. Three villages. Three. And do you know what the council said? A story for children."),("Professor","Hah. Well... and you? What do you say it is?"),("Pell","I think... it's looking for something."),("Professor","[quietly] Looking for what?")]),
"light":("At the carriage window. The Student sees a strange light, the Professor sees nothing. The first four lines are calm and curious. From 'oh no' on a dragon attacks: real fear, shouted over wind, but every word clear and not rushed.",[
 ("Student","Wait... Professor? What's that light?"),("Professor","Hm? What light?"),("Student","There. In the clouds. It's... it's moving."),("Professor","I don't see any... oh no. Get down. Get down, both of you!")]),
"attack":("A dragon attacks the flying carriage. Terror, wind, everyone shouts to be heard, voices shaking, but every word clear.",[
 ("Student","It's breathing fire!"),("Professor","Stay behind me! I'll hold it off!"),("Student","The shield, it's breaking!"),("Professor","I know! Hold on to something!"),("Student","Professor! Professor Varen!")]),
"pell":("A dragon tears the carriage in two and Pell is carried away with the front half. Shouted in panic, his voice getting further away.",[
 ("Pell","The front's coming loose! Varen! Varen!"),("Professor","Pell! No... Pell!")]),
"wake":("After the crash, on a cold hillside. Both are hurt and shaken, voices low and hoarse.",[
 ("Professor","Easy. Easy now. Don't sit up too fast."),("Student","We fell. We fell all that way... how are we alive?"),("Professor","I have no idea. Truly. Something caught us, and it wasn't me."),("Student","Where's Mr. Pell?"),("Professor","I didn't see him land. We'll find him. Come on, up you get.")]),
"glass":("Outside old ruins, in front of a black, glowing wall that looks like glass. The Student is curious, the Professor wary.",[
 ("Student","Is that... ice?"),("Professor","Ice melts. No, that's an enchantment. An old one, too. Stand behind me."),("Student","Can you break it?"),("Professor","Let's find out, shall we?")]),
"learn":("Just after breaking the wall with a hard spell. The Professor is out of breath and tired, but kind.",[
 ("Professor","Phew. I'm too old for this."),("Student","How did you do that? Could I learn it?"),("Professor","You'll have to. But a spell won't listen to you until you've earned it. These ruins ask questions, you see. Answer them, and they teach you."),("Student","And if I get one wrong?"),("Professor","Then you try again. That's rather the point of learning.")]),
"hidden":("Before a bare stone wall in the ruins. The Student sees a light on it, the Professor sees nothing at all.",[
 ("Student","There. It's that light again. On the wall."),("Professor","I see a wall. A perfectly ordinary wall."),("Student","No, there's something behind it. A hall, I think. It's all gold."),("Professor","Now wait a moment, don't touch any...")]),
"hall":("A blink later both stand inside a huge golden hall that nobody has seen for centuries. The Professor is stunned and whispers. The Student is amazed.",[
 ("Professor","What in Merlin's name..."),("Student","You really couldn't see it?"),("Professor","No. And I'll be honest with you, that worries me more than the dragon does.")]),
}
def rec(n):
    f='voice_new/%s.wav'%n; how,l=T[n]
    if os.path.exists(f): return n,'kept'
    for k in range(3):
        try: d=gvoice.talk(S+how,l,{p:V[p] for p in dict.fromkeys(q[0] for q in l)},f,temp=1.0); w=sum(len(q[1].split()) for q in l); return n,'%.1f s, %.0f words a minute'%(d,w/d*60)
        except (SystemExit,Exception) as e: err=str(e)[:160]
    return n,'FAILED '+err
if __name__=='__main__':
    with cf.ThreadPoolExecutor(6) as ex:
        for r in ex.map(rec,sys.argv[1:] or list(T)): print(*r,flush=True)
