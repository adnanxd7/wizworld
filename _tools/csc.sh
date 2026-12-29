#!/bin/bash
# compiles the C# waiting in _tools/new_cs with Unity's own compiler and settings, without Unity
cd /mnt/c/Users/addu3/Desktop/wizworld/WizWorld; DN="/mnt/c/Program Files/Unity/Hub/Editor/6000.7.1f1/Editor/Data/DotNetSdk/dotnet.exe"; CSC='C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Data\DotNetSdk\sdk\10.0.303\Roslyn\bincore\csc.dll'
for n in Academy Academy.Editor; do rm -f ../_tools/out/csc/$n.dll; "$DN" exec "$CSC" /noconfig "@C:\\Users\\addu3\\Desktop\\wizworld\\_tools\\out\\csc\\$n.rsp" 2>&1 | grep -v ": warning" | head -20; [ -f ../_tools/out/csc/$n.dll ] && echo "$n: no errors" || echo "$n: FAILED"; done
