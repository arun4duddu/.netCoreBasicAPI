namespace CoreBasic.Api.DTOs;

public record class CreateGamedto(
    string name,
    string genre,
    decimal price,
    DateOnly releaseDate
);