# puts the waiting files into the project; the ones they replace go to _tools/backup/before_ch2
cd /c/Users/addu3/Desktop/wizworld; A=WizWorld/Assets/Academy; B=_tools/backup/before_ch2; mkdir -p $B; [ -f $B/ForgottenPassage.unity ] || cp $A/Scenes/ForgottenPassage.unity $B/
put(){ [ -f "$2/$1" ] && [ ! -f "$B/$1" ] && cp "$2/$1" $B/; mv "_tools/new/$1" "$2/$1" && echo "$1"; }
for f in Depths Kindle Level Ambience Riddle Guide; do put $f.cs $A/Scripts/World; done; for f in DepthsBuild Chapter; do put $f.cs $A/Editor/Build; done; put AMeshImporter.cs $A/Editor/Import; cp -n $A/Resources/VoiceBank.asset $B/; for f in _tools/new/voice/*; do cp "$f" $A/Art/Voice/; done
