import { bar, button, choice, make, message } from '../ui.js';

const COUNT = 12;
const KINDS = ['Elves', 'Goblins', 'Taverns', 'Swords', 'Your own'];
const STARS = 'Altair, Antares, Arcturus, Bellatrix, Betelgeuse, Canopus, Capella, Castor, Deneb, Mira, Mizar, Pollux, Procyon, Regulus, Rigel, Sirius, Spica, Vega';

export default (place, names) => {
  let kind = 0, memory = 2;
  const list = make('ul', { className: 'names' }), text = message();
  const examples = make('textarea', { value: STARS, rows: 4, ariaLabel: 'Names to imitate', spellcheck: false });
  const closeness = choice('How close to the examples', ['Wild', 'Similar', 'Close'], 1, chosen => { memory = chosen + 1; show(); });
  const own = make('div', {});
  bar(own, make('label', { className: 'slider' }, 'Type some names, and it invents more like them', examples), closeness);

  function show() {
    const isOwn = kind === KINDS.length - 1;
    own.hidden = !isOwn;
    const invented = isOwn ? names.Imitate(examples.value, memory, COUNT) : names.Invent(kind, COUNT);
    list.replaceChildren(...invented.map(name => make('li', { textContent: name })));
    text.textContent = !invented.length ? 'Type at least one name.' : isOwn ? 'It learned which letters tend to follow each other.' : 'Put together from a few rules, and never the same one twice.';
  }

  examples.oninput = show;
  place.append(list);
  bar(place, text, choice('What to name', KINDS, 0, chosen => { kind = chosen; show(); }), button('More', show));
  place.append(own);
  show();
};
