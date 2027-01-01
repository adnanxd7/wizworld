# The Quiet Core

A browser game for the Kanan AI Skill Academy: a desert canyon town in two looks: realistic (the normal one, on computers and phones) and drawn with flat colours and ink lines (Menu, Look). Separate from the WizWorld Unity game; nothing there is changed.

- Play it locally: `npx http-server game` and open the address, or use any static file host.
- The game's name, the three jobs with their word cards, the goals, the travellers' looks and all the talk are in `game/js/story.js`.
- `look.js` surfaces and light, `picture.js` ink lines and screen effects, `world.js` the place, `people.js` characters, `core.js` drones and machines, `main.js` controls and story, `sound.js` sound, `dust.js` particles.
- The realistic look: `real.js` surfaces, light and lens, `land.js` carves the rocks and trees at load, `humans.js` loads the people, `real/` holds the light worked out in advance and the ten people. The scripts that made `real/` are in `tools/` (Blender's Python module, and MakeHuman's free CC0 body data); their paths point to a scratch folder and need changing before use.
- Checks: `npm install`, then `node play.mjs` (plays the chapter start to finish), `node phone.mjs` (real loop, touch), `node mouse.mjs` (mouse look), `node resume.mjs` (saved games at every step), `node flicker.mjs move` (finds flicker), `node listen.mjs` (renders the music and every effect to WAV files and measures them), `node look.mjs` (shimmer, and switching looks with `SWITCH=1`), `node ppl.mjs out 0 1 idris` (portraits), `REAL=1 node shoot.mjs out.png '[[camera],[look at],{}]'` (pictures). They need Playwright.

Uses three.js 0.187.0 (MIT), body shapes from MakeHuman (CC0), and the fonts Mali and Atkinson Hyperlegible (SIL Open Font License).
