"""voice.py [voice] : the professor's lines, spoken by Kokoro -> Art/Voice/<id>.wav, lip shapes by rhubarb, and one sheet of all lines to listen to"""
import sys,os,numpy as np,scipy.io.wavfile as w; from scipy.signal import butter,sosfiltfilt
sys.path.insert(0,'C:/Users/addu3/Desktop/wizworld/_tools'); import kok
R='C:/Users/addu3/Desktop/wizworld/'; O=R+'WizWorld/Assets/Academy/Art/Voice/'; os.makedirs(O,exist_ok=True)
L=[('journey','Our journey is almost complete. Beyond those peaks lies the academy.','ˌWə ʤˈɜːni ɪz ˈɔːlmQst kəmplˈiːt. bɪjˈɒnd ðQz pˈiːks lˈIz ði əkˈadəmi.',.95),
('inside','Stay inside. Something is following us.','stˈA ɪnsˈId. sˈʌmθɪŋ ɪz fˈɒlQɪŋ ˌʌs.',1.02),
('holdon','Hold on!','hˈQld ˈɒn!',1.0),
('cave',"This isn't an ordinary cave. These structures are older than the academy itself.",'ðɪs ˈɪzᵊnt ɐn ˈɔːdᵊnɹi kˈAv. ðiːz stɹˈʌkʧəz ɑː ˈQldə ðan ði əkˈadəmi ɪtsˈɛlf.',.95),
('lessons',"Well, this is inconvenient. Let's see whether you remember your restoration lessons.",'wˈɛl, ðɪs ɪz ˌɪnkənvˈiːniənt. lˈɛts sˈiː wˈɛðə ju ɹɪmˈɛmbə jɔː ɹˌɛstəɹˈAʃən lˈɛsᵊnz.',.97),
('abandoned','This place was abandoned centuries ago.','ðɪs plˈAs wɒz əbˈandənd sˈɛnʧəɹiz əɡˈQ.',.93),
('footprints','But these footprints are fresh. Someone, or something, has been here.','bʌt ðiːz fˈʊtpɹɪnts ɑː fɹˈɛʃ. sˈʌmwʌn, ɔː sˈʌmθɪŋ, haz bɪn hˈɪə.',.92),
('bridge','There was a bridge here once. The stones still remember it.','ðɛː wɒz ɐ bɹˈɪʤ hɪə wˈʌns. ðə stˈQnz stˈɪl ɹɪmˈɛmbəɹ ɪt.',.92),
('door',"You've learnt the spell. Now let's see whether you understand when to use it.",'juːv lˈɜːnt ðə spˈɛl. nˌW lˈɛts sˈiː wˈɛðə ju ˌʌndəstˈand wˌɛn tə jˈuːz ɪt.',.97),
('why_a','"Ruins" means more than one, so "was" cannot follow it. Look for "were".','“ɹˈuːɪnz” mˈiːnz mˈɔː ðan wˈʌn, sQ “wˈɒz” kˈanɒt fˈɒlQ ɪt. lˈʊk fɔː “wˈɜː”.',.95),
('why_c','"Is" goes with one thing, and with now. The ruins are many, and it happened long ago: "were".','“ˈɪz” ɡˈQz wɪð wˈʌn θˈɪŋ, and wɪð nˈW. ðə ɹˈuːɪnz ɑː mˈɛni, and ɪt hˈapənd lˈɒŋ əɡˈQ: “wˈɜː”.',.97),
('behind','Stay behind me.','stˈA bɪhˈInd mˌiː.',1.02),
('listen',"Listen carefully. Don't panic. Remember what you learnt.",'lˈɪsᵊn kˈɛːfəli. dˈQnt pˈanɪk. ɹɪmˈɛmbə wɒt ju lˈɜːnt.',.97),
('welldone','Well done.','wˌɛl dˈʌn.',.92)]
# the student: a young voice, clearly lighter than the professor's
S=[('s_see',"I've read about it all my life. I never thought I'd see it.",'Iv ɹˈɛd əbˌWt ɪt ˈɔːl mI lˈIf. I nˈɛvə θˈɔːt Id sˈiː ɪt.',.97),
('s_what','What is it?','wˈɒt ˈɪz ɪt?',1.0),('s_professor','Professor!','pɹəfˈɛsə!',1.0),
('s_where','Professor? Where are you?','pɹəfˈɛsə? wˌɛːɹ ˈɑː juː?',.92),
('s_wheel',"The wheel is split and the sails are torn. It won't fly again.",'ðə wˈiːl ɪz splˈɪt and ðə sˈAlz ɑː tˈɔːn. ɪt wˈQnt flˈI əɡˈɛn.',.95),
('s_claws','Deep claw marks run along its side.','dˈiːp klˈɔː mˌɑːks ɹˈʌn əlˈɒŋ ɪts sˈId.',.93),
('s_built','Older than the academy? Then who built them?','ˈQldə ðan ði əkˈadəmi? ðˌɛn hˌuː bˈɪlt ðˌɛm?',.97),
('s_remember','I remember. Restora.','I ɹɪmˈɛmbə. ɹɛstˈɔːɹə.',.93),
('s_candles','Then who lit the candles?','ðˌɛn hˌuː lˈɪt ðə kˈandᵊlz?',.95),
('s_human',"Those aren't human.",'ðˈQz ˈɑːnt hjˈuːmən.',.92),
('s_remind',"Then let's remind them.",'ðˌɛn lˈɛts ɹɪmˈInd ðˌɛm.',.95),
('s_try','I see. Let me try again.','I sˈiː. lˈɛt mˌiː tɹˈI əɡˈɛn.',.97),
('s_were','The ruins were abandoned.','ðə ɹˈuːɪnz wɜː əbˈandənd.',.93),
('s_thing','What is that thing?','wˌɒt ɪz ðˈat θˌɪŋ?',.98),
('s_can','I can do this.','I kˈan dˈuː ðɪs.',.95),('s_gone','Is it gone?','ɪz ɪt ɡˈɒn?',.92)]
# the talk after the crash, and what they say about the things that happen; parts are ipa@speed@pause
L+=[('easy',"Easy now. Breathe. You're safe.",'ˈiːzi nˌW.@.86@.35|bɹˈiːð.@.85@.55|jɔː sˈAf.@.86',1),
('hurt','So did I, for a moment. Are you hurt?','sˌQ dɪd ˈI, fəɹə mˈQmənt.@.9@.45|ɑː juː hˈɜːt?@.9',1),
('mend','It will mend. Old bones are stubborn.','ɪt wɪl mˈɛnd.@.9@.35|ˈQld bˈQnz ɑː stˈʌbən.@.9',1),
('promise',"Not down here. I won't let anything happen to you. I promise.",'nˈɒt dˌWn hˈɪə.@.88@.45|I wˈQnt lɛt ˈɛniθˌɪŋ hˈapən tə juː.@.9@.35|I pɹˈɒmɪs.@.86',1),
('together',"Good. Find your lantern, and we'll look for a way out together.",'ɡˈʊd.@.88@.4|fˈInd jɔː lˈantən, and wiːl lˈʊk fɔːɹ ə wˈA ˈWt təɡˈɛðə.@.93',1),
('afraid',"Your hands remember, even when you're afraid. Come.",'jɔː hˈandz ɹɪmˈɛmbə, ˈiːvᵊn wˌɛn jɔːɹ əfɹˈAd.@.9@.5|kˈʌm.@.9',1),
('close',"Stay close to me, and don't look down.",'stˈA klˈQs tə mˌiː, and dˈQnt lˈʊk dˈWn.@.93',1),
('brave','For now. You were very brave.','fə nˈW.@.86@.5|juː wɜː vˈɛɹi bɹˈAv.@.88',1)]
S+=[('s_die','Professor? I... I thought we were going to die.','pɹəfˈɛsə?@.92@.4|ˈI… I θˈɔːt wiː wɜː ɡˌQɪŋ tə dˈI.@.94',1),
('s_arm',"No. I don't think so. But your arm...",'nˈQ.@.95@.25|I dˈQnt θˈɪŋk sˌQ.@.97@.4|bʌt jɔːɹ ˈɑːm…@.88',1),
('s_dragon','That dragon. Is it still out there?','ðat dɹˈaɡən…@.9@.35|ɪz ɪt stˈɪl ˈWt ðˌɛː?@.94',1),
('s_okay',"All right. I'm all right.",'ˌɔːl ɹˈIt.@.88@.4|Im ˌɔːl ɹˈIt.@.92',1),
('s_worked',"I can't believe that worked.",'I kˈɑːnt bɪlˈiːv ðat wˈɜːkt.@1',1),
('s_holding',"It's holding. It's really holding!",'ɪts hˈQldɪŋ.@.95@.3|ɪts ɹˈɪəli hˈQldɪŋ!@1',1)]
S=[x for x in S if x[0]!='s_where']
TALK='journey s_see inside s_what s_fire headdown holdon s_professor easy s_die hurt s_arm mend s_dragon promise s_okay together s_wheel s_claws cave s_built lessons s_remember s_worked afraid abandoned s_candles footprints s_human bridge s_remind door why_a s_try s_were s_holding close behind s_thing listen s_can welldone s_gone brave'.split()
OLD={'bm_george':.5,'bm_lewis':.5}; YOUNG={'bm_fable':.6,'af_heart':.4}
def mk(ipa,v,sp,sr=24000):
    if '@' not in ipa:
        import re; ipa='|'.join(f'{x}@{sp*(.97 if i%2 else 1):.3f}@.36' for i,x in enumerate(re.split(r'(?<=[.?!]) ',ipa)))
    o=[]; q=ipa.split('|')
    for n,x in enumerate(q):
        b=x.split('@'); a=kok.speak(b[0],v,float(b[1])); i=np.flatnonzero(abs(a)>.01); a=a[max(0,i[0]-500):i[-1]+1500].copy(); a[-800:]*=np.linspace(1,0,800); o.append(a)
        if n<len(q)-1: o.append(np.zeros(int(sr*max(0,float(b[2])-.05))))
    return np.concatenate(o)
