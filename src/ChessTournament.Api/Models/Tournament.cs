namespace ChessTournament.Api.Models;

public class Tournament
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public DateOnly Date { get; set; }
    public required string Location { get; set; }

    public List<Player> Players { get; set; } = [];
    public List<Round> Rounds { get; set; } = [];
}
