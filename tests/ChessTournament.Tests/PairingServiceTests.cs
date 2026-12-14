using ChessTournament.Api.Services;

namespace ChessTournament.Tests;

public class PairingServiceTests
{
    private readonly PairingService _service = new();

    private List<PairingRound> Generate(int players) =>
        _service.Generate(Enumerable.Range(1, players).Select(i => i * 10).ToList());

    [Theory]
    [InlineData(3, 3)]
    [InlineData(4, 3)]
    [InlineData(7, 7)]
    [InlineData(8, 7)]
    public void Generates_the_right_number_of_rounds(int players, int rounds)
    {
        Assert.Equal(Enumerable.Range(1, rounds), Generate(players).Select(r => r.Number));
    }

    [Theory]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(7)]
    [InlineData(12)]
    public void Everyone_meets_everyone_exactly_once(int players)
    {
        var pairs = Generate(players)
            .SelectMany(r => r.Games)
            .Select(g => (Math.Min(g.WhiteId, g.BlackId), Math.Max(g.WhiteId, g.BlackId)))
            .ToList();

        Assert.Equal(players * (players - 1) / 2, pairs.Count);
        Assert.Equal(pairs.Count, pairs.Distinct().Count());
        Assert.DoesNotContain(pairs, p => p.Item1 == p.Item2);
    }

    [Theory]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(11)]
    public void Every_player_appears_once_per_round(int players)
    {
        foreach (var round in Generate(players))
        {
            var ids = round.Games.SelectMany(g => new[] { g.WhiteId, g.BlackId }).ToList();
            if (round.ByePlayerId is int bye)
                ids.Add(bye);

            Assert.Equal(players, ids.Count);
            Assert.Equal(players, ids.Distinct().Count());
        }
    }

    [Theory]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(7)]
    [InlineData(10)]
    [InlineData(15)]
    public void Colors_are_balanced(int players)
    {
        var games = Generate(players).SelectMany(r => r.Games).ToList();
        var allowed = players % 2 == 0 ? 1 : 0;

        for (var id = 10; id <= players * 10; id += 10)
        {
            var difference = games.Count(g => g.WhiteId == id) - games.Count(g => g.BlackId == id);
            Assert.InRange(Math.Abs(difference), 0, allowed);
        }
    }

    [Fact]
    public void Odd_number_of_players_gives_everyone_one_bye()
    {
        var byes = Generate(5).Select(r => r.ByePlayerId).ToList();

        Assert.Equal(new int?[] { 10, 20, 30, 40, 50 }, byes.Order());
    }

    [Fact]
    public void Even_number_of_players_has_no_byes()
    {
        Assert.All(Generate(6), r => Assert.Null(r.ByePlayerId));
    }

    [Fact]
    public void Needs_at_least_three_players()
    {
        Assert.Throws<ArgumentException>(() => Generate(2));
    }
}
