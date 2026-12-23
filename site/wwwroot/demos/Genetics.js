import { bug } from '../art.js';
import { bar, button, make, message, randomSeed } from '../ui.js';

const GENES = 4;

function beetle([hue, size, spots, legs]) {
  const colour = Math.round(hue * 330), scale = .5 + size * .42, at = 60 - 50 * scale;
  return `<svg viewBox="0 0 120 120" aria-hidden="true">${bug(at, at, scale, `hsl(${colour} 85% 62%)`, `hsl(${colour} 70% 48%)`, { spots: Math.round(spots * 3), legs })}</svg>`;
}

const describe = ([, size, spots, legs]) => `${size > .5 ? 'big' : 'small'}, ${Math.round(spots * 3) * 2} spots, ${legs > .5 ? 'long' : 'short'} legs`;

export default (place, nest) => {
  let generation = 1, chosen = [];
  const parents = make('div', { className: 'beetles two' }), young = make('div', { className: 'beetles' }), text = message();
  const breed = button('Breed these two', () => { nest.Choose(...chosen); generation++; show(); });

  function show() {
    const looks = nest.Looks(), beetles = Array.from({ length: looks.length / GENES }, (_, i) => looks.slice(i * GENES, (i + 1) * GENES));
    chosen = [];
    parents.innerHTML = beetles.slice(0, 2).map(b => `<div>${beetle(b)}</div>`).join('');
    young.replaceChildren(...beetles.slice(2).map((b, i) => {
      const pick = make('button', { type: 'button', innerHTML: beetle(b), ariaLabel: `Young beetle ${i + 1}: ${describe(b)}` });
      pick.setAttribute('aria-pressed', false);
      pick.onclick = () => {
        chosen = chosen.includes(i) ? chosen.filter(n => n !== i) : [...chosen, i].slice(-2);
        [...young.children].forEach((other, n) => other.setAttribute('aria-pressed', chosen.includes(n)));
        tell();
      };
      return pick;
    }));
    tell();
  }
  function tell() {
    breed.disabled = chosen.length < 2;
    text.textContent = chosen.length < 2 ? `Generation ${generation}: two parents, and their eight young. Pick ${chosen.length ? 'one more' : 'two of the young'}.` : 'A lovely couple.';
  }

  parents.style.paddingTop = '16px';
  place.append(parents, young);
  bar(place, text, breed, button('More young', () => { nest.Breed(); show(); }), button('New parents', () => { nest.Start(randomSeed()); generation = 1; show(); }));
  nest.Start(randomSeed());
  show();
};
