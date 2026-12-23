// The few controls and helpers that the demos share.
export const still = matchMedia('(prefers-reduced-motion: reduce)').matches;
export const escape = text => String(text).replace(/[&<>"]/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' }[c]));
export const clamp = (value, min, max) => Math.max(min, Math.min(max, value));

export function make(tag, props = {}, ...children) {
  const element = Object.assign(document.createElement(tag), props);
  element.append(...children);
  return element;
}

/** A row of controls under a demo. */
export function bar(parent, ...children) {
  const row = make('div', { className: 'bar' }, ...children);
  parent.append(row);
  return row;
}

export const message = (text = '') => make('p', { className: 'message', role: 'status', textContent: text });

export const button = (label, onClick) => make('button', { type: 'button', textContent: label, onclick: onClick });

/** A button that stays pressed. `onChange` gets whether it is on. */
export function toggle(label, on, onChange) {
  const b = button(label, () => { set(!on); onChange(on); });
  const set = value => { on = value; b.setAttribute('aria-pressed', on); };
  b.set = set;
  set(on);
  return b;
}

/** A choice between a few things, shown as a row of buttons. */
export function choice(name, labels, chosen, onChange) {
  const buttons = labels.map((label, i) => button(label, () => { set(i); onChange(i); }));
  const set = i => buttons.forEach((b, k) => b.setAttribute('aria-pressed', k === i));
  const group = make('div', { className: 'choice', role: 'group', ariaLabel: name }, ...buttons);
  group.set = set;
  set(chosen);
  return group;
}

export function slider(label, min, max, value, onInput, step = 'any') {
  const input = make('input', { type: 'range', min, max, step, value });
  input.value = value;
  input.oninput = () => onInput(+input.value);
  const wrap = make('label', { className: 'slider' }, label, input);
  wrap.input = input;
  return wrap;
}

/** Runs `step(seconds)` for every frame, and returns a function that stops it. */
export function loop(step) {
  let last = performance.now(), frame = requestAnimationFrame(next);
  function next(now) {
    frame = requestAnimationFrame(next);
    // A tab that was away comes back with one huge step, so that is cut short.
    step(clamp((now - last) / 1000, 0, 0.1));
    last = now;
  }
  return () => cancelAnimationFrame(frame);
}

/** A canvas as wide as the demo, redrawn for every frame by `draw(context, width, height, seconds)`. */
export function canvas(parent, shape, label, draw) {
  const element = make('canvas', { ariaLabel: label, role: 'img' });
  parent.append(element);
  const context = element.getContext('2d');
  const stop = loop(seconds => {
    const width = element.clientWidth, height = Math.round(width * shape), sharp = Math.min(devicePixelRatio || 1, 2);
    if (element.width !== Math.round(width * sharp) || element.height !== Math.round(height * sharp)) {
      element.width = Math.round(width * sharp);
      element.height = Math.round(height * sharp);
      element.style.height = height + 'px';
    }
    context.setTransform(sharp, 0, 0, sharp, 0, 0);
    draw(context, width, height, seconds);
  });
  return { element, stop };
}

/** Where a pointer is on an element, from 0 to 1. */
export function within(element, event) {
  const box = element.getBoundingClientRect();
  return [clamp((event.clientX - box.left) / box.width, 0, 1), clamp((event.clientY - box.top) / box.height, 0, 1)];
}

let audio;
const SAMPLE_RATE = 44100;

export function soundBuffer(samples) {
  audio ??= new AudioContext();
  const buffer = audio.createBuffer(1, samples.length, SAMPLE_RATE);
  buffer.copyToChannel(Float32Array.from(samples), 0);
  return buffer;
}

export function play(buffer) {
  audio.resume();
  const source = audio.createBufferSource();
  source.buffer = buffer;
  source.connect(audio.destination);
  source.start();
}

export function download(name, data, type) {
  const link = make('a', { href: URL.createObjectURL(new Blob([data], { type })), download: name });
  link.click();
  setTimeout(() => URL.revokeObjectURL(link.href), 1000);
}

export const randomSeed = () => 1 + Math.floor(Math.random() * 9999);

/** Bars that show values from 0 to 1. `show(values, most)` fills them, and marks one if it is given. */
export function meters(parent, labels, colours = []) {
  const rows = labels.map((label, i) => {
    const bar = make('i'), number = make('span'), row = make('div', { className: 'meter' }, make('span', { textContent: label }), bar, number);
    bar.style.setProperty('--c', colours[i] ?? '#ffd23f');
    parent.append(row);
    return { row, bar, number };
  });
  return {
    show(values, most = -1) {
      rows.forEach(({ row, bar, number }, i) => {
        bar.style.setProperty('--v', clamp(values[i], 0, 1));
        number.textContent = values[i].toFixed(2);
        row.classList.toggle('on', i === most);
      });
    },
  };
}
