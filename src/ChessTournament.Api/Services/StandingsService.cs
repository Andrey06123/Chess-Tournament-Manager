using ChessTournament.Api.Data;
using ChessTournament.Api.DTOs;
using ChessTournament.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ChessTournament.Api.Services;

public class StandingsService(AppDbContext db)
{
    public async Task<List<StandingDto>> GetAsync(int tournamentId)
    {
        var tournament = await db.Tournaments.AsNoTracking()
            .Include(t => t.Players)
            .Include(t => t.Rounds).ThenInclude(r => r.Games)
            .AsSplitQuery()
            .FirstOrDefaultAsync(t => t.Id == tournamentId)
            ?? throw AppException.NotFound("Tournament");

        return Calculate(tournament.Players, tournament.Rounds.SelectMany(r => r.Games));
    }

    public static List<StandingDto> Calculate(IEnumerable<Player> players, IEnumerable<Game> games)
    {
        var rows = players.ToDictionary(p => p.Id, p => new Row(p));
        var played = games.Where(g => g.Result != null).ToList();

        foreach (var game in played)
        {
            var whiteScore = WhiteScore(game);
            rows[game.WhitePlayerId].Add(whiteScore);
            rows[game.BlackPlayerId].Add(1 - whiteScore);
        }

        // Sonneborn-Berger: full points of beaten opponents plus half the points of drawn ones.
        // Needs the final points, so it can't be done in the loop above.
        foreach (var game in played)
        {
            var white = rows[game.WhitePlayerId];
            var black = rows[game.BlackPlayerId];
            var whiteScore = WhiteScore(game);
            white.SonnebornBerger += whiteScore * black.Points;
            black.SonnebornBerger += (1 - whiteScore) * white.Points;
        }

        var sorted = rows.Values
            .OrderByDescending(r => r.Points)
            .ThenByDescending(r => r.SonnebornBerger)
            .ThenBy(r => r.Player.Name)
            .ToList();

        // Players equal on points and tie-break share the same rank
        return sorted.Select(r => new StandingDto(
            1 + sorted.FindIndex(x => x.Points == r.Points && x.SonnebornBerger == r.SonnebornBerger),
            r.Player.ToDto(),
            r.Wins + r.Draws + r.Losses,
            r.Wins, r.Draws, r.Losses,
            r.Points,
            r.SonnebornBerger)).ToList();
    }

    private static decimal WhiteScore(Game game) => game.Result switch
    {
        GameResult.WhiteWin => 1m,
        GameResult.Draw => 0.5m,
        _ => 0m
    };

    private class Row(Player player)
    {
        public Player Player { get; } = player;
        public int Wins { get; private set; }
        public int Draws { get; private set; }
        public int Losses { get; private set; }
        public decimal Points => Wins + Draws * 0.5m;
        public decimal SonnebornBerger { get; set; }

        public void Add(decimal score)
        {
            if (score == 1m) Wins++;
            else if (score == 0.5m) Draws++;
            else Losses++;
        }
    }
}
