using System.ComponentModel.DataAnnotations;

namespace ChessTournament.Api.DTOs;

public enum TournamentStatus
{
    Setup,
    InProgress,
    Finished
}

public record CreateTournamentDto(
    [Required, StringLength(120)] string Name,
    [Required] DateOnly? Date,
    [Required, StringLength(120)] string Location);

public record TournamentDto(
    int Id,
    string Name,
    DateOnly Date,
    string Location,
    int PlayerCount,
    int GamesPlayed,
    int GamesTotal)
{
    public TournamentStatus Status =>
        GamesTotal == 0 ? TournamentStatus.Setup
        : GamesPlayed < GamesTotal ? TournamentStatus.InProgress
        : TournamentStatus.Finished;
}
