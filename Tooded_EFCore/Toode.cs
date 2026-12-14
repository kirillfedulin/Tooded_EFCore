using Microsoft.EntityFrameworkCore;

namespace Tooded_EFCore;

public class Toode
{
    public int Id { get; set; }
    public string Toodenimetus { get; set; } = string.Empty;
    public int Kogus { get; set; }

    [Precision(18, 2)]
    public decimal Hind { get; set; }

    public byte[]? Pilt { get; set; }
    public int KategooriaId { get; set; }
    public Kategooria? Kategooria { get; set; }
}
