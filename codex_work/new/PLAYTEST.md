# WizWorld browser test

Tested 27 December 2026 on this Windows laptop, in a muted Edge WebGPU session at 1280 × 720 with automatic graphics. Each first load used a new profile. The player's own save was not used.

## Launch

[Play the updated game](http://localhost:8131/). Keep the tab in front during the first load. The local server needs to stay running. The older version is still at http://localhost:8130/. The new download is about 448 MB. The first frame I captured of the opening was 177 seconds after navigation. The page's estimate of one to two minutes is optimistic for a fresh profile here.

## What I saw

- The regular Play button launched the [metal Kanan.co logo](qa/intro-film-1798373664515/scene-00.jpg), [flying carriage](qa/intro-film-1798373664515/scene-06.jpg), [professor holding the paper](qa/intro-film-1798373664515/scene-11.jpg), and [newspaper close-up](qa/intro-film-1798373664515/scene-14.jpg). I checked the first minute visually. I did not verify the entire film or the fall.
- The door shortcut loaded [the scene and wheel](qa/door-book-1798373322653/load-40.jpg). T opened [the book](qa/door-book-1798373322653/book.jpg). Right and Enter reached [a locked spell](qa/door-book-1798373322653/locked.jpg) with the learning hint. Left and Enter returned to the game. Reopening and clicking the unlocked row and action button worked. After the pointer was recaptured, W [moved the student](qa/door-book-1798373322653/moved.jpg).
- The loader's hidden text stayed at 97% after the game was already responding to input. The first automated wait timed out. I ran the controls in that same isolated browser while it was playable and changed the test to recognize the game canvas. The standard opening test then finished successfully.
- I saw no uncaught runtime exception in either captured game log. The console reported unavailable sound metadata during loading, reduced shadow resolution and a zero-index draw warning. These should be checked in an audible playthrough.
- The door prompt showed through the footer of the spellbook. A backing strip is in the checked source here. It has not been built into the web version.

## Timing

Each window is about three seconds. Times are requestAnimationFrame intervals from the browser during direct left-click tests. A long frame is a possible hitch. These timings do not establish that a particular target was hit or that bridge reconstruction is smooth.

| Window | Median | 95th percentile | Longest |
| --- | ---: | ---: | ---: |
| [Idle](qa/door-book-1798373322653/baseline.json) | 14 ms | 21 ms | 28 ms |
| [Click 1](qa/door-book-1798373322653/cast-1.json) | 14 ms | 14 ms | 28 ms |
| [Click 2](qa/door-book-1798373322653/cast-2.json) | 14 ms | 21 ms | 35 ms |
| [Click 3](qa/door-book-1798373322653/cast-3.json) | 14 ms | 14 ms | 28 ms |

## Limits

I did not verify the later spells, story completion, save restoration, bridge and cave interactions, dragon checkpoint, controller, audio or performance during major world changes. No deployment to the old server was made. The title of the running game remains WizWorld. The separate artwork uses the proposed title The Words We Wield.
