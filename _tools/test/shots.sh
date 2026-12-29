#!/bin/bash
# real game window at places (new Play session, Unity open): bash test/shots.sh PART OUT.jpg COLS WIDTH "x,y,z,yaw[,mouse y]" ...   (new Play session)
cd /mnt/c/Users/addu3/Desktop/wizworld/_tools; part=$1; out=$2; cols=$3; wide=$4; shift 4; wait=3; [ "$part" = 0 ] && wait=28; [ "$part" = 8 ] && wait=15
U(){ python.exe u.py --wait 20 "call|Academy.EditorTools.PlayTest.$1" 2>&1 | tr -d '\r'; }
python.exe u.py --wait 30 "stop" >/dev/null; python.exe u.py --wait 60 "play" | tail -1; sleep 5; U "At|$part" | tail -1; sleep $wait; rm -f out/new/w/*.png
s=""; t=0.2; for p in "$@"; do IFS=, read x y z a m <<<"$p"; s="$s$t tp $x,$y,$z,$a;$(python3 -c "print(round($t+.1,1))") yaw $a;"; [ -n "$m" ] && s="$s$(python3 -c "print(round($t+.2,1))") mouse 0,$m;$(python3 -c "print(round($t+.4,1))") mouse 0,0;"; t=$(python3 -c "print(round($t+2.6,1))"); done
U "Keys|${s}$t say end" | tail -1; s0=$(date +%s.%N); i=10; for p in "$@"; do sleep $(python3 -c "import time;print(max(0,$s0+2.0+2.6*($i-10)-time.time()))"); U "Shot|C:/Users/addu3/Desktop/wizworld/_tools/out/new/w/v$i.png" >/dev/null; i=$((i+1)); done; sleep 1.5
python.exe -I test/sheet.py $out $cols $wide $(ls out/new/w/v*.png) | tail -1
