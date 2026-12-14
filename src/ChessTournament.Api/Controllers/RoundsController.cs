using ChessTournament.Api.DTOs;
using ChessTournament.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChessTournament.Api.Controllers;

[ApiController]
[Route("api")]
public class RoundsController(RoundService rounds) : ControllerBase
{
    [HttpGet("tournaments/{tournamentId:int}/rounds")]
    public Task<List<RoundDto>> GetAll(int tournamentId) => rounds.GetAllAsync(tournamentId);

    [HttpPost("tournaments/{tournamentId:int}/rounds")]
    public async Task<ActionResult<List<RoundDto>>> Generate(int tournamentId) =>
        StatusCode(StatusCodes.Status201Created, await rounds.GenerateAsync(tournamentId));

    [HttpPut("games/{gameId:int}/result")]
    public Task<GameDto> SetResult(int gameId, SetResultDto dto) => rounds.SetResultAsync(gameId, dto.Result);
}
