namespace medical_quote.Entities;

public class Specialty(string name)
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = name;
}
