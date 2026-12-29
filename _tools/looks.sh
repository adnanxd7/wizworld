# usage: bash looks.sh name -> nine big pictures of the main places, from the player's view
P="0 skip 1;0.2 skip 0;0.3 try stp=1+scale=.82"
T="$P;3.4 call Level.OpenGate;4 tp -4.6,0.1,-14.2,22;7 tp 0,0.1,4,70;10 tp -1.2,0.1,17,9;13 tp -0.9,0.1,33,0;16 tp -2.4,0.1,50,10;19 tp -0.8,0.6,64,0;22 tp -0.7,3.4,82.5,5;25 tp 0.3,3.4,90,20;28 tp -0.6,3.4,120,5"
timeout 170 python _tools/play.py $1.jpg 25.2 9 "$T" --w 1600 --h 900 --cols 3 --wait 6.4 --limit 150 | tail -2 | cut -c1-200
python -c "
from PIL import Image
a=Image.open('_tools/out/$1.jpg'); print(a.size); a.resize((2400,1350),3).save('_tools/out/$1_s.jpg',quality=92)"
