namespace CoreBasic.Api.DTOs;

public record Gamedto(
    int id,
    string name,
    string genre,
    decimal price,
    DateOnly releaseDate
);