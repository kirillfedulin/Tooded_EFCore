using Microsoft.EntityFrameworkCore;

namespace Tooded_EFCore;

[Index(nameof(Email), IsUnique = true)]
public class Kasutaja
{
    public int Id { get; set; }
    public string Nimi { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string ParoolHash { get; set; } = string.Empty;
    public string Roll { get; set; } = "kasutaja";
}
