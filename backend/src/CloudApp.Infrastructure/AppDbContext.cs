using CloudApp.Domain;
using Microsoft.EntityFrameworkCore;

namespace CloudApp.Infrastructure;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Device> Devices => Set<Device>();
}
