// Assemble the stand-alone cover without converting the lettering to pixels.
import fs from 'node:fs';
import path from 'node:path';
const root = path.resolve(import.meta.dirname, process.argv[2]==='wand'?'../flight':'../encounter');
const read = (name, encoding) => fs.readFileSync(path.join(root,name),encoding);
const logo = read('kanan-opening.svg','utf8').split(/<svg[^>]*>/)[1].split('</svg>')[0];
const plate = read('flight.png','base64');
const layout = read('cover-layout.svg.in','utf8');
const svg = layout.replace('{{opening}}',logo).replace('flight.png','data:image/png;base64,'+plate);
fs.writeFileSync(path.join(root,'the-words-we-wield.svg'),svg);

