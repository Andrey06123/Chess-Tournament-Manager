import { api } from '../api.js';
import { html, icon, pageHeader, showError, confirmDialog } from '../ui.js';

const MIN_PLAYERS = 3;

const playersTable = (players, locked) => html`
  <div class="panel">
    <table>
      <thead>
        <tr>
          <th class="num">#</th><th>Name</th><th class="num">Rating</th><th class="wide">Club</th>
          ${!locked && html`<th></th>`}
        </tr>
      </thead>
      <tbody>
        ${players.map((p, i) => html`
          <tr>
            <td class="num muted">${i + 1}</td>
            <td><span class="name">${p.name}</span><small class="narrow">${p.club}</small></td>
            <td class="num">${p.rating}</td>
            <td class="wide muted">${p.club ?? '–'}</td>
            ${!locked && html`
              <td class="num"><button class="btn small" data-remove="${p.id}" aria-label="Remove ${p.name}">Remove</button></td>`}
          </tr>`)}
      </tbody>
    </table>
  </div>`;

function summary(count) {
  const missing = MIN_PLAYERS - count;
  if (missing > 0) return `Add ${missing} more ${missing === 1 ? 'player' : 'players'} to start.`;

  const odd = count % 2 === 1;
  const rounds = odd ? count : count - 1;
  return `${count} players, ${rounds} rounds, ${count * (count - 1) / 2} games.`
    + (odd ? ' One player has a bye each round.' : '');
}

export async function playersView(root, tournament) {
  const locked = tournament.status !== 'Setup';
  let players = await api.players(tournament.id);

  if (locked) {
    root.innerHTML = html`
      ${pageHeader('Players', tournament)}
      <p class="note">The pairings are generated, so the player list is locked. <a href="#/rounds/${tournament.id}">Go to rounds</a></p>
      ${playersTable(players, true)}`;
    return;
  }

  root.innerHTML = html`
    ${pageHeader('Players', tournament)}
    <form class="panel add-player">
      <label>Name <input name="name" maxlength="100" required autocomplete="off"></label>
      <label>Rating <input name="rating" type="number" min="0" max="3500" required></label>
      <label>Club (optional) <input name="club" maxlength="100" autocomplete="off"></label>
      <button class="btn">Add player</button>
      <p class="form-error" role="alert"></p>
    </form>
    <div id="list"></div>
    <div class="start">
      <p class="muted" id="summary"></p>
      <button class="btn primary" id="generate">Generate pairings</button>
    </div>`;

  const list = root.querySelector('#list');
  const form = root.querySelector('form');
  const error = root.querySelector('.form-error');
  const generate = root.querySelector('#generate');

  function renderList() {
    list.innerHTML = players.length
      ? playersTable(players, false)
      : html`<div class="empty">${icon('pawn')}<p>No players yet. Add at least ${MIN_PLAYERS} to start.</p></div>`;
    root.querySelector('#summary').textContent = summary(players.length);
    generate.disabled = players.length < MIN_PLAYERS;
  }

  renderList();

  form.addEventListener('submit', async event => {
    event.preventDefault();
    const button = form.querySelector('button');
    const data = Object.fromEntries(new FormData(form));
    button.disabled = true;
    error.textContent = '';
    try {
      await api.addPlayer(tournament.id, { ...data, rating: Number(data.rating) });
      form.reset();
      form.elements.name.focus();
      players = await api.players(tournament.id);
      renderList();
    } catch (e) {
      error.textContent = e.message;
    } finally {
      button.disabled = false;
    }
  });

  list.addEventListener('click', async event => {
    const button = event.target.closest('[data-remove]');
    if (!button) return;
    button.disabled = true;
    try {
      await api.removePlayer(tournament.id, button.dataset.remove);
      players = await api.players(tournament.id);
      renderList();
    } catch (e) {
      showError(e.message);
      button.disabled = false;
    }
  });

  generate.addEventListener('click', async () => {
    const ok = await confirmDialog('Generate pairings?',
      "You can't add or remove players after this.", 'Generate pairings');
    if (!ok) return;
    generate.disabled = true;
    try {
      await api.generateRounds(tournament.id);
      location.hash = `#/rounds/${tournament.id}`;
    } catch (e) {
      showError(e.message);
      generate.disabled = false;
    }
  });
}
