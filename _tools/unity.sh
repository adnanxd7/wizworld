#!/bin/bash
# opens the WizWorld project in Unity and waits until it answers
rm -rf /c/Users/addu3/Desktop/wizworld/WizWorld/Temp/__Backupscenes      # left when a build closed Unity; the level itself is always saved
powershell.exe -NoProfile -Command "Start-Process -FilePath 'C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe' -ArgumentList '-projectPath','C:\Users\addu3\Desktop\wizworld\WizWorld'${TARGET:+,'-buildTarget','$TARGET'} $1"
for i in $(seq 1 60); do sleep 3; r=$(python u.py --wait 3 ping 2>/dev/null); case "$r" in *pong*) echo "$r after $((i*4))s"; exit 0;; esac; done; echo "no answer yet"
