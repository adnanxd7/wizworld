#!/bin/bash
# download (goes on where it stopped), check, install, build, pack; each finished step is skipped when run again
cd /c/Users/addu3/Desktop/wizworld; L=_tools/out/macall.log; say(){ echo "$(date +%H:%M:%S) $*" | tee -a $L; }
E="C:/Program Files/Unity/Hub/Editor/6000.7.1f1"; N=UnitySetup-Mac-Mono-Support-for-Editor-6000.7.1f1.exe; F=_downloads/unitymac/$N; W=570607696; URL=https://download.unity3d.com/download_unity/d6f3d73be958/TargetSupportInstaller/$N
have(){ [ -d "$E/Editor/Data/PlaybackEngines/MacStandaloneSupport" ]; }
if ! have; then
  for i in $(seq 1 1500); do s=$(stat -c %s "$F" 2>/dev/null || echo 0); [ "$s" -ge $W ] && break; curl -sS --fail -C - --connect-timeout 15 --speed-limit 3000 --speed-time 15 -o "$F" "$URL" 2>>$L; n=$(stat -c %s "$F" 2>/dev/null || echo 0); [ "$n" -ge $W ] || { say "connection lost at $((n/1000000)) MB, trying again"; sleep 4; }; done
  [ "$(stat -c %s "$F")" = $W ] || { say "FAILED download has the wrong size"; exit 1; }
  v=$(powershell -NoProfile -c "\$s=Get-AuthenticodeSignature '$F'; \$s.Status.ToString()+' '+\$s.SignerCertificate.Subject"); say "signature: $v"; case "$v" in Valid*Unity*) ;; *) say "FAILED signature"; exit 1;; esac
  w=0; until powershell -NoProfile -c "if(Get-Process Unity -EA 0){exit 1}"; do [ $w = 0 ] && say "downloaded, waiting until Unity is closed" && w=1; sleep 3; done
  for i in 1 2 3; do have && break; say "asking Windows to install, try $i"; powershell -NoProfile -c "try{ \$p=Start-Process -FilePath (Resolve-Path '$F').Path -ArgumentList '/S','/D=C:\Program Files\Unity\Hub\Editor\6000.7.1f1' -Verb RunAs -PassThru -Wait -EA Stop; 'installer code '+\$p.ExitCode }catch{ 'not allowed: '+\$_.Exception.Message }" | tee -a $L; have || sleep 60; done
  have || { say "FAILED not installed"; exit 2; }
fi
say "Mac module installed: $(ls "$E/Editor/Data/PlaybackEngines" | tr '\n' ' ') disk $(df -h /c | tail -1 | awk '{print $4}')"
w=0; while [ -f _tools/out/hold.txt ]; do [ $w = 0 ] && say "waiting for the script changes" && w=1; sleep 2; done
powershell -NoProfile -c "if(Get-Process Unity -EA 0){exit 1}" && (cd _tools && timeout 400 bash unity.sh | tail -1 | tee -a ../$L)
timeout 100 python _tools/u.py --wait 90 --compile refresh ping | tail -1 | cut -c1-120 | tee -a $L
rm -f _tools/out/packmac.txt; say "building"; (timeout 7000 python _tools/u.py --wait 590 "call|Academy.EditorTools.Packer.Mac" > _tools/out/packmacnow.log 2>&1 &)
for i in $(seq 1 1700); do [ -f _tools/out/packmac.txt ] && break; powershell -NoProfile -c "if(!(Get-Process Unity -EA 0)){exit 1}" || { say "FAILED Unity closed"; exit 3; }; sleep 4; done
sleep 1; say "$(cat _tools/out/packmac.txt 2>/dev/null || echo FAILED no answer)"; grep -q Succeeded _tools/out/packmac.txt || exit 4
python _tools/maczip.py | tail -25 | tee -a $L; say "done, disk $(df -h /c | tail -1 | awk '{print $4}')"
