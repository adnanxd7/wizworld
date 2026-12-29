import struct,sys
M='C:/Users/addu3/Desktop/wizworld/WizWorld/Assets/Academy/Art/Models/'
for i in sys.argv[1:]:
    b=open(M+i+'.amesh','rb').read(); o=4; out=[]
    def I():
        global o; v=struct.unpack_from('<i',b,o)[0]; o+=4; return v
    def S():
        global o; n=I(); s=b[o:o+n].decode(); o+=n; return s
    for _ in range(I()):
        n=S(); nv=I(); f=I(); v=struct.unpack_from('<%df'%(nv*3),b,o); o+=nv*(12+12*(f&1)+4*bool(f&2)+8*bool(f&4)+16*bool(f&8))
        for _ in range(I()): S(); k=I(); o+=k*4
        if '@' not in n: out.append(n.replace(i,'~')+' '+' '.join('%.2f..%.2f'%(min(v[c::3]),max(v[c::3])) for c in range(3)))
    print(i,'|',' ; '.join(out))
