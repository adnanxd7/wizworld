#!/bin/bash
# puts Build/Web onto the main link, http://localhost:8130/ (its server holds the folder web/play open, so the contents are swapped, not the folder). Not while somebody plays. The version before stays in web/play_before
set -e; cd /mnt/c/Users/addu3/Desktop/wizworld/_tools/web; test -s ../../Build/Web/programs.bin; [ ! -e play_before ] || { echo "web/play_before is still there: look at it and delete it first"; exit 1; }
rm -rf play_new; mkdir play_new; cp -r ../../Build/Web/. play_new/; diff -rq ../../Build/Web play_new && echo "copy identical"
mkdir play_before; mv play/* play_before/; mv play_new/* play/; rmdir play_new; diff -rq ../../Build/Web play && echo "main link folder identical to the new build"
