cd /tmp/w/work; rm -f jobs; 
j(){ echo "$1" >> jobs; }
j '{"id":"dune","hair":"short","height":1.02}'
j '{"id":"sky","sex":"female","hair":"bob","height":1.04,"mix":[0.1,0.45,0.45]}'
j '{"id":"moss","sex":"female","hair":"bun","height":1.05,"mix":[0.7,0.1,0.2]}'
j '{"id":"clay","hair":"wrap","height":1.01,"mix":[0.3,0.4,0.3]}'
j '{"id":"mira","q":0.5,"sex":"female","hair":"bun","height":1.03,"mix":[0.3,0.5,0.2],"cape":0,"neck":0,"bag":0,"apron":1}'
j '{"id":"stall","q":0.45,"sex":"female","hair":"wrap","height":1.02,"mix":[0.2,0.4,0.4],"cape":0,"bag":0}'
j '{"id":"pair","q":0.45,"hair":"short","height":0.99,"mix":[0.8,0.1,0.1],"cape":0,"neck":0,"bag":0}'
j '{"id":"pair2","q":0.45,"sex":"female","hair":"bob","height":1.04,"mix":[0.1,0.2,0.7],"cape":0,"bag":0}'
j '{"id":"dev","q":0.5,"hair":"wrap","height":1.0,"mix":[0.5,0.3,0.2],"cape":0}'
j '{"id":"idris","q":0.6,"age":"old","hair":"short","beard":1,"glasses":1,"robe":1,"height":0.98,"mix":[0.4,0.3,0.3],"capelen":0.36,"neck":0,"bag":0}'
grep -E "${1:-.}" jobs | tr '\n' '\0' | xargs -0 -P4 -I{} env 'WHO={}' OMP_NUM_THREADS=1 timeout 280 /tmp/w/v/bin/python exp.py 2>&1 | grep -vE "Warn|built" | cut -c1-420
