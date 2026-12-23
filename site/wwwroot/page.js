import { art, bag } from './art.js';
import { readmeToHtml } from './readme.js';
import { startDotnet } from './runtime.js';
import { escape, still } from './ui.js';

const REPO = 'https://github.com/progklb/groundwork';
const $ = (selector, root = document) => root.querySelector(selector);

const LAYERS = [
  { id: 'adapters', name: 'Engines', say: 'Thin wrappers that let your engine show, play or edit a package, and parts that are ready to use.', soil: '#7b2f45', ink: '#fff', pit: '#5c1f33' },
  { id: 'systems', name: 'Systems', say: 'Several core packages combined into something bigger.', soil: '#d8573a', ink: '#2b0f14', pit: '#a93a22' },
  { id: 'core', name: 'Core', say: 'One job each. They never depend on each other, so take any of them on its own.', soil: '#f2b23f', ink: '#2b1630', pit: '#b9701a' },
  { id: 'foundation', name: 'Foundation', say: 'Bedrock. Everything above can rest on it, and it rests on nothing.', soil: '#2c3a63', ink: '#fff', pit: '#1b2545' },
];

const finds = await (await fetch('finds.json')).json();
const byKey = Object.fromEntries(finds.map(f => [f.key, f]));

// The ground ---------------------------------------------------------------------------------------------------------

const PITS = [
  'M8 50C6 22 30 6 62 8s52 14 50 46-24 48-56 46S10 80 8 50Z',
  'M12 40C18 12 46 4 74 10s42 30 36 56-34 38-62 32S4 72 12 40Z',
  'M10 60C4 34 24 12 52 8s56 8 58 38-14 50-46 54S16 84 10 60Z',
];

// Always the same "random" numbers, so the ground looks the same on every visit.
let dice = 77;
const random = () => (dice = dice * 16807 % 2147483647) / 2147483647;

function edge(colour) {
  const y = Array.from({ length: 7 }, () => 10 + random() * 28);
  const curve = y.slice(1).map((to, i) => `C${i * 200 + 90} ${y[i]} ${i * 200 + 110} ${to} ${i * 200 + 200} ${to}`).join('');
  return `<svg class="edge" viewBox="0 0 1200 60" preserveAspectRatio="none" aria-hidden="true"><path d="M0 60V${y[0]}${curve}V60Z" fill="${colour}"/></svg>`;
}

function pebbles(count, colour) {
  const one = () => {
    const r = 3 + random() * 9;
    return `<svg x="${random() * 100}%" y="${random() * 100}%" overflow="visible"><path d="M${-r} 0 ${-r * .4} ${-r * .8} ${r * .7} ${-r * .6} ${r} ${r * .3} ${-r * .2} ${r * .7}Z" fill="${colour}" opacity="${.25 + random() * .3}"/></svg>`;
  };
  return `<svg class="specks" aria-hidden="true">${Array.from({ length: count }, one).join('')}</svg>`;
}

const find = (f, i, layer) => `<li><button class="find" data-key="${f.key}">
  <span class="hole"><svg class="pit" viewBox="0 0 120 107" preserveAspectRatio="none" aria-hidden="true"><path d="${PITS[i % 3]}" fill="${layer.pit}"/></svg>${art(f.key)}</span>
  <b>${f.name}</b><span>${f.short}</span><em class="got">In kit</em></button></li>`;

$('#layers').innerHTML = LAYERS.map(layer => {
  const here = finds.filter(f => f.layer === layer.id);
  return `<section class="layer" id="${layer.id}">${edge(layer.soil)}${pebbles(8 + here.length * 3, layer.pit)}
    <div class="in"><h2>${layer.name}</h2><p class="say">${layer.say}</p><ul class="finds">${here.map((f, i) => find(f, i, layer)).join('')}</ul></div></section>`;
}).join('');

$('#trees').innerHTML = [[70, 318, 1], [128, 304, 1.3], [196, 322, .9], [420, 318, .8], [880, 316, .8], [1000, 300, 1.2], [1064, 318, .9], [1130, 308, 1.4]].map(([x, y, size]) =>
  `<g transform="translate(${x} ${y}) scale(${size})"><path d="M-4 0h8v26h-8Z" fill="#6b3a2a"/><path d="M0-62 26-14H-26ZM0-40 32 8h-64Z" fill="var(--tree)"/><path d="M0-62 26-14H0ZM0-40 32 8H0Z" fill="var(--treeshade)"/></g>`).join('');

// The mole, who follows you down on a spring -------------------------------------------------------------------------

