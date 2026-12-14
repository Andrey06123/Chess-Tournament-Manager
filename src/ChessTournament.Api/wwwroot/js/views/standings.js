import { api } from '../api.js';
import { html, icon, pageHeader, formatPoints } from '../ui.js';

const REFRESH_MS = 10000;

const isTop = s => s.rank <= 3 && s.points > 0;

export const standingsTable = (rows, compact = false) => html`
  <div class="panel">
    <table>
      <thead>
        <tr>
          <th class="num">#</th><th>Player</th>
          ${!compact && html`
            <th class="num">Games</th>
            <th class="num wide">Wins</th>
            <th class="num wide">Draws</th>
            <th class="num wide">Losses</th>`}
          <th class="num">Points</th>
          <th class="num"><abbr title="Sonneborn-Berger tie-break">SB</abbr></th>
        </tr>
      </thead>
      <tbody>
        ${rows.map(s => html`
          <tr class="${isTop(s) ? `top top-${s.rank}` : ''}">
            <td class="num"><span class="rank">${s.rank}</span></td>
            <td>
              <span class="name">${s.player.name}</span>
              ${!compact && html`<small>${s.player.rating}${s.player.club && ` · ${s.player.club}`}</small>`}
            </td>
            ${!compact && html`
              <td class="num">${s.played}</td>
              <td class="num wide">${s.wins}</td>
              <td class="num wide">${s.draws}</td>
              <td class="num wide">${s.losses}</td>`}
            <td class="num points">${formatPoints(s.points)}</td>
            <td class="num muted">${s.sonnebornBerger.toFixed(2)}</td>
          </tr>`)}
      </tbody>
    </table>
  </div>`;

function podium(rows) {
  const top = rows.filter(isTop);
  // Ties can put more or fewer than three players here, then the table alone is clearer
  if (top.length !== 3) return '';
  return html`
    <ol class="podium">
      ${top.map(s => html`
        <li class="top-${s.rank}">
          <span class="rank">${s.rank}</span>
          <div><span class="name">${s.player.name}</span><small>${s.player.club ?? s.player.rating}</small></div>
          <strong>${formatPoints(s.points)}</strong>
        </li>`)}
    </ol>`;
}

export async function standingsView(root, tournament) {
  const rows = await api.standings(tournament.id);

  root.innerHTML = html`${pageHeader('Standings', tournament)}<div id="table"></div>`;
  const container = root.querySelector('#table');

  if (!rows.length) {
    container.innerHTML = html`
      <div class="empty">
        ${icon('queen')}
        <p>No players yet. The table appears once players are added.</p>
        <a class="btn primary" href="#/players/${tournament.id}">Add players</a>
      </div>`;
    return;
  }

  function render(data) {
    container.innerHTML = html`
      ${podium(data)}
      ${standingsTable(data)}
      <p class="muted hint">Players level on points are ranked by Sonneborn-Berger (SB).</p>`;
  }

  render(rows);

  // Picks up results entered on another device
  const timer = setInterval(async () => {
    if (document.hidden) return;
    try {
      render(await api.standings(tournament.id));
    } catch {
      // keep the last table and try again next time
    }
  }, REFRESH_MS);
  return () => clearInterval(timer);
}
