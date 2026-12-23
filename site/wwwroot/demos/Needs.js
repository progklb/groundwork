import { bar, button, loop, make, message, meters } from '../ui.js';

const MOLE = `<svg viewBox="0 0 600 220" role="img" aria-label="Your mole"><path d="M0 0h600v220H0Z" fill="#7a4a1e"/><path d="M70 220C80 60 200 20 300 20s220 40 230 200Z" fill="#4a2a18"/><path d="M0 200h600v20H0Z" fill="#5a3413"/>
  <g id="body"><path d="M224 204c-10-96 20-150 76-150s86 54 76 150Z" fill="#6d5a78"/><path d="M252 204c-6-50 16-76 48-76s54 26 48 76Z" fill="#8f7b9a"/><path d="M262 60c4-30 72-30 76 0l8 10H254Z" fill="#ffd23f"/>
  <circle cx="276" cy="92" r="7" fill="#1d0f22"/><circle cx="324" cy="92" r="7" fill="#1d0f22"/><ellipse cx="300" cy="106" rx="13" ry="9" fill="#ff7b8f"/><path id="mouth" fill="none" stroke="#1d0f22" stroke-width="4" stroke-linecap="round"/>
  <path d="M226 160c-24 2-34 16-30 30M374 160c24 2 34 16 30 30" fill="none" stroke="#ff9fae" stroke-width="13" stroke-linecap="round"/></g></svg>`;
const GIFTS = ['Give a worm', 'Light a fire', 'Say hello'];
const WANTS = ['would love a worm', 'is feeling the cold', 'could use a friend'];

export default (place, mole) => {
  place.insertAdjacentHTML('beforeend', MOLE);
  mole.Start();
  const names = mole.Names(), holder = make('div'), text = message();
  holder.style.paddingTop = '12px';
  place.append(holder);
  const bars = meters(holder, [...names, 'Wellbeing'], ['#ff9d3f', '#ff7b8f', '#7ff0e2', '#b6f09c']);
  bar(place, text, ...GIFTS.map((gift, i) => button(gift, () => mole.Give(i))));
  const mouth = place.querySelector('#mouth');

  return loop(seconds => {
    const [wellbeing, harmed, urgent, ...needs] = mole.Tick(seconds);
    bars.show([...names.map((_, i) => needs[i * 2]), wellbeing], urgent);
    const says = harmed ? 'Your mole is suffering. Help!' : needs[urgent * 2] > .7 ? 'Your mole has all it needs.' : `Your mole ${WANTS[urgent]}.`;
    if (text.textContent !== says) text.textContent = says;
    const smile = (wellbeing - .4) * 26;
    mouth.setAttribute('d', `M286 ${122 - smile * .3}Q300 ${122 + smile} 314 ${122 - smile * .3}`);
  });
};
