namespace ChessTournament.Api.Models;

public class Round
{
    public int Id { get; set; }
    public int TournamentId { get; set; }
    public int Number { get; set; }

    // Only set when the number of players is odd
    public int? ByePlayerId { get; set; }

    public Tournament? Tournament { get; set; }
    public Player? ByePlayer { get; set; }
    public List<Game> Games { get; set; } = [];
}
