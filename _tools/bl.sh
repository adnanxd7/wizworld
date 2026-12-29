#!/bin/bash
# bl.sh script.py [args...]  -> runs Blender in the background
B="/c/Users/addu3/Desktop/wizworld/_downloads/blender/app/blender-5.2.6-windows-x64/blender.exe"
s="$1"; shift
"$B" -b --factory-startup --python-exit-code 7 -P "$s" -- "$@" 2>&1 | grep -v -E "^(WARNING: User property|FBX version|Blender [0-9]|Read prefs|$|Fra:|Info: |00:[0-9.]+ +blend)" 
