"""record_all.py indian|neutral [id ...] : every spoken line of the game in one accent, each acted on its own -> voice_new/all/<id>.wav, existing ones are kept"""
import sys,os,glob,time,re,concurrent.futures as cf,gvoice
from story_lines import CH1
from accent_text import H
k=sys.argv[1]; ids=sys.argv[2:]; V='../WizWorld/Assets/Academy/Art/Voice/'; O='voice_new/all_%s/'%k; os.makedirs(O,exist_ok=True)
M=dict(l.split('|') for l in '''abandoned|quiet wonder, looking around
afraid|warm and encouraging
again|urgent but steady, breathing hard
behind|sharp, protective, low
brave|relieved, warm
bridge|thoughtful, a little sad
canthold|straining with all his strength, nearly shouting
cave|quiet amazement, half to himself
close|low and careful
cracking|shouting a warning over noise
d_afraid|gentle, slowly understanding something
d_crystals|hurried, explaining over noise
d_door|friendly teacher, a little playful
d_hall|quiet wonder
d_mother|whispering, moved
d_nomend|kind, amused
d_path|friendly, explaining
d_still|whispering, very tense
d_thanks|very soft, moved
d_three|urgent, excited
d_water|relieved wonder
door|kind teacher, curious
easy|gentle, calming someone who just woke up
footprints|low, suspicious
headdown|shouting in panic
holdon|shouting in panic
hurt|tired, worried, kind
inside|low, tense, trying to stay calm
journey|pleased, relaxed
lessons|dry humour, a bit out of breath
listen|fast, tense, holding fear back
mend|dry, tired smile
notthat|shouting quickly
promise|serious, kind
together|kind, practical
s_angry|whispering, realising it
s_aperis|sure of himself
s_arm|worried, breathless
s_behind|urgent, pointing at something
s_built|curious
s_can|nervous, talking himself into it
s_candles|uneasy
s_claws|disturbed, quiet
s_die|shaken, close to tears
s_dragon|scared, quiet
s_enormous|whispering, awed
s_fire|shouting in fear
s_gone|quiet, still scared
s_hall|amazed
s_holding|laughing with relief
s_human|scared, quiet
s_missed|frustrated, scared
s_professor|shouting in fear
s_scream|screaming while falling, terrified
s_see|dreamy, happy
s_thing|terrified
s_waking|whispering, frightened
s_what|worried, quiet
s_worked|surprised, happy
n_attack_1|shouting over wind, brave and afraid
n_attack_3|shouting over wind, afraid
n_hand|shouting while falling, desperate, reaching out
n_hall_0|completely stunned, barely a whisper at first
n_learn_0|out of breath, dry humour
n_light_3|calm, then suddenly terrified, shouting at the end
n_pell_1|shouting in shock and grief
p_n_pell_0|screaming in terror
p_n_ride1_0|friendly, a little teasing
p_n_ride2_0|worried, showing something
p_n_ride2_2|upset, insisting, voice low
p_n_ride2_4|afraid, almost whispering
p_n_town2_0|running, out of breath
p_n_town2_2|afraid, pleading quietly
s_n_attack_0|shouting in fear
s_n_attack_2|shouting in fear
s_n_attack_4|screaming while falling, terrified
s_n_wake_1|dazed, shaken
s_n_wake_3|suddenly worried'''.split('\n'))
W={'Student':('Puck','A nineteen year old student.'),'Pell':('Iapetus','A worried traveller of fifty.'),'Hall':('Despina','The voice of an ancient hall, neither young nor old, almost only breath.'),'Professor':('Charon','An experienced teacher of sixty with a warm voice.')}
NEW='''s_r_trapped|The little one! It's trapped!|shouting, worried for a small animal
n_r_push|Those stones are too heavy to mend or to open. They have to be pushed. Feel for the right moment.|hurried, teaching under pressure
s_r_free|Go on. You're free.|soft, relieved, to a young animal
s_r_what|What was that?|scared, listening
n_r_found|It has found us.|low, cold fear
n_r_breath|It's drawing breath! Answer it, and the shield is yours!|shouting over a roar, urgent
s_r_aegira|Aegira!|shouting a magic word with all his courage, said ay-JEE-ra
n_r_up|Up. Once more. You can do this.|firm, warm, out of breath
n_r_held|You held it. Alone.|quiet, proud, moved
s_r_hands|My hands are still shaking.|shaken, a small relieved laugh'''.split('\n')+CH1; M.update({l.split('|')[0]:l.split('|')[2] for l in NEW})
L=[(os.path.basename(f)[:-4],open(f).read().strip()) for f in sorted(glob.glob(V+'*.txt'))]+[('n_hand','Give me your hand!')]+[tuple(l.split('|')[:2]) for l in NEW]
def one(q):
    i,t=q; o=O+i+'.wav'
    if os.path.exists(o): return i,0
    v,who=W['Student' if i.startswith('s_') else 'Pell' if i.startswith('p_') else 'Hall' if i.startswith('o_') else 'Professor']; how='%s %s Real film acting, not reading aloud: natural everyday speech, easy pace, small breaths. This line: %s.'%(who,H[k],M.get(i,'natural, talking to someone beside him'))
    for n in range(4):
        try: return i,gvoice.make(re.sub(r' \(\d\)$','',t),v,how,o,model='gemini-2.5-pro-tts')
        except (SystemExit,Exception) as e: x=str(e)[:120]; time.sleep(4+6*n)
    return i,x
if __name__=='__main__':
    Q=[q for q in L if not ids or q[0] in ids]; t0=time.time()
    with cf.ThreadPoolExecutor(4) as ex: R=list(ex.map(one,Q))
    bad=[r for r in R if isinstance(r[1],str)]; print(len(R),'lines',round(time.time()-t0),'s, failed',bad)
