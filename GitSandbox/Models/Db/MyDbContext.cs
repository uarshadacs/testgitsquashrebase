using GitSandbox.Utils;

namespace GitSandbox.Models.Db;

public class MyDbContext(DbContextOptions<MyDbContext> options) : DbContext(options)
{
    public DbSet<AnimalFamily> Families { get; set; }
    public DbSet<AnimalGenus> Genera { get; set; }
    public DbSet<AnimalSpecies> Species { get; set; }
    public DbSet<Animal> Animals { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MyDbContext).Assembly);
        new DbSeedHelper().Apply(modelBuilder);
    }
}