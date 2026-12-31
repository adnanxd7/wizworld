# Kanan Desert

A browser game for the Kanan AI Skill Academy: flat colours, ink lines, a desert canyon town. Separate from the WizWorld Unity game; nothing there is changed.

- Play it locally: `npx http-server game` and open the address, or use any static file host.
- The letters, the three machine instructions, the goals and all the talk are in `game/js/story.js`.
- `look.js` surfaces and light, `picture.js` ink lines and screen effects, `world.js` the place, `people.js` characters, `main.js` controls and story, `sound.js` sound, `dust.js` particles.
- Checks: `npm install`, then `node play.mjs` (plays the chapter start to finish), `node phone.mjs` (real loop, touch), `node shoot.mjs out.png '[[camera],[look at],{}]'` (pictures). They need Playwright.

Uses three.js 0.187.0 (MIT), and the fonts Mali and Atkinson Hyperlegible (SIL Open Font License).
