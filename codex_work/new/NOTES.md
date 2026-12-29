# WizWorld spell UI

## Scene setup

1. Include both scripts in the Academy assembly with the game's one `Academy.SpellList`. The shared UI helpers live in `SpellBar.cs`. Keep `for_reading/` out of the project.
2. Add one `SpellBar` and one `SpellBook` to an active, empty scene root outside other canvases. Keep the components enabled. They create their own overlay canvases at sorting orders 40 and 100, respectively. Each uses a 1920 × 1080 reference resolution and Expand scaling.
3. On **both** components, assign Cinzel to `title` and Alegreya Sans Medium to `text` as Unity `Font` assets before `Awake`. The pages, labels and shared sprite atlas are built then. No prefab, custom material or extra input package is needed.
4. After both components are enabled, call `SpellBar.Rehearse(true)` and `SpellBook.Rehearse(true)` behind an opaque loading screen above order 100. Let at least one frame render, then call both with `false` before revealing the scene. This draws the normally hidden graphics, pages and both input guides at low opacity. It leaves the pause state alone. The book ignores open requests during rehearsal.

## Input handoff

**The input owner must check `SpellBook.Holds` before reading gameplay actions.** Gate casting, jumping, dodging, pause, camera input and any other shared actions, including readers in separate scripts. The book cannot consume another script's input. Pausing time alone leaves those readers active.

```csharp
// In the gameplay input handler, before polling shared controls
if (SpellBook.Holds) return;
```

- `IsOpen` describes the menu itself. `Holds` covers the open book and the whole closing frame. It stays true until all book buttons held at closing are released. These are left mouse, Escape, Enter, keypad Enter and the bottom and right gamepad buttons. The guard works whether gameplay runs before or after the book's `Update`.
- The book saves the exact time scale, cursor lock and visibility, including an existing pause. Closing or disabling restores the time scale. If the browser needs another click to restore mouse look, the book shows a prompt once play resumes. Escape skips the immediate lock request. Waiting for that click leaves gameplay available. `Holds` covers the click and any time the button stays down. Keep the component enabled for this retry.
- Keep the number keys and menu key in the game's input code. Map 1–4 to `SpellList.Pick(0)` through `SpellList.Pick(3)`, clockwise from the top. Call `SpellBook.Open()` and return from gameplay input for that frame. Use `SpellBook.Close()` for an external dismissal. Both calls are static and safe to repeat.

## Using the book and wheel

- Click a category, then click **Choose spell**. Left and Right cycle through pages. Up and Down also reach **Close book**. Enter confirms and Escape closes.
- On a gamepad, use the D-pad or tilt the left stick once per page. Centre the stick to step again. The bottom face button confirms and the right face button closes. Hints follow the active input device. A refused pick leaves the learning hint visible.
- The game owns spell progression, casting and the `readyIn` countdown. Use `SpellList.Unlock(i)` for a new spell. Unlock effects wait for player control and the book to close. The UI assumes the supplied four entries, one per kind, with fixed names and descriptions. It reads the chosen index, unlock flags, colours and cooldowns live.
- Only remaining time is supplied. Each ring uses the largest value observed since the last zero. If the wheel first sees a cooldown partway through, it starts the ring there and still finishes at zero.

## Verification and limits

`python check.py` printed `OK, it compiles` after the last UI edit. A temporary copy used the same compiler inputs and redirected output to `new/.spell-check/` to preserve `out/`.

**Browser test on 27 December.** The assembled WebGPU game at `http://localhost:8131/#go=door` ran in a separate muted Edge profile at 1280 × 720. I saw the four slots, opened the book with T, navigated with the arrows, tried Enter on locked Aperis and returned to unlocked Restora. I closed the book, reopened it and chose Restora with the mouse. The mouse-look prompt appeared, a click recaptured the pointer, and W moved the student. See [the book](qa/door-book-1798373322653/book.jpg), [the locked page](qa/door-book-1798373322653/locked.jpg) and [movement](qa/door-book-1798373322653/moved.jpg).

The initial browser test timed out because the hidden loader still reported 97% after play began. A separate input pass in that same test window captured the screenshots above. During three ordinary left-click trials the median browser frame interval was 14 ms and the longest interval was 35 ms. These measurements do not establish the cost of actually rebuilding a bridge. The browser emitted audio metadata warnings during startup. Sound was muted.

**Source fix awaiting integration.** The location prompt showed through the input guide at the bottom of the book. The current SpellBook.cs adds an opaque strip behind the keyboard and gamepad guides in Awake. Copy that revision into the next game build. The browser screenshots show the earlier version. I did not run a Unity build or test the strip in play.

**Still untested** are 1920 × 1080 in play, real gamepad input, pause and cursor restoration on disable, unlocks during films, refusal animation timing, cooldowns, first-draw stalls in the book and per-frame allocations. Hold Escape or a face button through closing, then release and press again. Only the fresh press should reach gameplay. Check that recapturing the mouse does not also cast. Browser pointer lock depends on focus and permission.