const shaft = $('#shaft'), mole = $('#mole');
let moleY = 0, moleSpeed = 0, isMoving = false;

function placeShaft() {
  const top = $('#adapters').offsetTop - 24, rock = $('#foundation');
  shaft.style.top = top + 'px';
  shaft.style.height = rock.offsetTop + rock.offsetHeight * .72 - top + 'px';
}

function moleGoal() {
  const well = shaft.getBoundingClientRect(), height = mole.getBoundingClientRect().height;
  return Math.max(-height * .72, Math.min(well.height - height - 14, innerHeight * .5 - well.top - height / 2));
}

function climb() {
  const goal = moleGoal();
  if (still) moleY = goal;
  else {
    moleSpeed = (moleSpeed + (goal - moleY) * 90 / 60) * Math.exp(-11 / 60);
    moleY += moleSpeed / 60;
  }
  mole.style.transform = `translateY(${moleY}px)`;
  isMoving = Math.abs(goal - moleY) > .3 || Math.abs(moleSpeed) > .3;
  if (isMoving) requestAnimationFrame(climb);
}

function wakeMole() {
  if (isMoving) return;
  isMoving = true;
  requestAnimationFrame(climb);
}

const groundSize = new ResizeObserver(() => { placeShaft(); wakeMole(); });
groundSize.observe($('#dig'));
placeShaft();
moleY = moleGoal();
wakeMole();
addEventListener('scroll', wakeMole, { passive: true });

// The kit ------------------------------------------------------------------------------------------------------------

const KIT = 'groundwork-kit';
const kit = new Set();
try { JSON.parse(localStorage.getItem(KIT) ?? '[]').filter(key => byKey[key]).forEach(key => kit.add(key)); } catch { /* it just starts empty */ }

/** These packages and everything they rest on, with what they need first. */
function withNeeds(keys) {
  const all = new Set();
  const add = key => { byKey[key].needs.forEach(add); all.add(key); };
  keys.forEach(add);
  return [...all];
}

function showKit() {
  document.querySelectorAll('.find').forEach(b => b.classList.toggle('in-kit', kit.has(b.dataset.key)));
  $('#bag').hidden = !kit.size;
  $('#bag').textContent = `Your kit: ${kit.size} package${kit.size > 1 ? 's' : ''}`;
}

function changeKit(key) {
  if (!kit.delete(key)) kit.add(key);
  try { localStorage.setItem(KIT, JSON.stringify([...kit])); } catch { /* it lasts until the page closes */ }
  showKit();
}

const unityName = f => 'com.progklb.groundwork.' + (f.layer === 'adapters' ? f.path.split('/').pop() + '.unity' : f.key).toLowerCase();

// The panel ----------------------------------------------------------------------------------------------------------

const sheet = $('#sheet');
let stopDemo = () => {};

function openSheet(picture, title, say, layer, body) {
  stopDemo();
  stopDemo = () => {};
  sheet.style.setProperty('--hb', layer.soil);
  sheet.style.setProperty('--hc', layer.ink);
  sheet.innerHTML = `<div class="head">${picture}<div><h3 id="sheet-title">${title}</h3><p>${say}</p></div><button class="x" aria-label="Close">×</button></div><div class="body">${body}</div>`;
  $('.x', sheet).onclick = () => sheet.close();
  if (!sheet.open) sheet.showModal();
  sheet.scrollTop = 0;
}

function openFind(key) {
  const f = byKey[key], layer = LAYERS.find(l => l.id === f.layer), hasDemo = f.layer !== 'adapters';
  const at = finds.indexOf(f), before = finds[at - 1], after = finds[at + 1];
  openSheet(art(key), f.name, f.short, layer, `
    ${hasDemo ? `<div class="demo" id="demo"><div class="wait"><p role="status">Digging up .NET…</p><progress max="1" value="0"></progress></div></div>
    <p class="note">This runs the package's own C#, right here in your browser. <a href="${REPO}/blob/main/site/Demos/${key}Demo.cs">See the demo's code</a></p>` : ''}
    <div class="row"><button class="teal" id="add"></button><a class="btn ghost" href="${REPO}/tree/main/${f.path}">Read the source</a></div>
    <div id="readme"></div>
    <h4>Rests on</h4><div class="chips">${f.needs.length ? f.needs.map(k => `<a class="btn" href="#find-${k.toLowerCase()}">${byKey[k].name}</a>`).join('') : '<span>Nothing. It stands alone.</span>'}</div>
    <nav class="row nextdoor" aria-label="Other finds">${before ? `<a class="btn ghost" href="#find-${before.key.toLowerCase()}">← ${before.name}</a>` : ''}${after ? `<a class="btn ghost" href="#find-${after.key.toLowerCase()}">${after.name} →</a>` : ''}</nav>`);

  const add = $('#add'), label = () => add.textContent = kit.has(key) ? 'Take out of the kit' : 'Add to your kit';
  label();
  add.onclick = () => { changeKit(key); label(); };

  const readme = $('#readme');
  fetch(`packages/${f.path}/README.md`).then(r => r.ok ? r.text() : Promise.reject(r.status)).then(text => readme.innerHTML = readmeToHtml(text, f.path))
    .catch(() => readme.innerHTML = `<p>The guide didn't load. <a href="${REPO}/tree/main/${f.path}#readme">Read it on GitHub</a>.</p>`);
  if (hasDemo) runDemo(key, $('#demo'));
}

