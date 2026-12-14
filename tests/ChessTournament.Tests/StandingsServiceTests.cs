using ChessTournament.Api.Models;
using ChessTournament.Api.Services;

namespace ChessTournament.Tests;

public class StandingsServiceTests
{
    private static Player Player(int id, string name) => new() { Id = id, Name = name, Rating = 2000 };

    private static Game Game(int white, int black, GameResult? result) =>
        new() { WhitePlayerId = white, BlackPlayerId = black, Result = result };

    private readonly Player[] _players = [Player(1, "Ana"), Player(2, "Ben"), Player(3, "Cleo"), Player(4, "Dan")];

    [Fact]
    public void Counts_points_for_wins_draws_and_losses()
    {
        var table = StandingsService.Calculate(_players,
        [
            Game(1, 2, GameResult.WhiteWin),
            Game(3, 1, GameResult.Draw),
            Game(1, 4, GameResult.BlackWin)
        ]);

        var ana = table.Single(s => s.Player.Id == 1);
        Assert.Equal((3, 1, 1, 1, 1.5m), (ana.Played, ana.Wins, ana.Draws, ana.Losses, ana.Points));
    }

    [Fact]
    public void Ignores_games_without_a_result()
    {
        var table = StandingsService.Calculate(_players, [Game(1, 2, null)]);

        Assert.All(table, s => Assert.Equal((0, 0m), (s.Played, s.Points)));
    }

    [Fact]
    public void Sonneborn_berger_breaks_ties()
    {
        // Ana and Ben both finish on 1.5, Cleo on 2 and Dan on 1
        var table = StandingsService.Calculate(_players,
        [
            Game(1, 3, GameResult.WhiteWin),
            Game(2, 4, GameResult.WhiteWin),
            Game(1, 2, GameResult.Draw),
            Game(3, 2, GameResult.WhiteWin),
            Game(4, 1, GameResult.WhiteWin),
            Game(3, 4, GameResult.WhiteWin)
        ]);

        Assert.Equal(["Cleo", "Ana", "Ben", "Dan"], table.Select(s => s.Player.Name));
        Assert.Equal([2.5m, 2.75m, 1.75m, 1.5m], table.Select(s => s.SonnebornBerger));
        Assert.Equal([1, 2, 3, 4], table.Select(s => s.Rank));
    }

    [Fact]
    public void Equal_points_and_tie_break_share_a_rank()
    {
        var table = StandingsService.Calculate(_players,
        [
            Game(1, 3, GameResult.WhiteWin),
            Game(2, 4, GameResult.WhiteWin)
        ]);

        Assert.Equal([1, 1, 3, 3], table.Select(s => s.Rank));
    }
}
