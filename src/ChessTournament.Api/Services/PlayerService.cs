using ChessTournament.Api.Data;
using ChessTournament.Api.DTOs;
using ChessTournament.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ChessTournament.Api.Services;

public class PlayerService(AppDbContext db)
{
    public async Task<List<PlayerDto>> GetAllAsync(int tournamentId)
    {
        if (!await db.Tournaments.AnyAsync(t => t.Id == tournamentId))
            throw AppException.NotFound("Tournament");

        return await db.Players
            .Where(p => p.TournamentId == tournamentId)
            .OrderByDescending(p => p.Rating).ThenBy(p => p.Name)
            .Select(p => new PlayerDto(p.Id, p.Name, p.Rating, p.Club))
            .ToListAsync();
    }

    public async Task<PlayerDto> AddAsync(int tournamentId, CreatePlayerDto dto)
    {
        await EnsureNotStartedAsync(tournamentId);

        var player = new Player
        {
            TournamentId = tournamentId,
            Name = dto.Name.Trim(),
            Rating = dto.Rating!.Value,
            Club = string.IsNullOrWhiteSpace(dto.Club) ? null : dto.Club.Trim()
        };
        db.Players.Add(player);
        await db.SaveChangesAsync();
        return player.ToDto();
    }

    public async Task RemoveAsync(int tournamentId, int playerId)
    {
        await EnsureNotStartedAsync(tournamentId);

        var player = await db.Players.FirstOrDefaultAsync(p => p.Id == playerId && p.TournamentId == tournamentId)
            ?? throw AppException.NotFound("Player");
        db.Players.Remove(player);
        await db.SaveChangesAsync();
    }

    private async Task EnsureNotStartedAsync(int tournamentId)
    {
        var tournament = await db.Tournaments
            .Where(t => t.Id == tournamentId)
            .Select(t => new { Started = t.Rounds.Any() })
            .FirstOrDefaultAsync()
            ?? throw AppException.NotFound("Tournament");

        if (tournament.Started)
            throw AppException.Conflict("Players can't be changed after the pairings are generated.");
    }
}
