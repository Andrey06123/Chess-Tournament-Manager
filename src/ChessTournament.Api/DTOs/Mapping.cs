using ChessTournament.Api.Models;

namespace ChessTournament.Api.DTOs;

public static class Mapping
{
    public static PlayerDto ToDto(this Player p) => new(p.Id, p.Name, p.Rating, p.Club);

    public static GameDto ToDto(this Game g) =>
        new(g.Id, g.Board, g.WhitePlayer!.ToDto(), g.BlackPlayer!.ToDto(), g.Result);

    public static RoundDto ToDto(this Round r) =>
        new(r.Number, r.ByePlayer?.ToDto(), r.Games.OrderBy(g => g.Board).Select(g => g.ToDto()).ToList());
}
