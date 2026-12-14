async function request(method, url, body) {
  let response;
  try {
    response = await fetch(`/api/${url}`, {
      method,
      headers: body ? { 'Content-Type': 'application/json' } : undefined,
      body: body && JSON.stringify(body)
    });
  } catch {
    throw new Error("Can't reach the server. Check that it is running.");
  }

  if (response.status === 204) return null;
  const data = await response.json().catch(() => null);
  if (response.ok) return data;

  const validation = data?.errors && Object.values(data.errors).flat().join(' ');
  throw new Error(validation || data?.detail || 'Something went wrong. Try again.');
}

export const api = {
  tournaments: () => request('GET', 'tournaments'),
  tournament: id => request('GET', `tournaments/${id}`),
  createTournament: data => request('POST', 'tournaments', data),
  players: id => request('GET', `tournaments/${id}/players`),
  addPlayer: (id, data) => request('POST', `tournaments/${id}/players`, data),
  removePlayer: (id, playerId) => request('DELETE', `tournaments/${id}/players/${playerId}`),
  rounds: id => request('GET', `tournaments/${id}/rounds`),
  generateRounds: id => request('POST', `tournaments/${id}/rounds`),
  setResult: (gameId, result) => request('PUT', `games/${gameId}/result`, { result }),
  standings: id => request('GET', `tournaments/${id}/standings`)
};
