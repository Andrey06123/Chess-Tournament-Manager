namespace ChessTournament.Api.Models;

public class Game
{
    public int Id { get; set; }
    public int RoundId { get; set; }
    public int Board { get; set; }
    public int WhitePlayerId { get; set; }
    public int BlackPlayerId { get; set; }

    // Null until the game is played
    public GameResult? Result { get; set; }

    public Round? Round { get; set; }
    public Player? WhitePlayer { get; set; }
    public Player? BlackPlayer { get; set; }
}
