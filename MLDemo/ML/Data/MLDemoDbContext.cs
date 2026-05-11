using Microsoft.EntityFrameworkCore;

namespace MLDemo.ML.Data;

public class MLDemoDbContext : DbContext
{
    public MLDemoDbContext(DbContextOptions<MLDemoDbContext> options)
        : base(options) { }

    public DbSet<MatchTrainingEntry> MatchTrainingEntries { get; set; }
}