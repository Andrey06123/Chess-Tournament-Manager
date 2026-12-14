namespace ChessTournament.Api.DTOs;

public record StandingDto(
    int Rank,
    PlayerDto Player,
    int Played,
    int Wins,
    int Draws,
    int Losses,
    decimal Points,
    decimal SonnebornBerger);
