# The Quiet Core

A browser game for the Kanan AI Skill Academy: flat colours, ink lines, a desert canyon town. Separate from the WizWorld Unity game; nothing there is changed.

- Play it locally: `npx http-server game` and open the address, or use any static file host.
- The game's name, the three jobs with their word cards, the goals, the travellers' looks and all the talk are in `game/js/story.js`.
- `look.js` surfaces and light, `picture.js` ink lines and screen effects, `world.js` the place, `people.js` characters, `core.js` drones and machines, `main.js` controls and story, `sound.js` sound, `dust.js` particles.
- Checks: `npm install`, then `node play.mjs` (plays the chapter start to finish), `node phone.mjs` (real loop, touch), `node mouse.mjs` (mouse look), `node resume.mjs` (saved games at every step), `node flicker.mjs move` (finds flicker), `node listen.mjs` (renders the music and every effect to WAV files and measures them), `node shoot.mjs out.png '[[camera],[look at],{}]'` (pictures). They need Playwright.

Uses three.js 0.187.0 (MIT), and the fonts Mali and Atkinson Hyperlegible (SIL Open Font License).
