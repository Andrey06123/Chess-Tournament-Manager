import { api } from '../api.js';
import { html, icon, pageHeader, showError } from '../ui.js';
import { standingsTable } from './standings.js';

const results = [
  { value: 'WhiteWin', text: '1-0', label: 'White wins' },
  { value: 'Draw', text: '½-½', label: 'Draw' },
  { value: 'BlackWin', text: '0-1', label: 'Black wins' }
];

const side = (player, color) => html`
  <div class="side">
    ${icon('pawn', `piece ${color}`)}
    <span><span class="name">${player.name}</span><small>${player.rating}</small></span>
  </div>`;

const gameRow = g => html`
  <tr data-game="${g.id}">
    <td class="board-cell"><span class="square ${g.board % 2 ? 'light' : 'dark'}">${g.board}</span></td>
    <td>${side(g.white, 'white')}</td>
    <td class="result-cell">
      <div class="result" role="group" aria-label="${g.white.name} against ${g.black.name}">
        ${results.map(r => html`
          <button data-result="${r.value}" aria-label="${r.label}" aria-pressed="${g.result === r.value}">${r.text}</button>`)}
      </div>
    </td>
    <td>${side(g.black, 'black')}</td>
  </tr>`;

const roundTable = round => html`
  <div class="panel">
    <table class="games">
      <thead><tr><th>Board</th><th>White</th><th class="result-cell">Result</th><th>Black</th></tr></thead>
      <tbody>${round.games.map(gameRow)}</tbody>
    </table>
    ${round.bye && html`<p class="bye"><strong>${round.bye.name}</strong> has a bye this round</p>`}
  </div>`;

const isDone = round => round.games.every(g => g.result);

export async function roundsView(root, tournament) {
  const [rounds, standings] = await Promise.all([api.rounds(tournament.id), api.standings(tournament.id)]);

  if (!rounds.length) {
    root.innerHTML = html`
      ${pageHeader('Rounds', tournament)}
      <div class="empty">
        ${icon('board')}
        <p>No pairings yet. They are generated from the player list.</p>
        <a class="btn primary" href="#/players/${tournament.id}">Go to players</a>
      </div>`;
    return;
  }

  let selected = rounds.find(r => !isDone(r)) ?? rounds.at(-1);
  let latestRequest = 0;

  root.innerHTML = html`
    ${pageHeader('Rounds', tournament)}
    <div class="round-tabs" role="group" aria-label="Choose a round">
      ${rounds.map(r => html`<button data-round="${r.number}">${r.number}</button>`)}
    </div>
    <div class="split">
      <section>
        <h2 id="round-title"></h2>
        <div id="games"></div>
        <p class="muted hint">Press a selected result again to clear it.</p>
      </section>
      <section>
        <h2>Live standings</h2>
        <div id="standings">${standingsTable(standings, true)}</div>
      </section>
    </div>`;

  const tabs = root.querySelector('.round-tabs');
  const games = root.querySelector('#games');

  function updateTabs() {
    for (const tab of tabs.children) {
      const round = rounds[tab.dataset.round - 1];
      tab.classList.toggle('done', isDone(round));
      tab.setAttribute('aria-pressed', round === selected);
      tab.setAttribute('aria-label', `Round ${round.number}${isDone(round) ? ', finished' : ''}`);
    }
  }

  function showRound(round) {
    selected = round;
    root.querySelector('#round-title').textContent = `Round ${round.number} of ${rounds.length}`;
    games.innerHTML = roundTable(round);
    updateTabs();
  }

  async function updateStandings() {
    const request = ++latestRequest;
    const rows = await api.standings(tournament.id);
    if (request === latestRequest)
      root.querySelector('#standings').innerHTML = standingsTable(rows, true);
  }

  showRound(selected);

  tabs.addEventListener('click', event => {
    const tab = event.target.closest('button');
    if (tab) showRound(rounds[tab.dataset.round - 1]);
  });

  games.addEventListener('click', async event => {
    const button = event.target.closest('[data-result]');
    if (!button) return;

    const row = button.closest('tr');
    const game = selected.games.find(g => g.id === Number(row.dataset.game));
    if (game.saving) return;

    game.saving = true;
    try {
      const result = game.result === button.dataset.result ? null : button.dataset.result;
      game.result = (await api.setResult(game.id, result)).result;
      for (const b of row.querySelectorAll('[data-result]'))
        b.setAttribute('aria-pressed', b.dataset.result === game.result);
      updateTabs();
      await updateStandings();
    } catch (e) {
      showError(e.message);
    } finally {
      game.saving = false;
    }
  });
}
