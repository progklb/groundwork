import { bar, make, message, toggle } from '../ui.js';

const MOST_LINES = 60;

export default (place, dungeon) => {
  const lines = make('ol', { className: 'lines', tabIndex: 0, ariaLabel: 'Log' }), levels = dungeon.Levels();
  let isRunning = true;
  const say = () => {
    for (const line of dungeon.Step()) {
      const [level, topic, text] = line.split('|');
      lines.append(make('li', { className: level, textContent: `${level.padEnd(8)}${topic}: ${text}` }));
    }
    while (lines.children.length > MOST_LINES) lines.firstChild.remove();
    lines.scrollTop = lines.scrollHeight;
  };

  place.append(lines);
  const pickers = dungeon.TopicNames().map((topic, i) => {
    const pick = make('select', {}, ...levels.map((level, k) => new Option(level, k)));
    pick.onchange = () => dungeon.SetLevel(i, +pick.value);
    dungeon.SetLevel(i, 0);
    return make('label', {}, topic[0].toUpperCase() + topic.slice(1) + ' ', pick);
  });
  bar(place, message('Too much noise? Choose what each topic may say.'), ...pickers, toggle('Running', isRunning, on => isRunning = on));
  for (let i = 0; i < 8; i++) say();
  const timer = setInterval(() => { if (isRunning) say(); }, 650);
  return () => clearInterval(timer);
};
