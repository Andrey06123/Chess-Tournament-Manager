using ChessTournament.Api.Data;
using ChessTournament.Api.DTOs;
using ChessTournament.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ChessTournament.Api.Services;

public class RoundService(AppDbContext db, PairingService pairing)
{
    public async Task<List<RoundDto>> GetAllAsync(int tournamentId)
    {
        if (!await db.Tournaments.AnyAsync(t => t.Id == tournamentId))
            throw AppException.NotFound("Tournament");

        var rounds = await db.Rounds.AsNoTracking()
            .Where(r => r.TournamentId == tournamentId)
            .Include(r => r.ByePlayer)
            .Include(r => r.Games).ThenInclude(g => g.WhitePlayer)
            .Include(r => r.Games).ThenInclude(g => g.BlackPlayer)
            .OrderBy(r => r.Number)
            .ToListAsync();

        return rounds.Select(r => r.ToDto()).ToList();
    }

    public async Task<List<RoundDto>> GenerateAsync(int tournamentId)
    {
        var tournament = await db.Tournaments
            .Include(t => t.Players)
            .Include(t => t.Rounds)
            .AsSplitQuery()
            .FirstOrDefaultAsync(t => t.Id == tournamentId)
            ?? throw AppException.NotFound("Tournament");

        if (tournament.Rounds.Count > 0)
            throw AppException.Conflict("The pairings are already generated.");
        if (tournament.Players.Count < PairingService.MinPlayers)
            throw AppException.Conflict($"At least {PairingService.MinPlayers} players are needed to start.");

        var seeded = tournament.Players.OrderByDescending(p => p.Rating).ThenBy(p => p.Id).Select(p => p.Id).ToList();
        tournament.Rounds.AddRange(pairing.Generate(seeded).Select(ToRound));
        await db.SaveChangesAsync();

        return await GetAllAsync(tournamentId);
    }

    public async Task<GameDto> SetResultAsync(int gameId, GameResult? result)
    {
        var game = await db.Games
            .Include(g => g.WhitePlayer)
            .Include(g => g.BlackPlayer)
            .FirstOrDefaultAsync(g => g.Id == gameId)
            ?? throw AppException.NotFound("Game");

        game.Result = result;
        await db.SaveChangesAsync();
        return game.ToDto();
    }

    public static Round ToRound(PairingRound round) => new()
    {
        Number = round.Number,
        ByePlayerId = round.ByePlayerId,
        Games = round.Games.Select((g, i) => new Game
        {
            Board = i + 1,
            WhitePlayerId = g.WhiteId,
            BlackPlayerId = g.BlackId
        }).ToList()
    };
}
