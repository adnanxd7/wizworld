"""voice_new.py id id ... : records only these lines, the others stay as they are"""
import sys; ids=sys.argv[1:]; src=open('C:/Users/addu3/Desktop/wizworld/_tools/voice.py',encoding='utf8').read(); src=src[:src.index('    sheet=[x for')].replace("for id,words,ipa,sp in L+S:","for id,words,ipa,sp in [x for x in L+S if x[0] in ids]:"); exec(src)
