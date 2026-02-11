using Microsoft.EntityFrameworkCore;
using EventPlatform.Api.Entities;

namespace EventPlatform.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Event> Events => Set<Event>();
}
