#!/bin/bash
# real game window while real keys are pressed (new Play session, Unity open): bash test/look.sh PART WAIT "0.2 tp x,y,z,yaw;19 tap E" OUT.jpg COLS WIDTH second second ...
cd /mnt/c/Users/addu3/Desktop/wizworld/_tools; part=$1; w=$2; keys=$3; out=$4; cols=$5; wide=$6; shift 6; U(){ python.exe u.py --wait 20 "call|Academy.EditorTools.PlayTest.$1" 2>&1 | tr -d '\r'; }
python.exe u.py --wait 30 "stop" >/dev/null; sleep .5; python.exe u.py --wait 60 "play" | tail -1; sleep 5; U "At|$part" | tail -1; sleep $w; rm -f out/new/w/*.png; U "Keys|$keys" | tail -1; s=$(date +%s.%N); i=10
for t in "$@"; do sleep $(python3 -c "import time;print(max(0,$s+$t-time.time()))"); U "Shot|C:/Users/addu3/Desktop/wizworld/_tools/out/new/w/v$i.png" >/dev/null; i=$((i+1)); done; sleep 1.5; python.exe -I test/sheet.py $out $cols $wide $(ls out/new/w/v*.png) | tail -1
