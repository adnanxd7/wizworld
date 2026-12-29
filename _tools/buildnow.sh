#!/bin/bash
# the level is saved and right: closes the editor, waits until the graphics card is quiet for a minute, builds the browser version
cd /c/Users/addu3/Desktop/wizworld/_tools; python u.py --wait 10 "call|UnityEditor.EditorApplication.Exit|0" >/dev/null 2>&1
for i in $(seq 1 20); do powershell -NoProfile -c "if(Get-Process Unity -EA 0){exit 1}" && break; sleep 3; done
powershell -NoProfile -c "if(Get-Process Unity -EA 0){exit 1}" || { echo "Unity is still open"; exit 6; }
q=0; for i in $(seq 1 1000); do u=$(nvidia-smi --query-gpu=utilization.gpu --format=csv,noheader,nounits | tr -d ' \r'); [ "${u:-100}" -lt 20 ] && q=$((q+1)) || q=0; [ $q -ge 6 ] && break; sleep 10; done
[ $q -ge 6 ] || { echo "never quiet"; exit 9; }
echo "quiet since $(date +%T), building"; rm -rf web/profile_edge; df -m /c | tail -1
bash webbuild.sh
