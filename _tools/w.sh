# usage: bash w.sh name  -> close pictures of the wand hand and the movement
P="0 skip 1;0.2 skip 0;0.3 try stp=1+scale=.82;3.5 call Level.OpenGate;4 tp -0.9,0.2,31,0;4.1 spy 1.45,1.35,1.2,0.1,1.15,.2,40"
timeout 110 python _tools/play.py $1.jpg 17.5 30 "$P;5 move 0,1;6.4 run 1;8 run 0;8 move 0,0;8.4 spy 1.0,1.45,1.15,0.15,1.25,.35,34;9 aim 1;10.6 cast;11.5 spy 0;13 move 0,1;14.0 move 1,0;14.6 move 0,0;15 aim 0;15 jump;15.9 move 0,1;16.0 run 1;17.0 run 0;17.0 move 0,0" --w 640 --h 420 --cols 6 --wait 4.6 --limit 90 | tail -2 | cut -c1-300
