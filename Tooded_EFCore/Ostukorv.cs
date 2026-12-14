namespace Tooded_EFCore;

public static class Ostukorv
{
    private static readonly List<OstukorviRida> _ridad = new();

    public static IReadOnlyList<OstukorviRida> Ridad => _ridad;

    public static decimal Kokku => _ridad.Sum(r => r.Summa);

    public static void Lisa(Toode toode, int kogus)
    {
        var olemas = _ridad.FirstOrDefault(r => r.Toode.Id == toode.Id);
        if (olemas != null)
            olemas.Kogus += kogus;
        else
            _ridad.Add(new OstukorviRida { Toode = toode, Kogus = kogus });
    }

    public static void Tyhjenda() => _ridad.Clear();
}
