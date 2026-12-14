class Html {
  constructor(value) { this.value = value; }
  toString() { return this.value; }
}

const entities = { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' };

function toHtml(value) {
  if (value === null || value === undefined || value === false) return '';
  if (value instanceof Html) return value.value;
  if (Array.isArray(value)) return value.map(toHtml).join('');
  return String(value).replace(/[&<>"']/g, c => entities[c]);
}

// Template tag that escapes every inserted value unless it is html itself
export const html = (strings, ...values) =>
  new Html(strings.reduce((out, s, i) => out + toHtml(values[i - 1]) + s));

export const icon = (name, extra = '') =>
  html`<svg class="icon ${extra}" aria-hidden="true"><use href="#${name}"/></svg>`;

export const formatDate = date =>
  new Date(`${date}T00:00`).toLocaleDateString('en-GB', { day: 'numeric', month: 'short', year: 'numeric' });

export function formatPoints(points) {
  const whole = Math.floor(points);
  return points === whole ? String(whole) : `${whole || ''}½`;
}

export const pageHeader = (title, tournament) => html`
  <header class="page-header">
    <div>
      <h1>${title}</h1>
      <p class="muted"><strong>${tournament.name}</strong> · ${tournament.location} · ${formatDate(tournament.date)}</p>
    </div>
  </header>`;

let toastTimer;
export function showError(message) {
  const el = document.getElementById('toast');
  el.textContent = message;
  el.className = 'show';
  clearTimeout(toastTimer);
  toastTimer = setTimeout(() => { el.className = ''; }, 5000);
}

export function confirmDialog(title, text, action) {
  const dialog = document.createElement('dialog');
  dialog.innerHTML = html`
    <form method="dialog">
      <h2>${title}</h2>
      <p class="muted">${text}</p>
      <div class="actions">
        <button class="btn" value="cancel">Cancel</button>
        <button class="btn primary" value="ok" autofocus>${action}</button>
      </div>
    </form>`;
  document.body.append(dialog);
  dialog.showModal();
  return new Promise(resolve => dialog.addEventListener('close', () => {
    dialog.remove();
    resolve(dialog.returnValue === 'ok');
  }));
}
