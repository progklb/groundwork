import { bar, button, canvas, message, within } from '../ui.js';

const PETALS = ['#ff7b8f', '#ffd23f', '#c79bff', '#ffffff'];

function flower(c, x, y, kind, size) {
  c.strokeStyle = '#1d5a34';
  c.lineWidth = size * .22;
  c.beginPath();
  c.moveTo(x, y);
  c.lineTo(x, y + size * 1.5);
  c.stroke();
  c.fillStyle = PETALS[kind];
  for (let i = 0; i < 6; i++) {
    c.beginPath();
    c.arc(x + Math.cos(i * Math.PI / 3) * size * .58, y + Math.sin(i * Math.PI / 3) * size * .58, size * .42, 0, 7);
    c.fill();
  }
  c.fillStyle = kind === 1 ? '#a8552f' : '#f2a41f';
  c.beginPath();
  c.arc(x, y, size * .4, 0, 7);
  c.fill();
}

export default (place, garden) => {
  let plants, next = 0;
  const refresh = () => {
    const numbers = garden.Plants();
    plants = Array.from({ length: numbers.length / 4 }, (_, i) => numbers.slice(i * 4, i * 4 + 4));
  };
  const plant = (x, y) => { garden.Add(x, y, next++ % PETALS.length); refresh(); };

  const view = canvas(place, .5, 'A garden. Click to plant a flower.', (c, width, height) => {
    c.fillStyle = '#4f9a45';
    c.fillRect(0, 0, width, height);
    c.strokeStyle = '#ffffff99';
    c.lineWidth = 2;
    c.setLineDash([3, 7]);
    for (const [x, y, , friend] of plants) {
      if (friend < 0) continue;
      c.beginPath();
      c.moveTo(x * width, y * height);
      c.lineTo(plants[friend][0] * width, plants[friend][1] * height);
      c.stroke();
    }
    c.setLineDash([]);
    [...plants].sort((a, b) => a[1] - b[1]).forEach(([x, y, kind]) => flower(c, x * width, y * height, kind, Math.max(11, width * .024)));
  });
  view.element.style.cursor = 'pointer';
  view.element.onclick = e => plant(...within(view.element, e));

  const text = message('Click to plant. Each flower remembers its nearest friend, and the save keeps that too.');
  const act = (label, action) => button(label, () => { text.textContent = garden[action]() ?? 'All gone. Good thing you saved. You did save?'; refresh(); });
  bar(place, text, act('Save', 'Save'), act('Load', 'Load'), act('Dig it all up', 'Wreck'), act('Damage the save', 'Damage'),
    button('Plant one', () => plant(.06 + Math.random() * .88, .1 + Math.random() * .7)));

  refresh();
  if (!plants.length) [[.14, .3], [.25, .62], [.42, .28], [.6, .56], [.74, .24], [.87, .58]].forEach(p => plant(...p));
  return view.stop;
};
