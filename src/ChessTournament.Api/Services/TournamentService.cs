using System.Linq.Expressions;
using ChessTournament.Api.Data;
using ChessTournament.Api.DTOs;
using ChessTournament.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ChessTournament.Api.Services;

public class TournamentService(AppDbContext db)
{
    private static readonly Expression<Func<Tournament, TournamentDto>> Projection = t => new TournamentDto(
        t.Id, t.Name, t.Date, t.Location,
        t.Players.Count,
        t.Rounds.SelectMany(r => r.Games).Count(g => g.Result != null),
        t.Rounds.SelectMany(r => r.Games).Count());

    public Task<List<TournamentDto>> GetAllAsync() =>
        db.Tournaments
            .OrderByDescending(t => t.Date).ThenByDescending(t => t.Id)
            .Select(Projection)
            .ToListAsync();

    public async Task<TournamentDto> GetAsync(int id) =>
        await db.Tournaments.Where(t => t.Id == id).Select(Projection).FirstOrDefaultAsync()
        ?? throw AppException.NotFound("Tournament");

    public async Task<TournamentDto> CreateAsync(CreateTournamentDto dto)
    {
        var tournament = new Tournament
        {
            Name = dto.Name.Trim(),
            Date = dto.Date!.Value,
            Location = dto.Location.Trim()
        };
        db.Tournaments.Add(tournament);
        await db.SaveChangesAsync();
        return await GetAsync(tournament.Id);
    }
}
