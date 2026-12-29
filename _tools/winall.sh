#!/bin/bash
# builds the Windows app without starting it, then packs and checks the ZIP; the ZIP before it is kept as WizWorld_old.zip
cd /c/Users/addu3/Desktop/wizworld; powershell -NoProfile -c "if(Get-Process WizWorld -EA 0){exit 3}" || { echo "GAME OPEN"; exit 3; }
rm -f _tools/out/pack.txt; (timeout 2500 python _tools/u.py --wait 590 "call|Academy.EditorTools.Packer.Now" > _tools/out/packnow.log 2>&1 &)
for i in $(seq 1 600); do [ -f _tools/out/pack.txt ] && break; sleep 4; done; head -3 _tools/out/pack.txt | cut -c1-300; grep -q Succeeded _tools/out/pack.txt || exit 1; sleep 3
cd Build; rm -f WizWorld_new.zip; /c/Windows/System32/tar.exe -a -c -f WizWorld_new.zip --exclude "*_BackUpThisFolder_ButDontShipItWithYourGame" --exclude "*_DoNotShip" WizWorld
python - <<'PY'
import zipfile,os
z=zipfile.ZipFile('WizWorld_new.zip'); bad=[i.filename for i in z.infolist() if not i.is_dir() and i.file_size!=os.path.getsize(i.filename)]; t=z.testzip(); n=len(z.namelist()); z.close(); print(n,'files, damaged:',t,'different:',bad)
if not bad and not t:
    if not os.path.exists('WizWorld_old.zip'): os.replace('WizWorld.zip','WizWorld_old.zip')
    os.replace('WizWorld_new.zip','WizWorld.zip'); print('zip',round(os.path.getsize('WizWorld.zip')/1e6),'MB')
PY
df -h /c | tail -1 | awk '{print $4" free"}'
