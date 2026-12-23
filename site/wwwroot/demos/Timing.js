import { bar, button, loop, make, message, play, slider, soundBuffer, toggle } from '../ui.js';

export default (place, band) => {
  band.Start();
  const names = band.Names();
  let sounds, isPlaying = false, speed = 1;
  // Sound may only start after a click, so the drums are made on the first one.
  const sound = drum => play((sounds ??= [...names, 'Cymbal'].map((_, i) => soundBuffer(band.Render(i))))[drum]);
  const beat = pad => { if (pad.animate) pad.animate([{ scale: 1.14 }, { scale: 1 }], { duration: 180 }); };

  const pads = names.map((name, i) => toggle(name, band.Plays(i), () => band.Toggle(i)));
  const cymbal = button('Cymbal', () => { if (band.Crash()) { sound(names.length); beat(cymbal); } });
  place.append(make('div', { className: 'drums' }, ...pads, cymbal));

  const start = button('Play', () => {
    isPlaying = !isPlaying;
    start.textContent = isPlaying ? 'Stop' : 'Play';
    sounds ?? sound(0);
  });
  bar(place, message('Every drum is a repeating timer. The cymbal has a cooldown of three seconds.'), start, slider('Speed of time', .25, 2, speed, value => speed = value));

  return loop(seconds => {
    if (isPlaying) for (const drum of band.Update(seconds * speed)) { sound(drum); beat(pads[drum]); }
    else if (band.CrashLeft() > 0) band.Cool(seconds);
    cymbal.disabled = band.CrashLeft() > 0;
  });
};
