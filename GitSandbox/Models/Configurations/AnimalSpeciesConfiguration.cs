namespace GitSandbox.Models.Configurations;

public sealed class AnimalSpeciesConfiguration : IEntityTypeConfiguration<AnimalSpecies>
{
    public void Configure(EntityTypeBuilder<AnimalSpecies> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Name)
            .HasMaxLength(50)
            .IsRequired();

        // Enforce species name unique within a genus
        builder.HasIndex(x => new { x.GenusId, x.Name }).IsUnique();

        builder.HasOne(x => x.Genus)
            .WithMany(g => g.Species)
            .HasForeignKey(x => x.GenusId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}