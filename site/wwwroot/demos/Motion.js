import { bar, button, canvas, message, slider, within } from '../ui.js';

const LANES = ['#7ff0e2', '#ffd23f', '#ff7b8f', '#c79bff', '#b6f09c'];

export default (place, motion) => {
  let goal = [.5, .5], stiffness = 90, damping = 7;
  const ball = canvas(place, .42, 'A jelly ball that follows your pointer', (c, width, height, seconds) => {
    const [x, y, vx, vy] = motion.Step(...goal, stiffness, damping, seconds);
    c.fillStyle = '#0b5f58';
    c.fillRect(0, 0, width, height);
    c.strokeStyle = '#ffffff66';
    c.lineWidth = 3;
    c.beginPath();
    c.arc(goal[0] * width, goal[1] * height, 9, 0, 7);
    c.stroke();
    const speed = Math.hypot(vx * width, vy * height), stretch = Math.min(.45, speed / 3200), radius = height * .13;
    c.save();
    c.translate(x * width, y * height);
    c.rotate(Math.atan2(vy * height, vx * width));
    c.fillStyle = '#ff7b8f';
    c.beginPath();
    c.ellipse(0, 0, radius * (1 + stretch), radius * (1 - stretch * .7), 0, 0, 7);
    c.fill();
    c.restore();
    c.fillStyle = '#2b1630';
    for (const side of [-1, 1]) {
      c.beginPath();
      c.arc(x * width + side * radius * .3 + (goal[0] - x) * 20, y * height - radius * .1 + (goal[1] - y) * 20, radius * .12, 0, 7);
      c.fill();
    }
  });
  ball.element.style.cssText += 'touch-action:pan-y;cursor:pointer';
  ball.element.onpointermove = ball.element.onpointerdown = e => goal = within(ball.element, e);
  bar(place, message('Lead the jelly around. The spring gives the same motion at any frame rate.'),
    slider('Stiffness', 10, 300, stiffness, value => stiffness = value), slider('Damping', 0, 30, damping, value => damping = value),
    button('Poke it', () => goal = [.1 + Math.random() * .8, .15 + Math.random() * .7]));

  const names = motion.Names();
  const race = canvas(place, .36, 'A race between five easings', (c, width, height, seconds) => {
    const at = motion.Run(seconds), lane = height / names.length, from = 128, to = from + (width - from) * .7; // room to overshoot
    c.fillStyle = '#1d0f22';
    c.fillRect(0, 0, width, height);
    c.textBaseline = 'middle';
    c.font = '600 15px Figtree';
    names.forEach((name, i) => {
      const y = lane * (i + .5);
      c.fillStyle = '#fff';
      c.fillText(name, 14, y);
      c.fillStyle = '#ffffff24';
      c.fillRect(from, y - 1, to - from, 2);
      c.fillStyle = LANES[i];
      c.beginPath();
      c.arc(from + (to - from) * at[i], y, Math.min(13, lane * .34), 0, 7);
      c.fill();
    });
  });
  motion.Restart();
  bar(place, button('Race again', () => motion.Restart()));
  return () => { ball.stop(); race.stop(); };
};
