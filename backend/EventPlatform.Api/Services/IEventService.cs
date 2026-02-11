using EventPlatform.Api.Dtos;

namespace EventPlatform.Api.Services;

public interface IEventService
{
    Task<IReadOnlyList<EventDto>> GetAllAsync();
    Task<EventDto> CreateAsync(CreateEventDto dto);
    Task<EventDto?> GetByIdAsync(Guid id);
}

