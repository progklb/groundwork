import { bar, button, canvas, choice, download, message, play, slider, soundBuffer } from '../ui.js';

const STARTS = [
  { name: 'Coin', wave: 'Square', envelope: 'Pluck', seconds: .35, start: 900, end: 1400, wobble: 0 },
  { name: 'Jump', wave: 'Triangle', envelope: 'Pluck', seconds: .3, start: 220, end: 760, wobble: 0 },
  { name: 'Ghost', wave: 'Sine', envelope: 'Swell', seconds: 1.4, start: 420, end: 300, wobble: 40 },
  { name: 'Thud', wave: 'Noise', envelope: 'Pluck', seconds: .3, start: 90, end: 50, wobble: 0 },
];

export default (place, synth) => {
  const waves = synth.Waves(), envelopes = synth.Envelopes();
  const values = { ...STARTS[0], wave: waves.indexOf('Square'), envelope: envelopes.indexOf('Pluck') };
  const recipe = () => [values.wave, values.envelope, values.seconds, values.start, values.end, values.wobble];
  let samples = [];

  const view = canvas(place, .32, 'The shape of the sound', (c, width, height) => {
    c.fillStyle = '#0b5f58';
    c.fillRect(0, 0, width, height);
    c.fillStyle = '#7ff0e2';
    const columns = Math.floor(width / 3), each = samples.length / columns;
    for (let i = 0; i < columns; i++) {
      let low = 0, high = 0;
      for (let s = Math.floor(i * each); s < (i + 1) * each; s++) { low = Math.min(low, samples[s]); high = Math.max(high, samples[s]); }
      const scale = height * .9;
      c.fillRect(i * 3, height / 2 - high * scale, 2, Math.max(2, (high - low) * scale));
    }
  });

  const text = message();
  const render = () => {
    samples = synth.Render(...recipe());
    text.textContent = `${samples.length.toLocaleString('en')} samples, all made from these few settings.`;
  };
  const hear = () => play(soundBuffer(samples));
  const set = name => value => { values[name] = value; render(); };

  const wave = choice('Wave', waves, values.wave, value => { set('wave')(value); hear(); });
  const envelope = choice('Envelope', envelopes, values.envelope, value => { set('envelope')(value); hear(); });
  const sliders = {
    start: slider('Starts at (Hz)', 40, 1600, values.start, set('start')),
    end: slider('Ends at (Hz)', 40, 1600, values.end, set('end')),
    seconds: slider('Length', .05, 2, values.seconds, set('seconds')),
    wobble: slider('Wobble', 0, 80, values.wobble, set('wobble')),
  };
  Object.values(sliders).forEach(s => s.input.onchange = hear);

  bar(place, text, button('Play', hear), ...STARTS.map(ready => button(ready.name, () => {
    Object.assign(values, ready, { wave: waves.indexOf(ready.wave), envelope: envelopes.indexOf(ready.envelope) });
    wave.set(values.wave);
    envelope.set(values.envelope);
    for (const [name, s] of Object.entries(sliders)) s.input.value = values[name];
    render();
    hear();
  })));
  bar(place, wave);
  bar(place, envelope);
  bar(place, ...Object.values(sliders));
  bar(place, button('Download as WAV', () => download('groundwork.wav', synth.Wav(...recipe()), 'audio/wav')));
  render();
  return view.stop;
};
