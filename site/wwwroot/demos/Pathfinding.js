import { bar, button, canvas, choice, message, still, toggle, within } from '../ui.js';

const WIDTH = 18, HEIGHT = 12, START = 1 + 5 * WIDTH, GOAL = 16 + 3 * WIDTH;
const WALLS = [[4, 2], [4, 3], [4, 4], [4, 5], [4, 6], [4, 7], [9, 4], [9, 5], [9, 6], [9, 7], [9, 8], [9, 9], [9, 10], [9, 11], [13, 0], [13, 1], [13, 2], [13, 3], [13, 4], [13, 5], [12, 5]];
const COLONY = 40;

export default (place, finder) => {
  const walls = new Set(WALLS.map(([x, y]) => x + y * WIDTH));
  let diagonals = true, isColony = false, path = [], next = [], ants = [], walked = 0, building = null;
  const text = message();

  function find() {
    const list = [...walls];
    if (isColony) {
      next = finder.NextSteps(list, WIDTH, HEIGHT, GOAL, diagonals);
      const lost = next.filter((to, i) => to < 0 && !walls.has(i)).length;
      text.textContent = `One search guides all ${COLONY} ants. ${lost ? `${lost} tiles have no way out.` : 'Draw walls to send them round.'}`;
    } else {
      path = finder.Find(list, WIDTH, HEIGHT, START, GOAL, diagonals);
      text.textContent = path.length ? `Way found: ${path.length - 1} steps. Draw walls to block it.` : 'No way through. Rub out a wall.';
    }
  }

  function hatch() {
    let tile;
    do tile = Math.floor(Math.random() * WIDTH * HEIGHT); while (walls.has(tile));
    return { from: tile, to: tile, part: Math.random(), wait: 0 };
  }

  const view = canvas(place, HEIGHT / WIDTH, 'A grid of soil. Draw on it to add or remove walls.', (c, width, height, seconds) => {
    const size = width / WIDTH, centre = tile => [(tile % WIDTH + .5) * size, (Math.floor(tile / WIDTH) + .5) * size];
    const dot = (x, y, radius, colour) => { c.fillStyle = colour; c.beginPath(); c.arc(x, y, radius, 0, 7); c.fill(); };
    c.fillStyle = '#e79a2f';
    c.fillRect(0, 0, width, height);
    for (let tile = 0; tile < WIDTH * HEIGHT; tile++) {
      const x = tile % WIDTH * size, y = Math.floor(tile / WIDTH) * size;
      if (walls.has(tile)) {
        c.fillStyle = '#7b2f45';
        c.beginPath();
        c.roundRect(x + 1, y + 1, size - 2, size - 2, size * .25);
        c.fill();
      } else dot(...centre(tile), size * .05, '#b9701a');
    }
    dot(...centre(GOAL), size * .44, '#fff');
    dot(...centre(GOAL), size * .3, '#e23f5e');

    const ant = (x, y, angle, scale) => {
      c.save();
      c.translate(x, y);
      c.rotate(angle);
      [[-.26, .17], [0, .12], [.24, .15]].forEach(([at, r]) => dot(at * size * scale, 0, r * size * scale, '#2b1630'));
      c.restore();
    };
    const between = (from, to, part) => {
      const [ax, ay] = centre(from), [bx, by] = centre(to);
      return [ax + (bx - ax) * part, ay + (by - ay) * part, Math.atan2(by - ay, bx - ax)];
    };

    if (isColony) {
      for (const one of ants) {
        one.part += still ? 0 : seconds * 4;
        if (one.part >= 1) {
          one.from = one.to;
          one.part = 0;
          if (one.from === GOAL || walls.has(one.from)) Object.assign(one, hatch(), { part: 0 });
          one.to = next[one.from] >= 0 ? next[one.from] : one.from;
        }
        ant(...between(one.from, one.to, one.part), .9);
      }
      return;
    }
    if (path.length) {
      c.strokeStyle = '#fff';
      c.lineWidth = size * .22;
      c.lineCap = c.lineJoin = 'round';
      c.setLineDash([1, size * .42]);
      c.beginPath();
      path.forEach((tile, i) => c[i ? 'lineTo' : 'moveTo'](...centre(tile)));
      c.stroke();
      c.setLineDash([]);
      if (!still) walked = (walked + seconds * 5) % (path.length + 2);
      const at = Math.min(Math.floor(walked), path.length - 2);
      if (at >= 0) ant(...between(path[at], path[at + 1], Math.min(1, walked - at)), 1.5);
    } else ant(...centre(START), 0, 1.5);
  });

  const box = view.element;
  box.style.cssText += 'touch-action:none;cursor:crosshair';
  const tileAt = e => { const [x, y] = within(box, e); return Math.min(WIDTH - 1, Math.floor(x * WIDTH)) + Math.min(HEIGHT - 1, Math.floor(y * HEIGHT)) * WIDTH; };
  const paint = e => {
    const tile = tileAt(e);
    if (tile === START || tile === GOAL || walls.has(tile) === building) return;
    if (building) walls.add(tile); else walls.delete(tile);
    find();
  };
  box.onpointerdown = e => { box.setPointerCapture(e.pointerId); building = !walls.has(tileAt(e)); paint(e); };
  box.onpointermove = e => { if (building !== null) paint(e); };
  box.onpointerup = box.onpointercancel = () => building = null;

  bar(place, text,
    choice('Who walks', ['One ant', 'A colony'], 0, chosen => {
      isColony = chosen === 1;
      ants = Array.from({ length: COLONY }, hatch);
      find();
    }),
    toggle('Diagonals', diagonals, on => { diagonals = on; find(); }),
    button('Random walls', () => {
      walls.clear();
      for (let tile = 0; tile < WIDTH * HEIGHT; tile++) if (tile !== START && tile !== GOAL && Math.random() < .26) walls.add(tile);
      find();
    }),
    button('Clear walls', () => { walls.clear(); find(); }));
  find();
  return view.stop;
};
