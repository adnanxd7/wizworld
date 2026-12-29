# Your job: the spell display and the spell menu for WizWorld

WizWorld is a third-person 3D fantasy adventure in Unity 6.7 (URP, C#), played in a browser (WebGPU). Another developer builds the scenes at the same time. You write two new parts that they will plug in.

## Rules
- Work only inside this folder. Write only into `new/`. Never change, move or delete anything outside it.
- Do not open, print or copy anything in `../_tools`. It holds private things. You do not need it.
- Do not start Unity, the game, or any build. The other developer is using Unity.
- No downloads and no packages. Draw everything with Unity UI (`UnityEngine.UI`), made in code.
- Original designs only: no names, symbols or pictures from other games or films. No pointed hats or stars, no gore.
- `for_reading/` holds copies of the game code you touch. Do not edit those copies.

## Build these two files
1. `new/SpellBar.cs`: a MonoBehaviour that draws a round display, bottom right.
   - Four places in a circle with the numbers 1 to 4. The chosen spell is larger and glows in its own colour. Locked ones are dark with a small lock.
   - Simple original symbols drawn in code: Restora joins two halves, Aperis opens a ring, Impulsa is a push outward, Aegira is a shield arc.
   - A short, soft movement when the choice changes, a small shake when a locked spell is refused, and a clear moment when a spell is unlocked. `readyIn` above 0 shows as a ring that fills up.
   - Fades out while `Player.I` is null or has no control (films, talks).
2. `new/SpellBook.cs`: a MonoBehaviour for the spell menu, with `Open()`, `Close()` and `static bool IsOpen`.
   - Four categories (`SpellList.Kind`). Unlocked spells show what they do; locked spells show how to earn them. Both must be easy to tell apart without relying on colour alone.
   - Works with mouse, and with keys (arrows and Enter). Frees the mouse pointer while open and gives it back afterwards. Pauses the game with `Time.timeScale` and always restores the earlier value.
   - Animations use unscaled time, because the game is paused.

Both read and change spells only through `for_reading/SpellList.cs`. The other developer reads keys 1 to 4 and the key that opens the menu, and calls `SpellList.Pick(i)` and `SpellBook.Open()`. Do not read those keys yourself.

## Look
Dark, quiet, elegant, like an old illuminated book: ink blue-black, warm parchment, thin gold lines. Title font Cinzel, text font Alegreya Sans, handed in as `public Font title, text;`. Layout for 1920 x 1080 with a CanvasScaler, readable at 1280 x 720. Plain, short English.

## Speed
The browser freezes when something new is first drawn. So make all objects, textures and materials once in `Awake`, use only the standard UI material, create nothing while playing, and allocate nothing in `Update`.

## Check and finish
- Run `python check.py` until it prints `OK, it compiles`.
- Write `new/NOTES.md`: how to add both to the scene, what you could not test, and anything unsure. Say plainly what is untested.
