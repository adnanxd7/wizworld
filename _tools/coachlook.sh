# usage: bash coachlook.sh name -> the shield scene, one picture every .5 s from 49.9
timeout 170 python _tools/play.py $1.jpg 9 12 "0.1 try stp=1+scale=.82;0.4 call Flight.At!49.6" --w 1280 --h 720 --cols 3 --wait 1.2 --limit 150 | tail -2 | cut -c1-200
