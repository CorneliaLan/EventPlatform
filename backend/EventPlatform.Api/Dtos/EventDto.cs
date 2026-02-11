namespace EventPlatform.Api.Dtos;

public record EventDto(
    Guid Id,
    string Title,
    string Description,
    DateTime Date,
    DateTime CreatedAt
);
