using Microsoft.EntityFrameworkCore;
using EventPlatform.Api.Data;
using EventPlatform.Api.Dtos;
using EventPlatform.Api.Entities;

namespace EventPlatform.Api.Services;

public class EventService : IEventService
{
    private readonly AppDbContext _context;

    public EventService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<EventDto>> GetAllAsync()
    {
        var events = await _context.Events
            .AsNoTracking()
            .OrderBy(e => e.Date)
            .Select(e => new EventDto(
                e.Id,
                e.Title,
                e.Description,
                e.Date,
                e.CreatedAt
            ))
            .ToListAsync();

        return events;
    }

    public async Task<EventDto> CreateAsync(CreateEventDto dto)
    {
       // throw new ArgumentException("SERVICE HIT");

        if (string.IsNullOrWhiteSpace(dto.Title))
        {
            throw new ArgumentException("Title is required.");
        }

        if (dto.Date < DateTime.UtcNow)
        {
            throw new ArgumentException("Event date must be in the future.");
        }

        var entity = new Event
        {
            Title = dto.Title,
            Description = dto.Description,
            Date = dto.Date
        };

        _context.Events.Add(entity);
        await _context.SaveChangesAsync();

        return new EventDto(
            entity.Id,
            entity.Title,
            entity.Description,
            entity.Date,
            entity.CreatedAt
        );
    }
    
    public async Task<EventDto?> GetByIdAsync(Guid id)
    {
        return await _context.Events
            .AsNoTracking()
            .Where(e => e.Id == id)
            .Select(e => new EventDto(
                e.Id,
                e.Title,
                e.Description,
                e.Date,
                e.CreatedAt
            ))
            .FirstOrDefaultAsync();
    }

}
