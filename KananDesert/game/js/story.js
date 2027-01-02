// The words and the lesson. Change the name, the instructions or the talk here; no other file needs to change.
export const NAME = 'The Quiet Core', CHAPTER = 'Chapter 1: First words';

// The four parts of a good instruction. The player finds them as lost memory shards on the way down.
export const SHARDS = [['Goal', 'say exactly what should be done'], ['Context', 'say what the AI cannot know'], ['Limits', 'say what it must not do, and when to stop'], ['Example', 'show what you mean']];

// ---- the lesson: write an instruction, watch the drones follow it word for word, fix the words ----
// Each job has parts, and each part has cards: [id, words]. `good` is the plan that works. `why` explains what the player just saw.
export const JOBS = {
  tree: {
    title: 'Tell Dot what to do', to: 'Dot', send: 'Send it to Dot', good: { goal: 'tree', limit: 'wet' },
    parts: { goal: ['Goal: what should Dot do?', [['some', 'Do something useful with water.'], ['plant', 'Water the plant.'], ['tree', 'Water the big tree next to the pool.']]], limit: ['Limit: when should Dot stop?', [['little', 'Use a little water.'], ['wet', 'Stop when the soil is wet.'], ['on', 'Keep going.']]] },
    why: { some: '"Something useful" can be anything. Dot chose me. Now I am clean, and the tree is still dry.', plant: 'There are many plants here. You said "the plant", so Dot took the first one it saw. Which plant do you mean?', little: 'How much is "a little"? For Dot, it was four drops. Give it something it can check.', on: 'Dot had no reason to stop, so it did not stop. When is the job finished?' },
    blank: { limit: 'You did not say when to stop, so Dot did not stop. When is the job finished?' },
    yes: 'The right tree, and it stopped at the right time. You gave Dot a clear goal and a limit!',
  },
  cell: {
    title: 'Tell Dot what to bring', to: 'Dot', send: 'Send it to Dot', good: { limit: 'slow', goal: 'blue' },
    parts: { goal: ['Goal and context: which power cell?', [['any', 'Bring a cell to the Core.'], ['blue', 'Bring the blue cell to the Core. It is the only full one.'], ['best', 'Bring the best cell to the Core.']]], limit: ['Limit: how should Dot fly?', [['fast', 'Go as fast as you can.'], ['care', 'Be careful!!!'], ['slow', 'Fly slowly, and go around people.']]] },
    why: { any: 'You said "a cell". Dot brought a cell. It cannot know that the grey one is empty. You know it, so you have to say it.', best: 'What is "best"? Dot took the biggest one. The biggest one is cracked. You know which cell is full. Dot does not.', fast: 'Fast is what you asked for, and fast is what you got. Poor Dev!', care: 'Careful of what? Dot was so careful that it did not dare to move. Say what "careful" looks like.' },
    blank: { limit: 'You did not say how to fly, so Dot took the shortest way. Straight through poor Dev!' },
    yes: 'Dot did not know which cell was full until you told it. That is context!',
  },
  lights: {
    title: 'Give the Core its instructions', to: 'the Core', send: 'Send it to the Core', good: { goal: 'row', context: 'under', limit: 'crate', example: 'like' },
    parts: {
      goal: ['Goal', [['nice', 'Make the hall beautiful tonight.'], ['row', 'Hang eight lanterns in a row along the middle of the hall.']]],
      context: ['Context', [['under', 'People will walk under them.'], ['old', 'The hall is very old.']]],
      limit: ['Limit', [['quick', 'Take anything that glows.'], ['crate', 'Only take lanterns from the crate.']]],
      example: ['Example', [['pattern', 'Make a pattern with the colours.'], ['like', 'Colours like this: gold, green, gold, green.']]],
    },
    why: { nice: 'Every drone has its own idea of "beautiful". Tell them what you want to see: how many lanterns, and where.', old: 'Ouch! They hang at the height of my head. The drones did not know that people walk here.', quick: 'Put me down! I glow a little, and "anything that glows" means me too. Say what they may take.', pattern: 'Four and four. That is a pattern too, but not the one we want. It is easier to show it than to explain it.' },
    blank: { goal: 'You did not say what to do, so they did a bit of everything.', context: 'Ouch! They hang at the height of my head. You did not say that people walk here.', limit: 'Put me down! You did not say what they may take, so they took me too.', example: 'Four and four. You did not show which colours go where.' },
    yes: 'A goal, some context, a limit and an example. Eight drones, and not one of them had to guess!',
  },
};
/** The plan in words, as the drones receive it. */
export const wordsOf = (job, plan) => Object.entries(JOBS[job].parts).map(([k, [, cards]]) => cards.find(c => c[0] === plan[k])?.[1]).filter(Boolean).join(' ');
/** The parts of the plan that will go wrong, in the order the player should fix them. */
export const faults = (job, plan) => Object.keys(JOBS[job].good).filter(k => plan[k] !== JOBS[job].good[k]);

