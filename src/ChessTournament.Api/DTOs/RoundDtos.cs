using ChessTournament.Api.Models;

namespace ChessTournament.Api.DTOs;

public record RoundDto(int Number, PlayerDto? Bye, List<GameDto> Games);

public record GameDto(int Id, int Board, PlayerDto White, PlayerDto Black, GameResult? Result);

public class SetResultDto
{
    // null clears a result that was entered by mistake
    public required GameResult? Result { get; set; }
}
