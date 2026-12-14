# Chess Tournament Manager

Web app for running round-robin chess tournaments: add the players, generate the pairings, enter the results and follow the standings.

![Rounds](docs/rounds.png)

| Standings | Phone |
|---|---|
| ![Standings](docs/standings.png) | ![Rounds on a phone](docs/phone.png) |

## Features

- Round-robin pairings with balanced colors, and a bye when the number of players is odd
- Results can be entered, changed or cleared
- Standings with points and Sonneborn-Berger tie-break, updated after every result
- Works on desktop and phone

## Tech

ASP.NET Core (.NET 10), Entity Framework Core, PostgreSQL, plain HTML/CSS/JavaScript, xUnit

## Setup

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download) and [Docker](https://www.docker.com/).

```
git clone https://github.com/Andrey06123/Chess-Tournament-Manager.git
cd Chess-Tournament-Manager
docker compose up -d --wait
dotnet run --project src/ChessTournament.Api
```

Open http://localhost:5024. The tables and sample data are created on the first run.

To use your own PostgreSQL server, change the connection string in `src/ChessTournament.Api/appsettings.json`.

Run the tests:

```
dotnet test
```

## API

| Method | Route | |
|---|---|---|
| GET, POST | `/api/tournaments` | List or create tournaments |
| GET | `/api/tournaments/{id}` | Tournament details |
| GET, POST | `/api/tournaments/{id}/players` | List or add players |
| DELETE | `/api/tournaments/{id}/players/{playerId}` | Remove a player |
| GET, POST | `/api/tournaments/{id}/rounds` | Show or generate pairings |
| PUT | `/api/games/{id}/result` | Set the result: `WhiteWin`, `Draw`, `BlackWin` or `null` |
| GET | `/api/tournaments/{id}/standings` | Standings |

## Notes

- Pairings follow the Berger tables, with players seeded by rating.
- At least 3 players are needed, and the player list is locked once the pairings are generated.
- A bye gives no points, since everyone gets one when the number of players is odd.
- Players level on both points and Sonneborn-Berger share the same rank.
