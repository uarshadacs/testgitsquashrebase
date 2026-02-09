namespace GitSandbox.Models.Configurations;

public sealed class AnimalFamilyConfiguration : IEntityTypeConfiguration<AnimalFamily>
{
    public void Configure(EntityTypeBuilder<AnimalFamily> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Name)
            .HasMaxLength(50)
            .IsRequired();

        // Family names unique globally (adjust if needed)
        builder.HasIndex(x => x.Name).IsUnique();

        builder.HasMany(x => x.Genera)
            .WithOne(g => g.Family)
            .HasForeignKey(g => g.FamilyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}