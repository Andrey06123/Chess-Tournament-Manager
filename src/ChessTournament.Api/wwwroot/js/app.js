import { api } from './api.js';
import { html } from './ui.js';
import { tournamentsView } from './views/tournaments.js';
import { playersView } from './views/players.js';
import { roundsView } from './views/rounds.js';
import { standingsView } from './views/standings.js';

const views = {
  tournaments: tournamentsView,
  players: playersView,
  rounds: roundsView,
  standings: standingsView
};

const main = document.getElementById('main');
let cleanup = null;
let navigation = 0;

// The menu links have no id, so they open the tournament that was used last
async function currentTournamentId() {
  const all = await api.tournaments();
  const last = all.find(t => t.id === Number(localStorage.getItem('tournament')));
  return (last ?? all.find(t => t.status === 'InProgress') ?? all[0])?.id;
}

async function navigate() {
  const current = ++navigation;
  cleanup?.();
  cleanup = null;

  const [, name, id] = location.hash.split('/');
  const view = Object.hasOwn(views, name) ? name : 'tournaments';
  const page = document.createElement('div');
  let stop;

  try {
    if (view === 'tournaments') {
      await tournamentsView(page);
    } else if (!id) {
      const tournamentId = await currentTournamentId();
      if (current === navigation)
        location.replace(tournamentId ? `#/${view}/${tournamentId}` : '#/tournaments');
      return;
    } else {
      const tournament = await api.tournament(id);
      localStorage.setItem('tournament', id);
      stop = await views[view](page, tournament);
    }
  } catch (error) {
    page.innerHTML = html`
      <div class="empty">
        <h1>This page didn't load</h1>
        <p class="muted">${error.message}</p>
        <a class="btn" href="#/tournaments">Go to tournaments</a>
      </div>`;
  }

  // The user moved on while this page was loading
  if (current !== navigation) {
    stop?.();
    return;
  }

  cleanup = stop;
  main.replaceChildren(page);
  updateMenu(view);
}

function updateMenu(view) {
  for (const link of document.querySelectorAll('nav a')) {
    if (link.dataset.view === view) link.setAttribute('aria-current', 'page');
    else link.removeAttribute('aria-current');
  }
  document.title = `${view[0].toUpperCase()}${view.slice(1)} · Chess Tournament Manager`;
}

window.addEventListener('hashchange', () => {
  window.scrollTo(0, 0);
  navigate();
});
navigate();
