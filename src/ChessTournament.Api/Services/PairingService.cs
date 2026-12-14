namespace ChessTournament.Api.Services;

public record Pairing(int WhiteId, int BlackId);

public record PairingRound(int Number, List<Pairing> Games, int? ByePlayerId);

public class PairingService
{
    public const int MinPlayers = 3;

    /// <summary>Round-robin pairings based on the Berger tables.</summary>
    public List<PairingRound> Generate(IReadOnlyList<int> playerIds)
    {
        if (playerIds.Count < MinPlayers)
            throw new ArgumentException($"At least {MinPlayers} players are needed.");

        // With an odd number of players the last seat is empty, and whoever is paired with it has a bye
        var seats = playerIds.Count + playerIds.Count % 2;
        var roundCount = seats - 1;
        var rounds = new List<PairingRound>();

        for (var number = 1; number <= roundCount; number++)
        {
            var games = new List<Pairing>();
            int? bye = null;

            // Two seats meet in the round where their sum matches round + 1
            for (var a = 1; a < seats; a++)
            {
                var b = Mod(number + 1 - a, roundCount);
                if (b == 0)
                    b = roundCount;

                if (a == b)
                {
                    if (seats > playerIds.Count)
                        bye = playerIds[a - 1];
                    else
                        games.Insert(0, a <= seats / 2 ? Pair(a, seats) : Pair(seats, a));
                }
                else if (a < b)
                {
                    games.Add((a + b) % 2 == 1 ? Pair(a, b) : Pair(b, a));
                }
            }

            rounds.Add(new PairingRound(number, games, bye));
        }

        return rounds;

        Pairing Pair(int white, int black) => new(playerIds[white - 1], playerIds[black - 1]);
    }

    private static int Mod(int value, int m) => (value % m + m) % m;
}
