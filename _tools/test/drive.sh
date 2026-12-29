#!/bin/bash
# real keys in a hidden browser with an empty store: bash test/drive.sh PORT   (start, skip the film, study: camera, book, walk into the table, newspaper, end, play again; pictures and log in out/keys)
cd /mnt/c/Users/addu3/Desktop/wizworld/_tools; D=out/keys; rm -rf $D web/profile_edge; export WSLENV=EVERY:SPY:WEAK:UNTIL SPY=web/againspy.js EVERY=30
# one command at a time: a file that is still there has not been read, and writing over it would lose a key
k(){ for i in $(seq 1 50); do [ -e $D/cmd.txt ] || break; sleep .1; done; printf '%s' "$1" > $D/cmd.new; mv $D/cmd.new $D/cmd.txt; sleep ${2:-.6}; }
w(){ for i in $(seq 1 240); do grep -q "$1" $D/log.txt 2>/dev/null && return; sleep .5; done; echo "never saw $1"; }
node.exe web/try.js "http://localhost:$1/" $D 215 "" &
w "Prepared"; date -u +"ready %T"; sleep 4; k down:Space 1.8; k up:Space 2; k snap:a_after_skip 13; k snap:b_control 1; k down:KeyT .5; k up:KeyT 1.6; k snap:c_book 1; k down:KeyT .5; k up:KeyT 1.4; k snap:d_closed 1; k down:KeyW 1.3; k up:KeyW .8; k snap:e_walked 1; k down:KeyE .5; k up:KeyE 5; k snap:f_reading 1; w "Reached: the end"; sleep 5; k snap:g_card 1; k down:Enter .5; k up:Enter 6; k snap:h_again 6; k snap:i_again 1; wait; date -u +"done %T"
