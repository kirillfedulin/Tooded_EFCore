namespace Tooded_EFCore;

public class Kategooria
{
    public int Id { get; set; }
    public string Nimi { get; set; } = string.Empty;
    public ICollection<Toode> Tooded { get; set; } = new List<Toode>();
}
