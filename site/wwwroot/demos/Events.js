import { bar, button, make, message, toggle } from '../ui.js';

const NEWS = ['A goblin falls', 'The dragon wakes', 'A door opens'];
const HEARS = ['Goblins', 'Doors', 'All battle news', 'Everything'];

export default (place, bus) => {
  const names = bus.Names(), rows = make('ul', { className: 'stall' }), text = message('Make something happen, and see who hears it. Nobody knows about anybody else.');
  const lamps = names.map((name, i) => {
    const lamp = make('i', { className: 'lamp' });
    const listens = toggle('Listening', bus.Listens(i), () => bus.Toggle(i));
    listens.ariaLabel = `${name} is listening`;
    rows.append(make('li', {}, make('div', {}, make('b', { textContent: name }), make('small', { textContent: 'Hears: ' + HEARS[i].toLowerCase() })), lamp, listens));
    return lamp;
  });
  bar(place, text, ...NEWS.map((news, i) => button(news, () => {
    const heard = bus.Publish(i);
    text.textContent = `${news}. ${heard.length ? `Heard by: ${heard.join(', ').toLowerCase()}.` : 'Nobody is listening.'}`;
    lamps.forEach((lamp, k) => {
      const lit = heard.includes(names[k]);
      lamp.getAnimations().forEach(a => a.cancel());
      if (lit) lamp.animate([{ background: '#ffd23f', boxShadow: '0 0 26px 8px #ffd23f' }, { background: '#ffffff24', boxShadow: '0 0 0 0 #ffd23f00' }], { duration: 1600, easing: 'ease-out' });
    });
  })));
  place.append(rows);
};
