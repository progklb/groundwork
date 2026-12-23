import { bar, button, canvas, choice, download, message, randomSeed, slider, still } from '../ui.js';

const MODELS = [['Gem', 'Sides', 3, 14, 7], ['Cairn', 'Stones', 2, 8, 4], ['Tree', 'Layers', 2, 7, 4]];
const NUMBERS = 12; // for each triangle: three corners and a colour

export default (place, solids) => {
  let model = 0, seed = 5, parts = MODELS[0][4], triangles = [], turn = .4, tilt = .35, held = null;

  const view = canvas(place, .62, 'The model. Drag to turn it.', (c, width, height, seconds) => {
    if (!held && !still) turn += seconds * .5;
    c.fillStyle = '#4a1d63';
    c.fillRect(0, 0, width, height);
    const [sinA, cosA, sinB, cosB] = [Math.sin(turn), Math.cos(turn), Math.sin(tilt), Math.cos(tilt)], scale = height * .29;
    const faces = triangles.map(t => {
      const p = [0, 3, 6].map(k => {
        const x = t[k] * cosA + t[k + 2] * sinA, z = t[k + 2] * cosA - t[k] * sinA;
        return [x, t[k + 1] * cosB - z * sinB, t[k + 1] * sinB + z * cosB];
      });
      const [u, v] = [1, 2].map(k => p[k].map((n, axis) => n - p[0][axis]));
      const normal = [u[1] * v[2] - u[2] * v[1], u[2] * v[0] - u[0] * v[2], u[0] * v[1] - u[1] * v[0]];
      return { p, normal, depth: p[0][2] + p[1][2] + p[2][2], colour: t.slice(9) };
    });
    faces.sort((a, b) => a.depth - b.depth);
    for (const { p, normal, colour } of faces) {
      const length = Math.hypot(...normal);
      if (!length) continue;
      const side = normal[2] < 0 ? -1 : 1;
      const light = .72 + .42 * Math.max(0, (normal[0] * -.4 + normal[1] * .75 + normal[2] * .5) * side / length);
      c.fillStyle = c.strokeStyle = `rgb(${colour.map(n => Math.min(255, n * light * 255))})`;
      c.beginPath();
      p.forEach(([x, y], i) => c[i ? 'lineTo' : 'moveTo'](width / 2 + x * scale, height / 2 - y * scale));
      c.closePath();
      c.fill();
      c.stroke();
    }
  });
  const box = view.element;
  box.style.cssText += 'cursor:grab;touch-action:pan-y';
  box.onpointerdown = e => { held = [e.clientX, e.clientY]; box.setPointerCapture(e.pointerId); };
  box.onpointermove = e => {
    if (!held) return;
    turn += (e.clientX - held[0]) * .01;
    tilt = Math.max(-1.4, Math.min(1.4, tilt + (e.clientY - held[1]) * .01));
    held = [e.clientX, e.clientY];
  };
  box.onpointerup = box.onpointercancel = () => held = null;

  const text = message(), controls = bar(place, text);
  const build = () => {
    const numbers = solids.Build(model, parts, seed);
    triangles = Array.from({ length: numbers.length / NUMBERS }, (_, i) => numbers.slice(i * NUMBERS, (i + 1) * NUMBERS));
    text.textContent = `${triangles.length} triangles. Drag to turn it.`;
  };
  const count = slider('Sides', 3, 14, parts, value => { parts = value; build(); }, 1);
  controls.append(choice('Model', MODELS.map(m => m[0]), 0, chosen => {
    model = chosen;
    const [, label, min, max, start] = MODELS[model];
    parts = start;
    count.firstChild.data = label;
    Object.assign(count.input, { min, max, value: start });
    build();
  }), count, button('Another one', () => { seed = randomSeed(); build(); }), button('Download as OBJ', () => download('groundwork.obj', solids.Obj(), 'model/obj')));
  build();
  return view.stop;
};
