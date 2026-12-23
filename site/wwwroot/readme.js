import { escape } from './ui.js';

const REPO = 'https://github.com/progklb/groundwork';

/** Turns the plain Markdown of the packages' READMEs into HTML: headings, paragraphs, lists, tables and code. */
export function readmeToHtml(markdown, folder) {
  const link = target => {
    if (/^https?:/.test(target)) return target;
    const path = new URL(target, `https://x/${folder}/`).pathname;
    return `${REPO}/${/\.\w+$/.test(path) ? 'blob' : 'tree'}/main${path}`;
  };
  const inline = text => escape(text).split(/(`[^`]+`)/).map(part => part.startsWith('`')
    ? `<code>${part.slice(1, -1)}</code>`
    : part.replace(/\[([^\]]+)\]\(([^)\s]+)\)/g, (_, label, target) => `<a href="${link(target)}">${label}</a>`).replace(/\*\*(.+?)\*\*/g, '<b>$1</b>')).join('');
  // Links whose label is code are cut in two by the split above, so they are put together first.
  const line = text => inline(text.replace(/\[`([^`]+)`\]\(/g, '[$1]('));

  const lines = markdown.replace(/\r/g, '').split('\n');
  let html = '', i = 0;
  while (i < lines.length) {
    if (lines[i].startsWith('```')) {
      const start = ++i;
      while (i < lines.length && !lines[i].startsWith('```')) i++;
      html += `<pre tabindex="0"><code>${colour(lines.slice(start, i++).join('\n'))}</code></pre>`;
    } else if (lines[i].startsWith('# ')) {
      i++; // the panel already shows the title
    } else if (lines[i].startsWith('#')) {
      html += `<h4>${line(lines[i++].replace(/^#+ /, ''))}</h4>`;
    } else if (lines[i].startsWith('|')) {
      const rows = [];
      while (i < lines.length && lines[i].startsWith('|')) rows.push(lines[i++].split('|').slice(1, -1).map(cell => line(cell.trim())));
      const [head, , ...body] = rows;
      html += `<div class="scroll"><table><tr>${head.map(c => `<th>${c}</th>`).join('')}</tr>${body.map(r => `<tr>${r.map(c => `<td>${c}</td>`).join('')}</tr>`).join('')}</table></div>`;
    } else if (/^\s*- /.test(lines[i])) {
      const items = [];
      while (i < lines.length) {
        if (/^\s*- /.test(lines[i])) items.push(lines[i++].replace(/^\s*- /, ''));
        else if (/^\s+```/.test(lines[i])) {
          const start = ++i;
          while (i < lines.length && !/^\s+```/.test(lines[i])) i++;
          const code = lines.slice(start, i++).map(l => l.replace(/^ {2}/, '')).join('\n');
          items[items.length - 1] = [items[items.length - 1], `<pre tabindex="0"><code>${colour(code)}</code></pre>`];
        } else if (/^\s+\S/.test(lines[i])) items[items.length - 1] += ' ' + lines[i++].trim();
        else if (!lines[i] && /^(\s+\S|- )/.test(lines[i + 1] ?? '')) i++;
        else break;
      }
      html += `<ul>${items.map(item => `<li>${Array.isArray(item) ? line(item[0]) + item[1] : line(item)}</li>`).join('')}</ul>`;
    } else if (lines[i].trim()) {
      const start = i;
      while (i < lines.length && lines[i].trim() && !/^(```|#|\||- )/.test(lines[i])) i++;
      html += `<p>${line(lines.slice(start, i).join(' '))}</p>`;
    } else i++;
  }
  return html;
}

const CODE = /(\/\/.*)|(\$?"(?:[^"\\]|\\.)*")|\b(using|var|new|if|for|foreach|in|enum|out|return|int|float|bool|string|null|true|false|static|readonly|struct|public|private|class|void)\b|\b(\d[\d.]*f?)\b|\b([A-Z]\w*)\b/g;

function colour(code) {
  let html = '', at = 0;
  for (const m of code.matchAll(CODE)) {
    html += escape(code.slice(at, m.index)) + `<i class="${['note', 'text', 'word', 'number', 'type'][m.slice(1).findIndex(Boolean)]}">${escape(m[0])}</i>`;
    at = m.index + m[0].length;
  }
  return html + escape(code.slice(at));
}
