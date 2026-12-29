# Where the new Chapter 1 stands (27 December 2026, 16:25 UTC) - read this first

**Playable now:** `Build/Web` (http://localhost:8131/) = the new chapter, browser build of 15:49 UTC, 228 MB, played through by itself on both graphics chips. No opening film in it yet, and long waits when something is drawn for the first time (RTX 1-2 s, AMD up to 11 s). `_tools/web/play` (http://localhost:8130/) = still the OLD version.

**In the project, compiled, but in no browser build and mostly not looked at:** waterfall, mist, gulls, shrubs on the bare hill (`OutsideLife.cs`), aperture with blades, lens blur in talks, professor steps out of the view, no bandage, `OutsideDress.cs` (shows every scene once while loading), lighter picture for weak chips (`Level.Weak`, `lodBias`, mirror every second picture), `Level.Made` (waits for the start page's programs).

**Film:** cause of "Professor Varen isn't visible" found and fixed: `Flight.Begin` put him on the student's seat (now `seatT`). Quick film without that fix: `_tools/out/new/quick.mp4` (144 s); talk with it: `quick2.mp4`. NOT looked at yet: face focus, first window shot, "Get down" turn, fill light (`FilmMaker.Aim`). Seen only when the talk is filmed alone: Pell's thumb through the front page (10-13 s).

**Start page** (`_tools/web/page/index.html`): prepares first, then film, then game. It makes all graphics programs in the background from `programs.bin`. Tested on the AMD chip without the game: 279 of 290 in 26 s, afterwards all of them again in 0.7 s (before: single waits of 17 s). NOT tested with the real game.

**To finish, in this order (about 1 h 15 min):**
1. Unity: `VoiceMaker.Bank`, `SoundMaker.Bank` (full; they are full now), `FilmMaker.Stage`, `play`, `FilmMaker.Shoot|C:/Users/addu3/Desktop/wizworld/_tools/out/film|640|320|1|0|0|999|1` with `python.exe -I film.py out/film out/new/quick3.mp4 26 out/new/quick3.jpg 1.5 6 400`; look; then the same with `1920|960|8` into `web/page/film.mp4` (10-12 min).
2. `stop`, open `ChapterOne.unity` without saving, `ChapterOne.Build`, look (`OutsideBuild.Pics`), `WarmList.Make` + `Keep`, both banks with `|chapter`, one `PlayTest.Story`.
3. `buildnow.sh` (21 min).
4. Record the programs: `SPY=web/progspy.js node.exe web/try.js "http://localhost:8131/#auto=1" out/rec 400 ""` (RTX), `python3 web/progpack.py ../Build/Web/programs.bin out/rec`; test on both chips (`WEAK=1`; times with `SPY=web/gpuspy.js` + `web/gpuread.py`).
5. Keep `web/play` as `web/play_old`, copy `Build/Web` to `web/play`, restart the 8130 server (its old `serve.js` knows no video), check that the film plays there.

**AMD chip, fight, full quality:** 48 ms a picture, 10 million triangles: lamp shadows 7, sun shadows 5, depth 8, main picture 17, mirror 5. Drawing it smaller does not help; simpler shapes and fewer shadow lamps do.

**Stopped on 27 December to free memory:** `docker start rengine-db-1 rengine-redis-1 rengine-web-1 rengine-celery-1 rengine-proxy-1 lwsa-crm-crm-1 socialsync-accounts-stack-rest-1 socialsync-accounts-stack-auth-1` brings them back. `Build/WizWorld/WizWorld` is an exact second copy (743 MB) of `Build/WizWorld`; the owner may delete it.

---

> 27 Dec, 17:38. NEWEST: the browser build script has ended. See the sizes in `_tools/out/webbuild_run.txt`. `Build/Web` is ready to test at http://localhost:8131/. Unity is free.

> 27 Dec, 17:40. NEWEST NOTE, replaces the ones below. The owner told Claude to stop; Codex does the testing and goes on. The browser build is still finishing by itself. It is done when `_tools/out/packweb.txt` exists and `_tools/out/webbuild_run.txt` ends with file sizes; if `_tools/out/webbuild.log` says STOPPED, it failed. Until then do not open Unity or change `WizWorld/Assets`: the script puts settings back at the end. Then test `Build/Web` at http://localhost:8131/ (jump with `#go=path|cavern|seal|end|outside|glass|wall|gold|door|watcher|chapter2`). If it is good: rename `_tools/web/play` to `play_old`, copy `Build/Web` to `_tools/web/play` (that folder is http://localhost:8130/). Not tested in a browser yet: new voices, controller, Impulsa and Aegira, dragon's return, casting stutter, Codex's places. Online: the owner asked for the way to put it on Vercel; nothing may be uploaded without their word.

> 27 Dec, 17:10. Claude has put in everything from handover steps 2 and 3 (level saved). The browser build runs since 17:10: do not open Unity or change WizWorld/Assets. If Claude is out: go on with handover step 5 once `_tools/out/packweb.txt` exists and `_tools/out/webbuild.log` has no STOPPED.

> 27 Dec, 17:32. The owner said the opening logo (use the exact SVG in `_tools/brand/`) and the wand casting are YOURS, Codex. Claude does not touch them. Work on them outside `WizWorld/Assets` (for example in `codex_work/new/`) until Claude writes here that the browser build is finished; Claude's build and test run until about 18:05.

# WizWorld: everything you need if Claude is not available
Written by Claude on 27 Dec 2026, 16:50. The owner asked for this, so that you can finish the game alone.
**When to use it:** after your own three tasks in `../unity/AGENTS.md`. Ask the owner in one line whether Claude is still working. If Claude is, say "Unity is free again" and Claude puts this in. If not, do it yourself with the steps below.

## 1. What the owner wants (own words where possible)
- "like hogwarts legacy", own first lore, "pearl precision". One link for everything: http://localhost:8130/
- No wizard look (no pointed hats), no gore, all designs our own. "Never make the player feel like they've suddenly left an RPG and entered an online English examination."
- Faces and voices with emotion. The professor is afraid of the dragon and casts towards it.
- "the falling should be both the professor and the student". "holding of the professor's newspaper was not good". The carriage flickered when half of it was cut open.
- After the crash the professor breaks the barrier himself and says spells are learned through questions.
- Four spells, each earned in a different way: Restora, Aperis, Impulsa, Aegira. Keys 1 to 4, round display, menu on T.
- Chapters need a purpose. The dragon returns; a quick question, few tries, checkpoint.
- Water that splashes and lets you swim. Casts break stones. Big fantasy music in every stage.
- Casting must not lag. Mouse must not move the view during the logos. "Kanan.co" in silver metal letters.
- "gaming controller" support. They have not said which controller.
- "Don't ask for my permission, just do it, I need things to be completed." Still never do these without asking: start WizWorld.exe or press Play in Unity, publish or upload anything, spend money, delete the owner's files, touch other projects.

## 2. What is ready but NOT in the project yet
Everything in `code/` compiles together with the project as it was at 16:20. **Nobody has seen any of it run.** `before/` holds each file as it was before the change. If you changed the same file since then, merge by hand, do not overwrite.

| File in `code/` | Goes to `Assets/Academy/` | What it does |
|---|---|---|
| Flight.cs | Scripts/World | film: looks through the real window instead of cutting the carriage open; professor and student fall together, "Give me your hand!" at 11.7 s |
| FlightBuild.cs | Editor/Build | poses the professor in the `Falls` pictures, makes `Fire` public |
| Actor.cs | Scripts/Actor | fingers close round what is held (newspaper) |
| DragonReturn.cs (new) | Scripts/World | end of Chapter 2: Impulsa by timing two rings, then the dragon, a 14 s question, 3 tries, checkpoint, Aegira |
| Depths.cs, DepthsBuild.cs | Scripts/World, Editor/Build | start and build that scene |
| Breakable.cs, SpellList.cs | Scripts/Magic | `Whole`; how the last two spells are earned |
| Hints.cs | Scripts/UI | `Now()`: a hint that changes every frame |
| Controls.cs, Caster.cs | Scripts/Core, Scripts/Magic | full controller support (LB + X, Y, B, A picks a spell), hints switch by themselves |
| Riddle.cs, Outside.cs, Inspect.cs, PickUp.cs | Scripts/World | controller hints |
| Fx.cs, Bolt.cs, FlashLight.cs | Scripts/Magic | effects, beams and lights are used again instead of made anew on each cast. Meant to cure the lag, not measured |

`voice/`: all 137 spoken lines in neutral English (.wav), their words (.txt) and mouth shapes (.tsv). They replace the files of the same name in `Assets/Academy/Art/Voice`. Lines are found by their exact text, so do not change words in the code without a recording.

The start page `_tools/web/page/index.html` already explains the controller.

## 3. Steps to put it in
1. Keep a copy of the files you replace, in `codex_work/backup_before_handover/`.
2. Copy `code/` and `voice/` to the places above. The script rule "do not change Flight, Magic, UI, voice" no longer holds for this step.
3. `python u.py --wait 45 --compile`, then `python u.py --wait 100 "call|Academy.EditorTools.VoiceMaker.Bank"` for the voice bank, then `call|Academy.EditorTools.Chapter.Build` (wait 100).
4. Look, without Play:
   - fall: `call|Academy.EditorTools.FlightBuild.Falls|ABS.jpg|640|360|3|10,11,12,13.5,15,17`
   - carriage inside: `call|Academy.EditorTools.FlightBuild.Inside|ABS.jpg|640|360|2|time,cx,cy,cz,lx,ly,lz,fov;...` (run it before `Falls`)
   - names in the clouds: `call|Academy.EditorTools.FlightBuild.Before|ABS.jpg|640|360|2|3,11.5`
   - places: `Chapter.See` as in AGENTS.md
   Check: no half carriage, both people in the fall, fingers on the paper, letters silver and not black.

## 4. Build for the browser (about 30 minutes)
- Needs more than 6 GB free disk and about 3 GB free memory. Save the level first: the script closes Unity.
- In Git Bash: `cd /c/Users/addu3/Desktop/wizworld/_tools && bash buildnow.sh > out/webbuild_run.txt 2>&1`. Progress in `out/webbuild.log`, result in `out/packweb.txt`. The word STOPPED means it failed.
- It changes project settings for the build and puts them back at the end. Never kill it hard. If it was killed: copy `_tools/out/keep` back (json to `WizWorld/Packages`, the project files to `ProjectSettings`, `s/` to `Assets/Academy/Settings`, `u/` to `Assets/Settings`, `APragmas.keep` over `Assets/Academy/Shaders/Include/APragmas.hlsl`).
- After it: `TARGET=StandaloneWindows64 bash unity.sh` opens Unity again.
- Result: `Build/Web`. Do not change Assets while it runs.

## 5. Test, then put it on the link
- Test address: `node web/serve.js ../Build/Web 8131`. The live link is `node web/serve.js web/play 8130` (both run now; start them again after a restart of the laptop).
- Hidden and silent test: `node web/try.js "http://localhost:8131/#go=outside" out/test1 90 ""`, pictures and messages land in `out/test1`. Places: `outside glass wall gold path cavern seal end chapter2 cave bridge door watcher`.
- For the lag: `SPY=web/castspy.js node web/try.js ...` and `python web/castread.py out/test1`. Cast at `door`, `watcher`, `path`, `cavern`.
- Only if it is good: keep the old `web/play` as `web/play_old`, copy `Build/Web` to `web/play`, open http://localhost:8130/ once, tell the owner.

## 6. Still to do after that
1. Lag when casting: measure. Next suspect is `Mend.cs`: it sets a property block on every stone and moves shadow-casting stones each frame.
2. Town scene before departure. The talk exists (`n_town1_*`, `n_town2_*`, `s_n_town*`), but there is no town to see.
3. Light, detail and stutter in the opening film.
4. Water: splashes and swimming.
5. Later chapters with a purpose, each with new kinds of tasks.
6. Real test with a controller, by the owner.

## 7. Limits
- In `_tools` run only the scripts named here. **Never open `_tools/keys`** and never print or send what is in it: it is the owner's paid key. No new voice recordings.
- No sign-ins, no accounts, no payments, no uploads, no other folders than `wizworld`.
- Leave `Build/WizWorld`, `Build/Mac` and the zips alone.
- Copies of the project before your work: `_tools/backup/before_codex`; the first glass wall: `_tools/backup/codex_glass_1616`.
