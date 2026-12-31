// The words and the lesson. Change the letters, the rules or the talk here; no other file needs to change.
export const LETTERS = [
  { from: 'Tara, new student', subject: 'Class tomorrow', body: 'Hi! What time does the class start tomorrow? I looked on the notice wall but could not find it.', to: 'Reply', why: 'Tara asked us a question, and we know the answer. So we reply.' },
  { from: 'Water Office', subject: 'Weekly notice', body: 'The water tank was cleaned on Tuesday. The water is fine to drink. You do not need to do anything.', to: 'Archive', why: 'Nothing to do and nobody is waiting. We keep it, in case we need it later.' },
  { from: 'Omar, wind tower', subject: 'Torn sail', body: 'Sail three is torn and the tower is slowing down. I need someone from the repair team up here today.', to: 'Forward', why: 'We cannot fix a sail. The repair team can, so the letter goes to them.' },
  { from: 'Library', subject: 'FYI: reading evening', body: 'The reading evening is on Friday at six. There will be tea and stories. Please tell us by noon if you are coming.', to: 'Reply', why: 'The title says "FYI", but the last line asks for an answer. Always read to the end.' },
];
export const RULES = [
  { text: 'Sort the mail.', good: false, note: 'The machine had to guess what "sort" means, so it put everything in one box.', out: [['Bela asks where to pay fees', 'Archive', false, 'Bela is still waiting for an answer.'], ['Notice: gate painted blue', 'Archive', true, 'Right, but only by luck.'], ['Lamp broken near the stairs', 'Archive', false, 'The repair team never heard about it.']] },
  { text: 'Forward every letter that has a problem in it.', good: false, note: 'This covers one kind of letter. The machine had no rule for the others.', out: [['Bela asks where to pay fees', 'Forward', false, 'It went to the repair team, who cannot help.'], ['Notice: gate painted blue', 'Archive', true, 'No problem in it, so it was kept.'], ['Lamp broken near the stairs', 'Forward', true, 'The repair team has it.']] },
  { text: 'If someone asks us something, reply. If another team must act, forward it to them. If nothing is needed, archive it. If you are not sure, ask a person.', good: true, note: 'You told it what to do, when to do it, and what to do when it is not sure.', out: [['Bela asks where to pay fees', 'Reply', true, 'Bela has an answer.'], ['Notice: gate painted blue', 'Archive', true, 'Kept, nothing to do.'], ['Lamp broken near the stairs', 'Forward', true, 'The repair team has it.']] },
];
export const GOALS = { walk: 'Walk down to the town', hall: 'Find the Mail Hall: follow the blue sign', clerk: 'Talk to Mira at the desk', sort: 'Put the letter in the right box', sorter: 'Teach the AI Mail Sorter', balcony: 'Go out to the balcony', free: 'Look around the town' };
const K = 'Kanan', M = 'Mira';
export const TALK = {
  start: [[K, 'There it is! The academy town. I will fly beside you.'], [K, 'They need help in the Mail Hall today. Let us go down and see.']],
  gate: [[K, 'This is the square. The Mail Hall is the big round roof on the right.']],
  clerk: [[M, 'You came! The mail has been piling up since morning.'], [M, 'Every letter needs one of three things. Reply if they ask us something. Forward if another team must act. Archive if there is nothing to do.'], [M, 'Try four letters by hand first. You cannot teach a machine a job that you do not understand.']],
  sorted: [[M, 'That is how I do it too.'], [M, 'Now the big machine across the hall. It is an AI sorter. It is quick, but it only knows what you tell it. Go and give it instructions.']],
  taught: [[K, 'It works! Look at the letters go!'], [K, 'Come out to the balcony. The sun is going down.']],
  balcony: [['Idris', 'I heard the pipes start up again. Was that you?'], ['Idris', 'Most people tell a machine "sort the mail" and then get angry with it. You told it what to do, when, and when to ask for help.'], ['Idris', 'That is the first skill of the academy: clear instructions. The next one waits in the wind tower. But that is for another day.']],
};
export const PEOPLE = {
  stall: ['Noor', ['Stamps, string, paper! The Mail Hall is that way, past the little pool.', 'A tip for you: before you ask an AI for help, say who will read the answer. It changes everything.']],
  pair: ['Sami', ['We are talking about the wind tower. Its sails give power to the whole town.', 'My friend asked an AI for a poem and it was dull. Then they said "make it funny, four lines, for my grandmother". Much better!']],
  carrier: ['Dev', ['Careful, heavy boxes!', 'I check every label, even when the machine printed it. Machines make mistakes too.']],
  clerk: ['Mira', ['The three boxes are further along this wall, under the big sign.']], clerkDone: ['Mira', ['Thank you. I may even get a cup of tea today.']], idris: ['Idris', ['The canyon is best at this hour.']],
};
