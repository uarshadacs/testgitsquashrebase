
namespace GitSandbox.Utils;

public class DbSeedHelper
{
    // Families
    private readonly Guid _felidaeId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly Guid _canidaeId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    // Genera
    private readonly Guid _felisId = Guid.Parse("33333333-3333-3333-3333-333333333333");
    private readonly Guid _pantheraId = Guid.Parse("44444444-4444-4444-4444-444444444444");
    private readonly Guid _canisId = Guid.Parse("55555555-5555-5555-5555-555555555555");
    private readonly Guid _vulpesId = Guid.Parse("66666666-6666-6666-6666-666666666666");

    // Species
    private readonly Guid _catusId = Guid.Parse("77777777-7777-7777-7777-777777777777");
    private readonly Guid _leoId = Guid.Parse("88888888-8888-8888-8888-888888888888");
    private readonly Guid _oncaId = Guid.Parse("99999999-9999-9999-9999-999999999999");
    private readonly Guid _lupusId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    private readonly Guid _familiarisId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
    private readonly Guid _zerdaId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");

    public void Apply(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AnimalFamily>().HasData(
            new AnimalFamily
            {
                Id = _felidaeId,
                Name = "Felidae"
            },
            new AnimalFamily
            {
                Id = _canidaeId,
                Name = "Canidae"
            }
        );

        modelBuilder.Entity<AnimalGenus>().HasData(
            new AnimalGenus
            {
                Id = _felisId,
                Name = "Felis",
                FamilyId = _felidaeId
            },
            new AnimalGenus
            {
                Id = _pantheraId,
                Name = "Panthera",
                FamilyId = _felidaeId
            },
            new AnimalGenus
            {
                Id = _canisId,
                Name = "Canis",
                FamilyId = _canidaeId
            },
            new AnimalGenus
            {
                Id = _vulpesId,
                Name = "Vulpes",
                FamilyId = _canidaeId
            }
        );

        modelBuilder.Entity<AnimalSpecies>().HasData(
            new AnimalSpecies
            {
                Id = _catusId,
                Name = "catus",
                GenusId = _felisId
            },
            new AnimalSpecies
            {
                Id = _leoId,
                Name = "leo",
                GenusId = _pantheraId
            },
            new AnimalSpecies
            {
                Id = _oncaId,
                Name = "onca",
                GenusId = _pantheraId
            },
            new AnimalSpecies
            {
                Id = _lupusId,
                Name = "lupus",
                GenusId = _canisId
            },
            new AnimalSpecies
            {
                Id = _familiarisId,
                Name = "familiaris",
                GenusId = _canisId
            },
            new AnimalSpecies
            {
                Id = _zerdaId,
                Name = "zerda",
                GenusId = _vulpesId
            }
        );
    }
}