#!/bin/bash
# waits until nobody plays (graphics card quiet for 1 minute), rebuilds the level in the editor, takes pictures, then builds the browser version
cd /c/Users/addu3/Desktop/wizworld/_tools; q=0
for i in $(seq 1 1000); do u=$(nvidia-smi --query-gpu=utilization.gpu --format=csv,noheader,nounits | tr -d ' \r'); [ "${u:-100}" -lt 20 ] && q=$((q+1)) || q=0; [ $q -ge 6 ] && break; sleep 10; done
[ $q -ge 6 ] || { echo "never quiet"; exit 9; }
echo "quiet since $(date +%T), building"; rm -rf web/profile_edge; df -m /c | tail -1
powershell -NoProfile -c "if(Get-Process Unity -EA 0){exit 1}" || { echo "Unity is open already"; exit 6; }
TARGET=StandaloneWindows64 bash unity.sh; python u.py --wait 200 "call|Academy.EditorTools.SoundMaker.Bank" | cut -c1-900
python u.py --wait 280 "call|Academy.EditorTools.Chapter.Build" > out/level.txt 2>&1; tail -2 out/level.txt | cut -c1-300; grep -q "level saved" out/level.txt || { echo "LEVEL NOT SAVED"; exit 7; }
python u.py --wait 10 "call|UnityEditor.EditorApplication.Exit|0" >/dev/null 2>&1
for i in $(seq 1 20); do powershell -NoProfile -c "if(Get-Process Unity -EA 0){exit 1}" && break; sleep 3; done
bash webbuild.sh
