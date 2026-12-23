import { bug } from '../art.js';
import { bar, button, choice, message, randomSeed } from '../ui.js';

const GROUNDS = [['Grass', [.38, .59, .33]], ['Clay', [.84, .47, .24]], ['Slate', [.27, .36, .59]]];
const PLACES = Array.from({ length: 24 }, (_, i) => [14 + i % 8 * 72 + Math.random() * 14, 16 + Math.floor(i / 8) * 104 + Math.random() * 16]);
const css = (colour, dim = 1) => `rgb(${colour.map(part => Math.round(part * dim * 255))})`;

export default (place, beetles) => {
  let ground = GROUNDS[0][1];
  const field = document.createElementNS('http://www.w3.org/2000/svg', 'svg'), text = message();
  field.setAttribute('viewBox', '0 0 600 330');
  field.setAttribute('role', 'img');
  field.setAttribute('aria-label', 'Beetles on the ground');

  function show() {
    const shells = beetles.Shells();
    field.innerHTML = `<rect width="600" height="330" fill="${css(ground)}"/>` + PLACES.map((at, i) => {
      const shell = shells.slice(i * 3, i * 3 + 3);
      return bug(...at, .68, css(shell), css(shell, .82));
    }).join('');
    text.textContent = `Generation ${beetles.Generation()}. The beetles are ${Math.round(beetles.Hidden(...ground) * 100)}% hidden. The best hidden have the most young.`;
  }
  const breed = times => () => { for (let i = 0; i < times; i++) beetles.Next(...ground); show(); };

  place.append(field);
  bar(place, text, button('Next generation', breed(1)), button('Ten more', breed(10)), button('Start again', () => { beetles.Start(randomSeed()); show(); }));
  bar(place, choice('Ground', GROUNDS.map(g => g[0]), 0, chosen => { ground = GROUNDS[chosen][1]; show(); }));
  beetles.Start(randomSeed());
  show();
};
