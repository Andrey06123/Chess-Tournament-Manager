import { api } from '../api.js';
import { html, icon, formatDate } from '../ui.js';

const statusText = { Setup: 'Not started', InProgress: 'In progress', Finished: 'Finished' };
const nextView = { Setup: 'players', InProgress: 'rounds', Finished: 'standings' };

const card = t => html`
  <a class="card" href="#/${nextView[t.status]}/${t.id}">
    <span class="status ${t.status.toLowerCase()}">${statusText[t.status]}</span>
    <h2>${t.name}</h2>
    <p class="muted">${t.location} · ${formatDate(t.date)}</p>
    <div class="card-foot">
      <span>${icon('pawn')} ${t.playerCount} ${t.playerCount === 1 ? 'player' : 'players'}</span>
      ${t.gamesTotal > 0 && html`<span>${t.gamesPlayed} of ${t.gamesTotal} games played</span>`}
    </div>
    <div class="progress"><i style="width:${t.gamesTotal ? 100 * t.gamesPlayed / t.gamesTotal : 0}%"></i></div>
  </a>`;

export async function tournamentsView(root) {
  const tournaments = await api.tournaments();

  root.innerHTML = html`
    <header class="page-header">
      <h1>Tournaments</h1>
      <button class="btn primary" id="new">New tournament</button>
    </header>
    ${tournaments.length
      ? html`<div class="cards">${tournaments.map(card)}</div>`
      : html`<div class="empty">${icon('rook')}<p>No tournaments yet. Create the first one to add players.</p></div>`}
    <dialog aria-labelledby="dialog-title">
      <form>
        <h2 id="dialog-title">New tournament</h2>
        <label>Name <input name="name" maxlength="120" required autocomplete="off"></label>
        <label>Date <input name="date" type="date" max="9999-12-31" required></label>
        <label>Location <input name="location" maxlength="120" required autocomplete="off"></label>
        <p class="form-error" role="alert"></p>
        <div class="actions">
          <button class="btn" type="button" id="cancel">Cancel</button>
          <button class="btn primary">Create tournament</button>
        </div>
      </form>
    </dialog>`;

  const dialog = root.querySelector('dialog');
  const form = root.querySelector('form');
  const error = root.querySelector('.form-error');

  root.querySelector('#new').addEventListener('click', () => {
    form.reset();
    error.textContent = '';
    dialog.showModal();
  });
  root.querySelector('#cancel').addEventListener('click', () => dialog.close());

  form.addEventListener('submit', async event => {
    event.preventDefault();
    const button = form.querySelector('.primary');
    button.disabled = true;
    try {
      const created = await api.createTournament(Object.fromEntries(new FormData(form)));
      location.hash = `#/players/${created.id}`;
    } catch (e) {
      error.textContent = e.message;
      button.disabled = false;
    }
  });
}
