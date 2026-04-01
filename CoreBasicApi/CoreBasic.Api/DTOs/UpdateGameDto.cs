namespace CoreBasic.Api.DTOs;

public record class UpdateGameDto(
    string name,
    string genre,
    decimal price,
    DateOnly releaseDate
);