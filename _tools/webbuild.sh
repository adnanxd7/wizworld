#!/bin/bash
# asks the open Unity for the browser version and watches disk and memory; stops the build if the disk gets nearly full
cd /c/Users/addu3/Desktop/wizworld; rm -f _tools/out/packweb.txt; L=_tools/out/webbuild.log; : > $L; t0=$(date +%s)
# Unity's virtual reality module starts in a browser without its parts and stops all drawing, so it is left out during the web build
M=WizWorld/Packages; mkdir -p _tools/out/keep; cp $M/manifest.json $M/packages-lock.json WizWorld/ProjectSettings/QualitySettings.asset WizWorld/ProjectSettings/ProjectSettings.asset _tools/out/keep/
S=WizWorld/Assets; mkdir -p _tools/out/keep/s _tools/out/keep/u; cp $S/Academy/Settings/*.asset _tools/out/keep/s/; cp $S/Settings/*.asset _tools/out/keep/u/; cp WizWorld/ProjectSettings/GraphicsSettings.asset _tools/out/keep/
H=WizWorld/Assets/Academy/Shaders/Include/APragmas.hlsl; grep -q "only during a browser build" $H || cp $H _tools/out/keep/APragmas.keep; [ -s _tools/out/keep/APragmas.keep ] || exit 2
# Unity here is always the one this script opened: the check below refuses to start when one is already open
back(){ powershell -NoProfile -c "Get-Process Unity -EA 0 | Stop-Process -Force"; sleep 3; cp _tools/out/keep/*.json $M/; cp _tools/out/keep/*.asset WizWorld/ProjectSettings/; cp _tools/out/keep/s/*.asset $S/Academy/Settings/; cp _tools/out/keep/u/*.asset $S/Settings/; cp _tools/out/keep/APragmas.keep $H; }; trap back EXIT; trap 'exit 9' TERM INT
powershell -NoProfile -c "if(Get-Process Unity -EA 0){exit 1}" || { trap - EXIT; echo "close Unity first"; exit 6; }
sed -i '/com.unity.modules.xr"/d; ' $M/manifest.json; python -c "import json;p='$M/manifest.json';t=open(p).read();import re;t=re.sub(r',(\s*})',r'\\1',t);json.loads(t);open(p,'w').write(t)" || exit 7
cp _tools/web/APragmas.web.hlsl $H; python _tools/web/nofog.py $S || exit 7; rm -rf WizWorld/Temp/__Backupscenes; (cd _tools && TARGET=WebGL timeout 400 bash unity.sh | tail -1) | tee -a $L
ok=; for i in $(seq 1 40); do grep -q "error CS" WizWorld/Logs/Editor.log && { echo "SCRIPTS DO NOT COMPILE" | tee -a $L; grep "error CS" WizWorld/Logs/Editor.log | sort -u | head | cut -c1-300; exit 8; }
 [ -d WizWorld/Temp/bridge ] && timeout 30 python _tools/u.py --wait 15 ping 2>/dev/null | grep -v "no answer" | grep -q . && { ok=1; break; }; sleep 5; done; [ $ok ] || { echo "Unity does not answer" | tee -a $L; exit 4; }; echo "Unity answers" >> $L
timeout 60 python _tools/u.py --wait 50 ping | grep -q "target=WebGL" || { echo "Unity is not set to web, it would put the fog back" | tee -a $L; exit 8; }
grep -l "VolumetricFogR" $S/Academy/Settings/*.asset $S/Settings/*.asset && { echo "the fog came back" | tee -a $L; exit 8; }
(timeout 7000 python _tools/u.py --wait 590 "call|Academy.EditorTools.Packer.Web" > _tools/out/packwebnow.log 2>&1 &)
low=0; for i in $(seq 1 1200); do [ -f _tools/out/packweb.txt ] && break; d=$(df -m /c | tail -1 | awk '{print $4}')
 [ $((i%6)) = 0 ] && echo "$(( ($(date +%s)-t0)/60 )) min, disk $d MB, $(powershell -NoProfile -c "[math]::Round((Get-CimInstance Win32_OperatingSystem).FreePhysicalMemory/1MB,1)") GB memory" >> $L
 [ "$d" -lt 700 ] && { low=$((low+1)); echo "low disk: $d MB, memory file $(powershell -NoProfile -c "(Get-CimInstance Win32_PageFileUsage).AllocatedBaseSize") MB" >> $L; } || low=0
 { [ $low -ge 3 ] || [ "$d" -lt 250 ]; } && { echo "STOPPED disk nearly full" | tee -a $L; powershell -NoProfile -c "Get-Process Unity -EA 0 | Stop-Process -Force"; exit 5; }
 powershell -NoProfile -c "if(!(Get-Process Unity -EA 0)){exit 1}" || { echo "Unity closed" | tee -a $L; exit 3; }; sleep 5; done
sleep 1; cat _tools/out/packweb.txt; bash _tools/web/dress.sh; du -sh Build/Web Build/Web/Build/* 2>/dev/null; tail -2 $L
