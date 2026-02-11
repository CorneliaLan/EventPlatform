namespace EventPlatform.Api.Dtos;

public record CreateEventDto(
    string Title,
    string Description,
    DateTime Date
);