async function runDemo(key, place) {
  const progress = $('progress', place);
  try {
    const [demo, classes] = await Promise.all([import(`./demos/${key}.js`), startDotnet(part => progress.value = part)]);
    if (!place.isConnected) return; // closed while it was loading
    place.replaceChildren();
    stopDemo = demo.default(place, classes[key + 'Demo']) ?? stopDemo;
  } catch (error) {
    console.error(error);
    place.innerHTML = '<div class="wait"><p>The demo didn\'t start. It needs a browser with WebAssembly, and a connection.</p><button type="button">Try again</button></div>';
    $('button', place).onclick = () => openFind(key);
  }
}

function openKit(isUnity = false) {
  const all = withNeeds(kit), extra = all.filter(key => !kit.has(key));
  const lines = isUnity
    ? all.map(key => `"${unityName(byKey[key])}": "file:../shared/groundwork/${byKey[key].path}"`).join(',\n')
    : all.filter(key => byKey[key].layer !== 'adapters').map(key => `<ProjectReference Include="../../shared/groundwork/${byKey[key].path}/Groundwork.${key}.csproj" />`).join('\n');
  openSheet(bag, 'Your kit', [...kit].map(key => byKey[key].name).join(', '), { soil: '#2b1630', ink: '#fff' }, `
    <div class="tabs"><button id="net" aria-pressed="${!isUnity}">.NET or Godot</button><button id="unity" aria-pressed="${isUnity}">Unity</button></div>
    <pre tabindex="0">${escape(lines) || 'The packages in your kit are only for Unity.'}</pre>
    <p class="note">${isUnity ? 'Goes under "dependencies" in Packages/manifest.json.' : 'Goes in an ItemGroup in your .csproj. Change the path if your project sits somewhere else.'}${extra.length ? ` ${new Intl.ListFormat('en').format(extra.map(key => byKey[key].name))} came along because the others need ${extra.length > 1 ? 'them' : 'it'}.` : ''}</p>
    <div class="row"><button class="teal" id="copy">Copy</button><button class="ghost" id="empty">Empty the kit</button></div>`);
  $('#net').onclick = () => openKit(false);
  $('#unity').onclick = () => openKit(true);
  $('#copy').onclick = e => navigator.clipboard.writeText(lines).then(() => e.target.textContent = 'Copied', () => e.target.textContent = 'Select the text to copy it');
  $('#empty').onclick = () => { [...kit].forEach(changeKit); sheet.close(); };
}

// Getting around: each find has its own address ----------------------------------------------------------------------

const addressOf = key => '#find-' + key.toLowerCase();

function followAddress() {
  const f = finds.find(f => addressOf(f.key) === location.hash);
  if (f) openFind(f.key);
  else if (sheet.open) sheet.close();
}

document.querySelectorAll('.find').forEach(b => {
  const key = b.dataset.key;
  b.onclick = () => location.hash === addressOf(key) ? openFind(key) : location.hash = addressOf(key);
  const light = on => withNeeds([key]).filter(k => k !== key).forEach(k => $(`.find[data-key="${k}"]`).classList.toggle('lit', on));
  b.onpointerenter = () => light(true);
  b.onpointerleave = () => light(false);
});
$('#bag').onclick = () => openKit();
sheet.onclick = e => { if (e.target === sheet) sheet.close(); };
sheet.onclose = () => {
  stopDemo();
  stopDemo = () => {};
  sheet.replaceChildren();
  if (location.hash.startsWith('#find-')) history.replaceState(null, '', location.pathname + location.search);
};
addEventListener('hashchange', followAddress);
showKit();
followAddress();