// ---- the last step: the Core sounds sure about three things. One of them is wrong, and the player can see it. ----
export const CLAIMS = [
  { id: 'lanterns', say: 'Eight lanterns are up: four gold, four green.', look: 'Count the lanterns', ask: 'The Core says: "Eight lanterns are up: four gold, four green."', right: true, yes: 'Yes, that is what I count too.', no: 'Count again. Gold, green, gold, green...' },
  { id: 'cell', say: 'The blue cell is in its socket.', look: 'Look at the socket', ask: 'The Core says: "The blue cell is in its socket."', right: true, yes: 'Yes, there it is. Blue, and full.', no: 'Look at the socket again. What colour is the cell?' },
  { id: 'balcony', say: 'Nobody is on the balcony, so I will lock the gate for the night.', look: 'Look at the balcony', ask: 'The Core says: "Nobody is on the balcony."', right: false, yes: 'Wrong! Idris is out there. The Core almost locked Idris out for the night.', no: 'Look outside again. Who is standing at the rail?' },
];
export const GOALS = { walk: 'Walk down to the town. Pick up the memory shards', tree: 'Find the lost drone by the pool', hall: 'Find the Core Hall on the right', mira: 'Talk to Mira at the desk', cell: 'Tell Dot which power cell to bring', lights: 'Give the Core its instructions', check: 'Check what the Core says', balcony: 'Go out to the balcony', free: 'Look around the town' };
export const GUIDE = 'AI Skill Academy'; // the little blue flyer's name
const K = GUIDE, M = 'Mira', C = 'The Core', D = 'Dot';
export const TALK = {
  start: [[K, 'Hey, you! Over here. I am AI Skill Academy, the little blue flyer next to you. I am your guide.'], [K, 'Did you see that? Those were our drones!'], [K, 'The AI Core runs this whole town. Last night a storm wiped its memory. Now it is quiet, and the drones do not know what to do.'], [K, 'They still listen. But they do exactly what you say, word for word.']],
  what: [[K, 'It is the AI that looks after our town. It is quick and strong, but it cannot read minds. It only has the words that you give it.']],
  go: [[K, 'Then come on! Look out for memory shards on the way. The storm blew them all over the sand.']],
  gate: [[K, 'This is the square. See that drone going in circles by the pool? That is Dot. Let us try a few words on it.']],
  tree: [[D, 'Bzz. Dot is ready. Dot has no instructions. Dot is... going in circles.'], [K, 'The big tree has had no water since the storm. Tell Dot what to do, and watch what happens.']],
  treeDone: [[D, 'Bzz! Dot likes clear words. Dot will come with you.'], [K, 'Now to the Core Hall. It is the big round roof on the right.']],
  mira: [[M, 'You taught that drone to water a tree? In one morning? Then I need you.'], [M, 'The Core has no power. There are three cells on the bench over there. The grey one is empty. The orange one is big, but it is cracked. The blue one is full.'], [M, 'I am too busy to fly a drone. Can you ask yours to bring the right one?']],
  shards: [[M, 'And you found some memory shards. Each one is a part of a good instruction. You will need all four.']],
  cellDone: [[C, 'Power is back. Hello. I have eight drones and no instructions. What should I do?'], [M, 'It is awake! Tonight is the lantern evening. Go to the screen in front of the Core, and tell it what we need.']],
  report: [[C, 'The job is done. Here is my report. Eight lanterns are up: four gold, four green. The blue cell is in its socket. Nobody is on the balcony, so I will lock the gate for the night.'], [K, 'It sounds very sure. But did it really look? Let us check all three with our own eyes.']],
  checked: [[C, 'You are right. I did not look. I guessed, and I said it as if I knew. Thank you for checking.'], [K, 'It sounded just as sure about the wrong one as about the right ones. That is why we always check!'], [K, 'Come out to the balcony. The sun is going down.']],
  balcony: [['Idris', 'The lights are back, and the gate is open. Was that you?'], ['Idris', 'Most people say "make it nice" to a machine, and then they are angry with it. You told it what you want, what it could not know, where to stop, and what it should look like.'], ['Idris', 'And then you checked. That is the first skill of the academy. The next one waits in the wind tower, but that is for another day.']],
};
export const PEOPLE = {
  stall: ['Noor', ['Spare parts, solar tiles, good wire! The Core Hall is across the square, on the right.', 'I told a drone to "clean up". It put my whole stall on the roof. Now I say what goes where.']],
  pair: ['Sami', ['The sails up there give power to the whole town.', 'My friend asked an AI for a poem, and it was dull. Then they said: funny, four lines, for my grandmother. Much better!']],
  carrier: ['Dev', ['Mind your head! The drones fly low today.', 'I check every label, even when a machine printed it. Machines can be sure and still be wrong.']],
  clerk: ['Mira', ['Use the drone. The cells are on the bench across from the Core.']], clerkDone: ['Mira', ['Thank you. The town sounds alive again.']], idris: ['Idris', ['The canyon is best at this hour.']],
};
export const FILM = [[.8, 5.8, 'Far out in the red desert, one quiet AI looks after a small town.'], [7, 11.2, 'Last night, a storm took its memory.']];
export const SKILLS = ['Say the goal exactly: what, how many, where.', 'Give context: tell it what it cannot know.', 'Set limits: what it may not do, and when to stop.', 'Show an example when words are not enough.', 'Watch what it does, and fix your words.', 'Check what it tells you, even when it sounds sure.'];
// How the traveller can look. The first one is ready when the game starts.
export const LOOKS = [
  { name: 'Dune', dot: '#f3e4c9', o: { hairStyle: 'short', top: 0x3f4c8c, cape: 0xf3e4c9, bag: 0x8c9468, height: 1.03 } },
  { name: 'Sky', dot: '#8fb4d6', o: { hairStyle: 'bob', skin: 0xc08258, hair: 0x4a2c28, top: 0xf0dfc4, cape: 0x8fb4d6, legs: 0x5b4a62, bag: 0xb9543c } },
  { name: 'Moss', dot: '#9aa866', o: { hairStyle: 'bun', skin: 0x8a5236, top: 0xe8b48a, cape: 0x9aa866, legs: 0x5a4a44, bag: 0x46518f } },
  { name: 'Clay', dot: '#cf6d4c', o: { hairStyle: 'cap', cap: 0x3f4a86, skin: 0x9a5c3c, top: 0x5a74b8, cape: 0xcf6d4c, legs: 0xd8bd97, bag: 0x8c9468, height: 1.02 } },
];
