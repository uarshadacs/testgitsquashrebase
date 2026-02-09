namespace GitSandbox.Models.Configurations;

public sealed class AnimalGenusConfiguration : IEntityTypeConfiguration<AnimalGenus>
{
    public void Configure(EntityTypeBuilder<AnimalGenus> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Name)
            .HasMaxLength(50)
            .IsRequired();

        // Enforce genus name unique within a family
        builder.HasIndex(x => new { x.FamilyId, x.Name }).IsUnique();

        builder.HasOne(x => x.Family)
            .WithMany(f => f.Genera)
            .HasForeignKey(x => x.FamilyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Species)
            .WithOne(s => s.Genus)
            .HasForeignKey(s => s.GenusId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}