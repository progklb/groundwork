import { bar, button, choice, make, message } from '../ui.js';

const ROLLS = 5000, MOST_BARS = 40, EXAMPLES = ['1d20', '2d6+3', '3d6', '4d4-2', '10d10'];

export default (place, dice) => {
  const chart = make('div', { className: 'bars', role: 'img' }), text = message();
  const input = make('input', { type: 'text', value: '2d6+3', ariaLabel: 'Dice', spellcheck: false, autocapitalize: 'off' });
  const roll = button('Roll', () => {
    const [value] = dice.Roll(input.value, 1);
    text.textContent = `You rolled ${value}. ${facts()}`;
    mark(value);
  });
  let first, perBar, columns = [];

  const facts = () => { const [min, max, average] = dice.Read(input.value); return `It can be ${min} to ${max}, and ${average} on average.`; };
  const mark = value => columns.forEach((column, i) => column.classList.toggle('last', i === Math.floor((value - first) / perBar)));

  function read() {
    const range = dice.Read(input.value);
    roll.disabled = !range.length;
    input.setAttribute('aria-invalid', !range.length);
    if (!range.length) { text.textContent = 'Type something like 2d6+3: up to 20 dice, with up to 100 sides.'; return; }
    const [min, max] = range;
    first = min;
    perBar = Math.ceil((max - min + 1) / MOST_BARS);
    const counts = new Array(Math.ceil((max - min + 1) / perBar)).fill(0);
    dice.Roll(input.value, ROLLS).forEach(value => counts[Math.floor((value - min) / perBar)]++);
    const most = Math.max(...counts);
    columns = counts.map(count => { const column = make('i'); column.style.setProperty('--v', count / most); return column; });
    chart.replaceChildren(...columns);
    chart.ariaLabel = `How often each total came up in ${ROLLS} rolls, from ${min} to ${max}`;
    text.textContent = `${ROLLS.toLocaleString('en')} rolls of ${input.value.trim()}. ${facts()}`;
  }

  input.oninput = read;
  input.onkeydown = e => { if (e.key === 'Enter' && !roll.disabled) roll.click(); };
  place.append(chart);
  bar(place, text, input, roll);
  bar(place, ...EXAMPLES.map(example => button(example, () => { input.value = example; read(); })));
  read();
};
