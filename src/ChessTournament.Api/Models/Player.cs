namespace ChessTournament.Api.Models;

public class Player
{
    public int Id { get; set; }
    public int TournamentId { get; set; }
    public required string Name { get; set; }
    public int Rating { get; set; }
    public string? Club { get; set; }

    public Tournament? Tournament { get; set; }
}
