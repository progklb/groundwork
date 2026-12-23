import { bar, button, canvas, make, message, randomSeed } from '../ui.js';

const WIDTH = 54, HEIGHT = 34;
const COLOURS = [[-.3, '#1f5f8b'], [-.12, '#2b7fae'], [0, '#5bb5cf'], [.05, '#f3dfa2'], [.16, '#8cc152'], [.27, '#4f9a45'], [.37, '#8d8a86'], [9, '#ffffff']];

export default (place, island) => {
  let heights;
  const view = canvas(place, HEIGHT / WIDTH, 'An island grown from the seed', (c, width) => {
    const size = width / WIDTH;
    heights.forEach((height, i) => {
      c.fillStyle = COLOURS.find(([top]) => height < top)[1];
      c.fillRect((i % WIDTH) * size, Math.floor(i / WIDTH) * size, size + .6, size + .6);
    });
  });

  const seed = make('input', { type: 'number', min: 1, max: 999999, value: 42, ariaLabel: 'Seed' });
  const text = message();
  const grow = () => {
    const number = Math.trunc(+seed.value) % 1e9 || 0;
    heights = island.Heights(number, WIDTH, HEIGHT);
    text.textContent = `The island of ${island.Name(number)}. Seed ${number} always grows this one.`;
  };
  seed.oninput = grow;
  bar(place, text, make('label', {}, 'Seed ', seed), button('Another island', () => { seed.value = randomSeed(); grow(); }));
  grow();
  return view.stop;
};
