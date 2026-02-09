namespace GitSandbox.Models;

public class AnimalFamily
{
    public Guid Id { get; set; }
    [MaxLength(50)]
    public string Name { get; set; } = null!;
    public ICollection<AnimalGenus> Genera { get; init; } = new List<AnimalGenus>();
}

public class AnimalGenus
{
    public Guid Id { get; set; }
    [MaxLength(50)]
    public string Name { get; set; } = null!;

    // FK + navigation
    public Guid FamilyId { get; set; }
    public AnimalFamily Family { get; set; } = null!;

    public ICollection<AnimalSpecies> Species { get; init; } = new List<AnimalSpecies>();
}

public class AnimalSpecies
{
    public Guid Id { get; set; }
    [MaxLength(50)]
    public string Name { get; set; } = null!;

    // FK + navigation
    public Guid GenusId { get; set; }
    public AnimalGenus Genus { get; set; } = null!;

    public ICollection<Animal> Animals { get; init; } = new List<Animal>();
}

public class Animal
{
    public Guid Id { get; set; }
    [MaxLength(50)]
    public string? Name { get; set; }

    // FK + navigation
    public Guid SpeciesId { get; set; }
    public AnimalSpecies Species { get; set; } = null!;
}