L+=[('headdown','Keep your head down!','kˈiːp jɔː hˈɛd dˈWn!@1.08',1)]
S+=[('s_fire',"It's breathing fire!",'ɪts bɹˈiːðɪŋ fˈIə!@1.08',1)]
# when the cast at the broken seal fails, and when the shield gives way
L+=[('cracking','The shield is cracking! Aim at the seal!','ðə ʃˈiːld ɪz kɹˈakɪŋ!@1.08@.15|ˈAm at ðə sˈiːl!@1.05',1),
('notthat','Not that one. Use Restora!','nˈɒt ðˈat wˌʌn.@1.04@.15|jˈuːz ɹɛstˈɔːɹə!@1.0',1),
('canthold',"I can't hold it!",'I kˈɑːnt hˈQld ɪt!@1.08',1),
('again','Up. Once more. The seal in the floor.','ˈʌp.@.98@.25|wˈʌns mˈɔː.@.96@.3|ðə sˈiːl ɪn ðə flˈɔː.@.95',1)]
S+=[('s_missed','I missed!','I mˈɪst!@1.05',1)]
# chapter 2: the sunken hall and the deep cavern
L+=[('d_water','The water has gone down. The seal is holding it back.','ðə wˈɔːtə haz ɡɒn dˈWn.@.92@.4|ðə sˈiːl ɪz hˈQldɪŋ ɪt bˈak.@.92',1),
('d_hall','The builders called it the Sunken Hall. I thought it was only a story.','ðə bˈɪldəz kˈɔːld ɪt ðə sˈʌŋkən hˈɔːl.@.92@.45|I θˈɔːt ɪt wɒz ˈQnli ə stˈɔːɹi.@.9',1),
('d_path','The path is broken. But the stones carry an inscription. Finish it, and they may remember.','ðə pˈɑːθ ɪz bɹˈQkən.@.93@.4|bʌt ðə stˈQnz kˈaɹi ən ɪnskɹˈɪpʃən.@.94@.4|fˈɪnɪʃ ɪt, and ðA mˈA ɹɪmˈɛmbə.@.91',1),
('d_whywill','After "if", we speak of the future in the present tense. So there is no "will" here.','ˈɑːftəɹ “ˈɪf”, wiː spˈiːk əv ðə fjˈuːʧəɹ ɪn ðə pɹˈɛzᵊnt tˈɛns.@.94@.35|sˌQ ðɛːɹ ɪz nˈQ “wˈɪl” hˌɪə.@.94',1),
('d_whys','The light is one thing, so its verb needs an "s".','ðə lˈIt ɪz wˈʌn θˈɪŋ, sˌQ ɪts vˈɜːb nˈiːdz ən “ˈɛs”.@.94',1),
('d_afraid',"Perhaps it wasn't attacking. Perhaps it was afraid.",'pəhˈaps ɪt wˈɒzᵊnt ətˈakɪŋ.@.91@.5|pəhˈaps ɪt wɒz əfɹˈAd.@.88',1),
('d_door',"This door isn't broken, so Restora won't help you. Which spell will?",'ðɪs dˈɔːɹ ˈɪzᵊnt bɹˈQkən, sˌQ ɹɛstˈɔːɹə wˈQnt hˈɛlp juː.@.95@.4|wˌɪʧ spˈɛl wˈɪl?@.95',1),
('d_nomend','There is nothing to mend here. It only needs to open.','ðɛːɹ ɪz nˈʌθɪŋ tə mˈɛnd hˌɪə.@.95@.35|ɪt ˈQnli nˈiːdz tʊ ˈQpən.@.93',1),
('d_mother',"Its mother. The ward has kept her alive all this time, and now it's broken.",'ɪts mˈʌðə.@.88@.55|ðə wˈɔːd haz kˈɛpt hɜːɹ əlˈIv ˈɔːl ðˌɪs tˈIm, and nˈW ɪts bɹˈQkən.@.91',1),
('d_crystals','The ward drinks its light from the crystals. Wake all three, and then mend the seal.','ðə wˈɔːd dɹˈɪŋks ɪts lˈIt fɹɒm ðə kɹˈɪstᵊlz.@.95@.35|wˈAk ˈɔːl θɹˈiː, and ðˈɛn mˈɛnd ðə sˈiːl.@.95',1),
('d_three',"That's all of them. Now the seal!",'ðats ˈɔːl əv ðˌɛm.@1.0@.25|nˈW ðə sˈiːl!@1.02',1),
('d_still',"Don't move. Let her look at you.",'dˈQnt mˈuːv.@.88@.5|lˈɛt hɜː lˈʊk at jˌuː.@.88',1),
('d_thanks',"No. She's thanking you.",'nˈQ.@.86@.5|ʃiːz θˈaŋkɪŋ jˈuː.@.87',1)]
S+=[('s_hall',"There's a whole hall down here.",'ðɛːz ə hˈQl hˈɔːl dˌWn hˈɪə.@.95',1),
('s_fails','If the light fails, the guardian cannot rest.','ɪf ðə lˈIt fˈAlz,@.92@.15|ðə ɡˈɑːdiən kˈanɒt ɹˈɛst.@.92',1),
('s_guardian','The guardian? Is that what attacked us?','ðə ɡˈɑːdiən?@.94@.35|ɪz ðˈat wɒt ətˈakt ˌʌs?@.96',1),
('s_aperis',"It's closed, not broken. Aperis.",'ɪts klˈQzd, nˌɒt bɹˈQkən.@.95@.4|ˈapəɹɪs.@.92',1),
('s_behind',"It isn't attacking. Look behind it.",'ɪt ˈɪzᵊnt ətˈakɪŋ.@.95@.45|lˈʊk bɪhˈInd ɪt.@.92',1),
('s_enormous',"She's enormous.",'ʃiːz ɪnˈɔːməs.@.88',1),('s_mendit','Then we can mend it.','ðˌɛn wiː kan mˈɛnd ɪt.@.94',1),
('s_waking',"Professor... she's waking up.",'pɹəfˈɛsə…@.92@.35|ʃiːz wˈAkɪŋ ˈʌp.@.92',1),('s_angry',"She isn't angry.",'ʃiː ˈɪzᵊnt ˈaŋɡɹi.@.9',1),
('s_picture','The horned creature again. But here it stands in a gateway, like a guard.','ðə hˈɔːnd kɹˈiːʧəɹ əɡˈɛn.@.95@.35|bʌt hˈɪə ɪt stˈandz ɪn ə ɡˈAtwA, lˌIk ə ɡˈɑːd.@.95',1),
('s_raised','They raised a bridge with their wands. They knew Restora.','ðA ɹˈAzd ə bɹˈɪʤ wɪð ðɛː wˈɒndz.@.95@.35|ðA njˈuː ɹɛstˈɔːɹə.@.93',1),
('s_wheelst','A wheel of stones. It looks just like the seal in the hall above.','ə wˈiːl əv stˈQnz.@.93@.35|ɪt lˈʊks ʤˈʌst lˌIk ðə sˈiːl ɪn ðə hˈɔːl əbˈʌv.@.95',1),
('s_read',"I can't read any of it. I wish I could.",'I kˈɑːnt ɹˈiːd ˈɛni əv ɪt.@.95@.35|I wˈɪʃ I kˈʊd.@.92',1)]
if __name__=='__main__':
    v='bm_george'; made={}; sr=24000
    for id,words,ipa,sp in L+S:
        a=mk(ipa,YOUNG if id[:2]=='s_' else OLD,sp); a=sosfiltfilt(butter(2,70,'hp',fs=sr,output='sos'),a); e=np.abs(a)>.012; i=np.flatnonzero(e); a=a[max(0,i[0]-900):i[-1]+2600]
        f=int(sr*.03); a[-f*2:]*=np.linspace(1,0,f*2); a[:240]*=np.linspace(0,1,240); g=a[np.convolve(a*a,np.ones(1200)/1200,'same')>1e-4]; a*=10**(-19/20)/np.sqrt((g*g).mean()); k=.85; a=np.where(abs(a)>.6,np.sign(a)*(.6+(k-.6)*np.tanh((abs(a)-.6)/(k-.6))),a)
        w.write(O+id+'.wav',sr,(a*32767).astype(np.int16)); open(O+id+'.txt','w').write(words); print(f'{id:11} {len(a)/sr:.2f}s peak {abs(a).max():.2f}'); made[id]=a
    sheet=[x for i in TALK for x in (made[i],np.zeros(int(sr*.5)))]
    w.write(R+'conversation.wav',sr,(np.concatenate(sheet)*32767).astype(np.int16)); print(sum(map(len,sheet))/sr,'s in all')
