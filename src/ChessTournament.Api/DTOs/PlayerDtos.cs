using System.ComponentModel.DataAnnotations;

namespace ChessTournament.Api.DTOs;

public record CreatePlayerDto(
    [Required, StringLength(100)] string Name,
    [Required, Range(0, 3500)] int? Rating,
    [StringLength(100)] string? Club);

public record PlayerDto(int Id, string Name, int Rating, string? Club);
