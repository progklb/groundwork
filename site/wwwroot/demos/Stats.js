import { bar, button, loop, make, toggle } from '../ui.js';

export default (place, hero) => {
  hero.Start();
  const health = make('div', { className: 'meter' }), fill = make('i'), number = make('span'), lines = make('div');
  health.style.paddingTop = '16px';
  fill.style.setProperty('--c', '#ff7b8f');
  health.append(make('span', { textContent: 'Health' }), fill, number);
  place.append(health);
  bar(place, button('Take a hit', () => hero.Hurt()), button('Eat a pie', () => hero.Heal()), button('Drink a strength potion', () => hero.Drink()));
  bar(place, ...hero.Names().map((name, i) => toggle(name, false, on => hero.Wear(i, on))));
  place.append(lines);

  let shown = '';
  return loop(seconds => {
    const stats = hero.Tick(seconds), [current, max] = hero.Health();
    fill.style.setProperty('--v', current / max);
    number.textContent = `${current}/${max}`;
    if (stats.join() === shown) return;
    shown = stats.join();
    lines.replaceChildren(...stats.map(stat => {
      const [name, value, ...changes] = stat.split('|');
      return make('div', { className: 'statline' }, name, make('b', { textContent: value }), make('span', { textContent: changes.join(', ') || 'Nothing changes it' }));
    }));
  });
};
