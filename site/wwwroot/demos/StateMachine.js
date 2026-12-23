import { bar, canvas, make, message, slider, within } from '../ui.js';

const SAY = ['Bruno walks up and down, and suspects nothing.', 'Bruno saw your mole!', 'Bruno lost it, and looks around for three seconds.'];

export default (place, guard) => {
  let mole = .1, state = -1;
  const states = guard.Names().map(name => make('span', { textContent: name }));

  const view = canvas(place, .36, 'A tunnel with a guard and a mole. Drag the mole.', (c, width, height, seconds) => {
    const [x, facing, now, time] = guard.Update(mole, seconds), floor = height * .84, u = height / 200;
    if (now !== state) {
      state = now;
      states.forEach((s, i) => s.classList.toggle('on', i === state));
      text.textContent = SAY[state];
    }
    const oval = (cx, cy, rx, ry, colour) => { c.fillStyle = colour; c.beginPath(); c.ellipse(cx, cy, rx * u, ry * u, 0, 0, 7); c.fill(); };
    c.fillStyle = '#3a1d4a';
    c.fillRect(0, 0, width, height);
    c.fillStyle = '#24102f';
    c.fillRect(0, floor, width, height);

    // The light reaches as far as the guard can see.
    const gx = x * width, eyes = floor - 74 * u, reach = facing * .32 * width;
    const light = c.createLinearGradient(gx, 0, gx + reach, 0), colour = state === 1 ? '255,123,143' : '255,210,63';
    light.addColorStop(0, `rgba(${colour},.75)`);
    light.addColorStop(1, `rgba(${colour},.12)`);
    c.fillStyle = light;
    c.beginPath();
    c.moveTo(gx, eyes);
    c.lineTo(gx + reach, eyes - 44 * u);
    c.lineTo(gx + reach, floor);
    c.lineTo(gx, floor);
    c.fill();

    const mx = mole * width;
    oval(mx, floor - 24 * u, 22, 26, '#8f7b9a');
    c.fillStyle = '#ffd23f';
    c.beginPath();
    c.arc(mx, floor - 40 * u, 17 * u, Math.PI, 0);
    c.fill();
    oval(mx - 7 * u, floor - 32 * u, 3, 3, '#1d0f22');
    oval(mx + 7 * u, floor - 32 * u, 3, 3, '#1d0f22');
    oval(mx, floor - 24 * u, 6, 4, '#ff7b8f');

    oval(gx, floor - 40 * u, 28, 42, '#4b6fe0');
    oval(gx, floor - 88 * u, 23, 23, '#f0b48a');
    c.fillStyle = '#2c3a63';
    c.beginPath();
    c.arc(gx, floor - 94 * u, 24 * u, Math.PI, 0);
    c.fill();
    oval(gx + facing * 9 * u, floor - 86 * u, 3.4, 3.4, '#1d0f22');
    oval(gx + facing * 30 * u, floor - 60 * u, 9, 11, '#ffd23f');
    if (state) {
      c.fillStyle = '#fff';
      c.font = `${36 * u}px "Dela Gothic One"`;
      c.textAlign = 'center';
      c.fillText(state === 1 ? '!' : '?', gx, floor - 122 * u - Math.max(0, 8 - time * 40) * u);
    }
  });

  const text = message(), chips = make('div', { className: 'states' }, ...states);
  place.append(chips);
  const where = slider('Move the mole', .04, .96, mole, value => mole = value);
  bar(place, text, where);
  const follow = e => { if (e.buttons || e.type === 'pointerdown') where.input.value = mole = Math.max(.04, Math.min(.96, within(view.element, e)[0])); };
  view.element.style.cssText += 'touch-action:pan-y;cursor:ew-resize';
  view.element.onpointerdown = e => { view.element.setPointerCapture(e.pointerId); follow(e); };
  view.element.onpointermove = follow;
  return view.stop;
};
