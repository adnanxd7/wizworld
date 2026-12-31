// The words and the lesson. Change the letters, the rules or the talk here; no other file needs to change.
export const LETTERS = [
  { from: 'Tara, new student', subject: 'Class tomorrow', body: 'Hi! What time does the class start tomorrow? I looked on the notice wall but could not find it.', to: 'Reply', why: 'Tara asked us a question, and we know the answer. So we reply.' },
  { from: 'Water Office', subject: 'Weekly notice', body: 'The water tank was cleaned on Tuesday. The water is fine to drink. You do not need to do anything.', to: 'Archive', why: 'Nothing to do and nobody is waiting. We keep it, in case we need it later.' },
  { from: 'Omar, wind tower', subject: 'Torn sail', body: 'Sail three is torn and the tower is slowing down. I need someone from the repair team up here today.', to: 'Forward', why: 'We cannot fix a sail. The repair team can, so the letter goes to them.' },
  { from: 'Library', subject: 'FYI: reading evening', body: 'The reading evening is on Friday at six. There will be tea and stories. Please tell us by noon if you are coming.', to: 'Reply', why: 'The title says "FYI", but the last line asks for an answer. Always read to the end.' },
];
// ---- the lesson: write instructions, test them, read the mistakes, fix them ----
export const CARDS = {
  job: { label: '1. What is the job?', one: true, cards: [['vague', 'Sort the mail.'], ['clear', 'Put each letter in one box: Reply, Archive or Forward.'], ['smart', 'Be very smart and do your best.']] },
  rules: { label: '2. Which rules does it need?', one: false, cards: [['ask', 'If someone asks us something: Reply.'], ['fyi', 'If the title says "FYI": Archive.'], ['team', 'If another team must act: Forward.'], ['none', 'If nothing is needed: Archive.'], ['long', 'If the letter is long: Archive.']] },
  unsure: { label: '3. What if it is not sure?', one: true, cards: [['guess', 'Make a quick guess.'], ['person', 'Ask a person.']] },
};
export const TESTS = [
  { name: 'Bela asks where to pay the fees', kind: 'ask', to: 'Reply', good: 'Bela gets an answer.' },
  { name: 'Notice: the gate was painted blue', kind: 'none', to: 'Archive', good: 'Kept. Nothing to do.' },
  { name: 'Three pages about a broken lamp', kind: 'team', long: true, to: 'Forward', good: 'The repair team has it.' },
  { name: 'FYI: school trip. Are you coming?', kind: 'ask', fyi: true, to: 'Reply', good: 'It read to the end and saw the question.' },
  { name: 'A letter washed out by rain', kind: 'unclear', to: 'Ask a person', good: 'It did not pretend to know.' },
];
/** Follows the player's instructions word for word, as the machine would. Returns what happened to each test letter. */
export function follow(plan) {
  const has = r => plan.rules.has(r), rule = { ask: 'questions', team: 'work for another team', none: 'letters that need nothing' };
  const out = TESTS.map(t => {
    if (plan.job !== 'clear') return t.to === 'Archive' ? ['Archive', true, 'Right, but only by luck.'] : ['Archive', false, 'It does not know the three boxes, so everything goes in one.'];
    if (t.fyi && has('fyi')) return ['Archive', false, 'Your "FYI" rule caught it, but the last line was a question.'];
    if (t.long && has('long')) return ['Archive', false, 'Your "long letter" rule caught it. Long does not mean finished.'];
    if (t.kind === 'unclear') return plan.unsure === 'person' ? [t.to, true, t.good] : ['Archive', false, plan.unsure === 'guess' ? 'It guessed. Now nobody will ever read it.' : 'You did not say what to do when it is not sure.'];
    if (has(t.kind)) return [t.to, true, t.good];
    return plan.unsure === 'person' ? ['Ask a person', false, `Safe, but slow. It has no rule for ${rule[t.kind]}.`] : [t.kind === 'none' ? 'Forward' : 'Archive', false, `It has no rule for ${rule[t.kind]}, so it guessed.`];
  }), n = out.filter(o => o[1]).length;
  const note = n === TESTS.length ? 'You said what the job is, gave a rule for each kind of letter, and told it when to ask for help.' : plan.job !== 'clear' ? 'Start with the job. Which words tell the machine about the three boxes?' : 'The machine did exactly what your words said. Read why each letter went wrong, then change the words.';
  return { out: out.map((o, i) => [TESTS[i].name, ...o]), n, good: n === TESTS.length, note };
}
// The second half of the skill: check what the machine writes.
export const CHECK = {
  fact: 'Notice wall: Pay the fees at window 4, before noon on Thursday.', draft: 'Dear Bela, please pay the fees at window 4, before noon on Friday. Kind regards, the Mail Hall.',
  ask: 'Which part of the letter is wrong?', options: ['Window 4', 'Before noon', 'Friday', 'Nothing is wrong'], right: 2,
  no: 'Look again. Compare each part of the letter with the notice wall.', yes: 'Friday! The wall says Thursday. The letter sounded sure of itself, but it was wrong. Always check facts before you send.',
};
export const GOALS = { walk: 'Walk down to the town. Pick up lost letters', hall: 'Find the Mail Hall: follow the blue sign', clerk: 'Talk to Mira at the desk', sort: 'Choose the right box', sorter: 'Teach the AI Mail Sorter', balcony: 'Go out to the balcony', free: 'Look around the town' };
const K = 'Kanan', M = 'Mira';
export const TALK = {
  start: [[K, 'Wait! Did you catch any of those letters?'], [K, 'They belong to our town. There is a new AI sorter in the Mail Hall, and it puts every letter in the wrong place. Now they blow out here.'], [K, 'The machine is not broken. Nobody has learned how to talk to it yet.']],
  what: [[K, 'A machine that reads letters and sorts them. It is very fast. But it can only follow the words you give it.']],
  go: [[K, 'Then let us go down. I will fly beside you!']],
  gate: [[K, 'This is the square. The Mail Hall is the big round roof on the right.']],
  clerk: [[M, 'Every letter needs one of three things. Reply if they ask us something. Forward if another team must act. Archive if there is nothing to do.'], [M, 'Try four letters by hand first. You cannot teach a machine a job that you do not understand.']],
  letters: [[M, 'You found some of our lost letters! Thank you.']], noletters: [[M, 'You came! The mail has been in a mess since morning.']],
  sorted: [[M, 'That is how I do it too.'], [M, 'Now the AI sorter, across the hall. This morning someone told it only "Sort the mail", and you saw what happened. Go and write better instructions.']],
  taught: [[K, 'It works! Look at the letters go!'], [K, 'Come out to the balcony. The sun is going down.']],
  balcony: [['Idris', 'I heard the pipes start up again. Was that you?'], ['Idris', 'Most people tell a machine "sort the mail" and then get angry with it. You told it what to do, tested it, and checked its work.'], ['Idris', 'That is the first skill of the academy: clear instructions, then a careful check. The next one waits in the wind tower. But that is for another day.']],
};
export const PEOPLE = {
  stall: ['Noor', ['Stamps, string, paper! The Mail Hall is that way, past the little pool.', 'A tip for you: before you ask an AI for help, say who will read the answer. It changes everything.']],
  pair: ['Sami', ['We are talking about the wind tower. Its sails give power to the whole town.', 'My friend asked an AI for a poem and it was dull. Then they said "make it funny, four lines, for my grandmother". Much better!']],
  carrier: ['Dev', ['Careful, heavy boxes!', 'I check every label, even when the machine printed it. Machines make mistakes too.']],
  clerk: ['Mira', ['The three boxes are further along this wall, under the big sign.']], clerkDone: ['Mira', ['Thank you. I may even get a cup of tea today.']], idris: ['Idris', ['The canyon is best at this hour.']],
};
export const FILM = [[.8, 5.8, 'Far out in the red desert, letters keep a small town alive.'], [7, 11.2, 'This morning, the wind is full of lost ones.']];
