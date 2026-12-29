> 27 Dec, 17:38. NEWEST: the browser build script has ended. See the sizes in `_tools/out/webbuild_run.txt`. `Build/Web` is ready to test at http://localhost:8131/. Unity is free.

> 27 Dec, 17:40. NEWEST NOTE, replaces the ones below. The owner told Claude to stop; Codex does the testing and goes on. The browser build is still finishing by itself. It is done when `_tools/out/packweb.txt` exists and `_tools/out/webbuild_run.txt` ends with file sizes; if `_tools/out/webbuild.log` says STOPPED, it failed. Until then do not open Unity or change `WizWorld/Assets`: the script puts settings back at the end. Then test `Build/Web` at http://localhost:8131/ (jump with `#go=path|cavern|seal|end|outside|glass|wall|gold|door|watcher|chapter2`). If it is good: rename `_tools/web/play` to `play_old`, copy `Build/Web` to `_tools/web/play` (that folder is http://localhost:8130/). Not tested in a browser yet: new voices, controller, Impulsa and Aegira, dragon's return, casting stutter, Codex's places. Online: the owner asked for the way to put it on Vercel; nothing may be uploaded without their word.

> 27 Dec, 17:10. Claude has put in everything from handover steps 2 and 3 (level saved). The browser build runs since 17:10: do not open Unity or change WizWorld/Assets. If Claude is out: go on with handover step 5 once `_tools/out/packweb.txt` exists and `_tools/out/webbuild.log` has no STOPPED.

> 27 Dec, 17:32. The owner said the opening logo (use the exact SVG in `_tools/brand/`) and the wand casting are YOURS, Codex. Claude does not touch them. Work on them outside `WizWorld/Assets` (for example in `codex_work/new/`) until Claude writes here that the browser build is finished; Claude's build and test run until about 18:05.

> 27 Dec, 16:17. The background run (16:05 to 16:15) has ended. It DID change the project, between 16:11 and 16:15: new `Editor/Build/OutsideGlass.cs` and `OutsideInspect.cs`, changed `OutsideBuild.cs` and `Shaders/Crystal.shader`, the Fx crystal materials, 104 `Art/Models/Grown/outside_shard_*` meshes, and the level was rebuilt and saved. Its edits are kept. It was stopped in the middle of polishing the glass; the hillside and the hall were not started. The owner's active Codex session has Unity alone now. `u.py` works again.

# You lead the Unity work of WizWorld now
WizWorld is a third-person 3D fantasy adventure with its own original lore, in Unity 6.7 (URP 17.7, Forward+, C#). It is played in a browser (WebGPU). The owner wants you to run the Unity editor and make it look far better; another developer (Claude) does voices, film scenes, spells and the final browser builds.

## The owner's words
- "definitely that glass wall looks shittiest I have ever seen"
- "Just think of how exactly the Hogwarts Legacy looks like... get its reference... look at its graphics from online websites"
- earlier: a wall "like hogwarts legacy shows during first casting, a black glowy dragon glass type of wall", which the student takes for ice and the professor breaks; then outside of old ruins with turnings and climbing; then a wall with something hidden behind it, and a golden hall that stuns the professor.
Study public pictures and descriptions of that game for quality of light, materials, composition, density and scale. Everything here stays our own design: no copied assets, logos, names or exact layouts.

## Where things are
- Unity project: `../../WizWorld`. It is OPEN in the editor already. Talk to it with `python u.py --wait 60 "call|Class.Method|args"` (this folder has u.py).
- After changing scripts or shaders: `python u.py --wait 45 --compile`. It prints compile errors.
- The whole level is made by code. `Academy.EditorTools.Chapter.Build` rebuilds and saves it (about 60 s, use --wait 100). Edits made by hand in the scene are lost, so change the builders.
- The new places: `Assets/Academy/Editor/Build/OutsideBuild.cs` (hillside, `GlassWall`, `RuinedWall`, `GoldenHall`, `Rocks`, materials in `Mats`, colours in `Look` and `HallLook`), story in `Scripts/World/Outside.cs`, shaders `Shaders/Crystal.shader`, `Shaders/Clearing.shader`, `Shaders/Prop.shader`, `Stone`, `Grass`, `Foliage`. The place stands at world z = local z - 600.
- Pictures without playing: `call|Academy.EditorTools.Chapter.See|ABSOLUTE_FILE.jpg|640|360|COLUMNS|6|px,py,pz,tx,ty,tz,fov;...` in world coordinates, with player eye height about 1.7 m over the path. Save them in `pictures/` here and LOOK at them. Useful views: `0,5.0,-606,2,5.2,-588,60;15,7.0,-576.5,8,7.6,-567,60;14,15.6,-533,3,16.4,-520,60;.5,17.2,-523,0,17.4,-516,60;0,17.4,-510,0,19.0,-494,60;0,18.4,-490.5,0,19.5,-470,65`. `pictures/before_*.jpg` show how it looks today.

## Your task, in this order
1. The black glass wall (local z 84, about 9 m wide, 5.4 m high): it must look like thick, sharp, dark volcanic glass that grew across the way, with real depth, broken silhouette, crisp edges, dark reflections and a restrained living glow inside the cracks. Not a flat sheet of triangles. `Outside.shards` must stay a list of separate pieces (at most about 110) because `Outside.cs` lets them tremble and fly; keep `glassBlock`, `glassAt`, `glassGlow`.
2. The hillside: believable ground, banks, rocks, ruins and light, so it reads as the outside of old ruins and not as smooth mounds.
3. The ruined wall and the golden hall: scale, stone work, floor, gold, light. The hall must be a moment of wonder.
Work in rounds: change, compile, build, look at the pictures, judge honestly against the reference, improve.

## Rules
- Never press Play, never start the game, never make a player build, never close Unity, never run Blender.
- Write only in this folder and inside `../../WizWorld/Assets/Academy`. Do not open `../../_tools` (private things). Nothing outside `wizworld`.
- Do not change: `Scripts/World/Flight.cs`, `Editor/Build/FlightBuild.cs`, `Scripts/Magic/*`, `Scripts/UI/*`, `Scripts/Player/*`, sound and voice folders. Claude works there.
- No downloads and no new packages. If you want an asset, describe it in REPORT.md with source and licence.
- Keep the walkable path, the two ledges, the professor's stops, colliders and the positions of the glass, the ruined wall and the hall. The player must not be able to walk round the glass.
- Browser limits: RTX 3050 Laptop, at most 32 lamps, no volumetric fog, no compute-only tricks. Keep the hillside below about 3 million visible triangles. Shaders must work on WebGPU, with no new keywords unless needed.
- The computer has 15 GB of memory and little free: run one heavy thing at a time.
- At the end write `REPORT.md`: what you changed, file by file, what still looks weak, what you could not check. Leave the project compiling and the level built and saved, and save final pictures as `pictures/after_1.jpg` and so on.

## Hand-over (27 Dec, 15:55)
Unity is open, free and yours. Claude does not use the editor, does not build, and changes nothing in `WizWorld/Assets` until you hand it back. To hand back: finish `REPORT.md` and tell the owner "Unity is free again". A first unfinished idea for the glass lies in `started/OutsideBuild.cs.txt`; it is not in the project. A full copy of the project's code, materials and level from before your work is kept.

## When your three tasks are done (added 27 Dec, 16:50, at the owner's request)
Read `../handover/HANDOVER.md`. It holds Claude's finished code and voices, the steps to put them in, how to build and test the browser version, and the open list. Use it if Claude is not available any more.
