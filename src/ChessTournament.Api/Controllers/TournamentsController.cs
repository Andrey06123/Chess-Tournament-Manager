using ChessTournament.Api.DTOs;
using ChessTournament.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChessTournament.Api.Controllers;

[ApiController]
[Route("api/tournaments")]
public class TournamentsController(TournamentService tournaments, StandingsService standings) : ControllerBase
{
    [HttpGet]
    public Task<List<TournamentDto>> GetAll() => tournaments.GetAllAsync();

    [HttpGet("{id:int}")]
    public Task<TournamentDto> Get(int id) => tournaments.GetAsync(id);

    [HttpPost]
    public async Task<ActionResult<TournamentDto>> Create(CreateTournamentDto dto)
    {
        var created = await tournaments.CreateAsync(dto);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpGet("{id:int}/standings")]
    public Task<List<StandingDto>> GetStandings(int id) => standings.GetAsync(id);
}
