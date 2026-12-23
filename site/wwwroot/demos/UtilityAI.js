import { bar, make, message, meters, slider } from '../ui.js';

const CAT = `<svg viewBox="0 0 600 250" role="img" aria-label="Tibs the cat">
  <path d="M0 0h600v250H0Z" fill="#7b2f45"/><path d="M0 196h600v54H0Z" fill="#5c1f33"/><path d="M60 30h110v90H60Z" fill="#ffe08a"/><path d="M111 30h8v90h-8ZM60 71h110v8H60Z" fill="#a34a5f"/>
  <g class="pose" data-for="Eat"><path d="M352 186h96l-14 30h-68Z" fill="#19b5a5"/><path d="M360 186c12-20 68-20 80 0Z" fill="#b9701a"/></g>
  <g class="pose" data-for="Play"><path d="M380 186c-30-30 10-70 40-40" fill="none" stroke="#ff7b8f" stroke-width="5"/><circle cx="404" cy="190" r="24" fill="#ff7b8f"/><path d="M384 180c12 12 28 14 42 4M390 206c4-14 16-26 30-28" fill="none" stroke="#c9466a" stroke-width="4"/></g>
  <g id="cat"><path d="M214 200c-50 6-60-50-26-62" fill="none" stroke="#e8812b" stroke-width="16" stroke-linecap="round"/><path d="M222 208c-14-70 20-104 78-104s92 34 78 104Z" fill="#ff9d3f"/>
    <path d="M242 88 236 28l44 28h40l44-28-6 60c0 34-26 52-58 52s-58-18-58-52Z" fill="#ff9d3f"/><path d="M288 56h24l-6 26h-12Z" fill="#e8812b"/>
    <g class="open"><ellipse cx="276" cy="94" rx="10" ry="13" fill="#fff"/><ellipse cx="324" cy="94" rx="10" ry="13" fill="#fff"/><circle cx="278" cy="96" r="6" fill="#2b1630"/><circle cx="326" cy="96" r="6" fill="#2b1630"/></g>
    <path class="shut" d="M264 96c6 8 18 8 24 0M312 96c6 8 18 8 24 0" fill="none" stroke="#2b1630" stroke-width="5" stroke-linecap="round"/>
    <path d="M294 110h12l-6 8Z" fill="#c9466a"/><path d="M300 118c-2 8-12 8-14 2M300 118c2 8 12 8 14 2" fill="none" stroke="#2b1630" stroke-width="3"/></g>
  <g class="pose" data-for="Hide"><path d="M196 122h208v112H196Z" fill="#c98d4b"/><path d="M196 122h208v18H196Z" fill="#a8703e"/><path d="M288 122h24v40h-24Z" fill="#e6c08a"/></g>
  <text class="pose" data-for="Sleep" x="372" y="70" fill="#fff" font-family="Dela Gothic One" font-size="38">z z z</text></svg>`;
const SAY = { Eat: 'Tibs is eating.', Sleep: 'Tibs is asleep.', Hide: 'Tibs is hiding in a box.', Play: 'Tibs is playing.', 'Sit and stare': 'Tibs sits and stares at nothing.' };

export default (place, brain) => {
  place.insertAdjacentHTML('beforeend', CAT);
  const names = brain.Names(), feelings = [.55, .3, .1, .4], text = message();
  bar(place, text, ...['Hungry', 'Tired', 'Scared', 'Bored'].map((label, i) => slider(label, 0, 1, feelings[i], value => { feelings[i] = value; think(); })));
  const scores = make('div');
  scores.style.paddingBottom = '14px';
  place.append(scores);
  const bars = meters(scores, names);

  function think() {
    const does = brain.Think(...feelings), name = names[does];
    bars.show(brain.Scores(), does);
    if (text.textContent !== SAY[name]) text.textContent = SAY[name] ?? '';
    place.querySelectorAll('.pose').forEach(pose => pose.style.display = pose.dataset.for === name ? '' : 'none');
    place.querySelector('.open').style.display = name === 'Sleep' ? 'none' : '';
    place.querySelector('.shut').style.display = name === 'Sleep' ? '' : 'none';
    place.querySelector('#cat').setAttribute('transform', name === 'Hide' ? 'translate(0 24)' : '');
  }
  think();
};
