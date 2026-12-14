using ChessTournament.Api.Models;
using ChessTournament.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace ChessTournament.Api.Data;

public static class SampleData
{
    public static async Task SeedAsync(AppDbContext db, PairingService pairing)
    {
        if (await db.Tournaments.AnyAsync())
            return;

        var autumn = new Tournament
        {
            Name = "Autumn Masters", Date = new DateOnly(2026, 10, 17), Location = "Sofia",
            Players =
            [
                new() { Name = "Viktor Dimov", Rating = 2410, Club = "Sofia Knights" },
                new() { Name = "Elena Markova", Rating = 2385, Club = "Black Sea Chess" },
                new() { Name = "Jonas Weber", Rating = 2340, Club = "SK Lindenau" },
                new() { Name = "Marta Kowalska", Rating = 2295, Club = "Hetman Krakow" },
                new() { Name = "Nikolay Iliev", Rating = 2240, Club = "Sofia Knights" },
                new() { Name = "Luca Ferri", Rating = 2180 }
            ]
        };
        var winter = new Tournament
        {
            Name = "Winter Club Championship", Date = new DateOnly(2026, 12, 5), Location = "Plovdiv",
            Players =
            [
                new() { Name = "Georgi Stanev", Rating = 2105, Club = "Trimontium" },
                new() { Name = "Anna Petkova", Rating = 2060, Club = "Trimontium" },
                new() { Name = "David Novak", Rating = 1985, Club = "Dama Brno" },
                new() { Name = "Simona Koleva", Rating = 1940, Club = "Rook & Roll" },
                new() { Name = "Petar Angelov", Rating = 1890, Club = "Rook & Roll" },
                new() { Name = "Clara Jensen", Rating = 1835 },
                new() { Name = "Martin Hristov", Rating = 1770, Club = "Trimontium" }
            ]
        };
        var spring = new Tournament
        {
            Name = "Spring Rapid Open", Date = new DateOnly(2027, 3, 20), Location = "Varna",
            Players =
            [
                new() { Name = "Elena Markova", Rating = 2385, Club = "Black Sea Chess" },
                new() { Name = "Boris Tenev", Rating = 2015, Club = "Black Sea Chess" },
                new() { Name = "Ivana Ruseva", Rating = 1920 },
                new() { Name = "Tomas Horak", Rating = 1865, Club = "Dama Brno" }
            ]
        };

        db.Tournaments.AddRange(autumn, winter, spring);
        await db.SaveChangesAsync();

        // One string per round, one character per board: 1 = White wins, = is a draw, 0 = Black wins
        AddRounds(autumn, pairing, "1=1", "011", "=10", "1=0", "01=");
        AddRounds(winter, pairing, "1=0", "=11", "01=", "1");
        await db.SaveChangesAsync();
    }

    private static void AddRounds(Tournament tournament, PairingService pairing, params string[] results)
    {
        var ids = tournament.Players.OrderByDescending(p => p.Rating).Select(p => p.Id).ToList();
        tournament.Rounds.AddRange(pairing.Generate(ids).Select(RoundService.ToRound));

        for (var r = 0; r < results.Length; r++)
            for (var g = 0; g < results[r].Length; g++)
                tournament.Rounds[r].Games[g].Result = results[r][g] switch
                {
                    '1' => GameResult.WhiteWin,
                    '0' => GameResult.BlackWin,
                    _ => GameResult.Draw
                };
    }
}
