using ChessTournament.Api.DTOs;
using ChessTournament.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChessTournament.Api.Controllers;

[ApiController]
[Route("api/tournaments/{tournamentId:int}/players")]
public class PlayersController(PlayerService players) : ControllerBase
{
    [HttpGet]
    public Task<List<PlayerDto>> GetAll(int tournamentId) => players.GetAllAsync(tournamentId);

    [HttpPost]
    public async Task<ActionResult<PlayerDto>> Add(int tournamentId, CreatePlayerDto dto) =>
        StatusCode(StatusCodes.Status201Created, await players.AddAsync(tournamentId, dto));

    [HttpDelete("{playerId:int}")]
    public async Task<IActionResult> Remove(int tournamentId, int playerId)
    {
        await players.RemoveAsync(tournamentId, playerId);
        return NoContent();
    }
}
