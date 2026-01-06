using Microsoft.EntityFrameworkCore;
using JustBearMacros.Api.Entities;

namespace JustBearMacros.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Store> Stores => Set<Store>();
}
