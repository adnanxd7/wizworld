#!/bin/bash
# real game window at moments of a part, while nobody touches anything (Unity open): bash test/moments.sh PART|start OUT.jpg COLS WIDTH second second ...   (single pictures: out/new/w/v10.png, v11.png ...)
cd /mnt/c/Users/addu3/Desktop/wizworld/_tools; part=$1; out=$2; cols=$3; wide=$4; shift 4; U(){ python.exe u.py --wait 20 "call|Academy.EditorTools.PlayTest.$1" 2>&1 | tr -d '\r'; }
python.exe u.py --wait 30 "stop" >/dev/null; sleep 1; python.exe u.py --wait 60 "play" | tail -1; mkdir -p out/new/w; rm -f out/new/w/*.png; [ "$part" = start ] || { sleep 5; U "At|$part" | tail -1; }; s=$(date +%s.%N); i=10
for t in "$@"; do sleep $(python3 -c "import time;print(max(0,$s+$t-time.time()))"); U "Shot|C:/Users/addu3/Desktop/wizworld/_tools/out/new/w/v$i.png" >/dev/null; i=$((i+1)); done; sleep 1.5
python.exe -I test/sheet.py $out $cols $wide $(ls out/new/w/v*.png) | tail -1
