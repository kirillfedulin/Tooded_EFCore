namespace Tooded_EFCore.Tests;

public class OmaLoogikaTestid
{
    [Theory]
    [InlineData("2147483648")]
    [InlineData("99999999999")]
    public void LoeKogus_LiigaSuurArv_Ebaonnestub(string tekst)
    {
        Assert.False(ToodeValidaator.LoeKogus(tekst, out _));
    }

    [Fact]
    public void Verify_ParoolTuhikutega_TagastabFalse()
    {
        string rasi = PasswordHelper.Hash("salajane");

        Assert.False(PasswordHelper.Verify(" salajane ", rasi));
    }
}

public class OmaAndmebaasiTestid : AndmebaasiTest
{
    [Fact]
    public void Toode_Kustutamine_EemaldabAinultValitudToote()
    {
        Db.Toodetabel.AddRange(
            new Toode { Toodenimetus = "Vesi", Kogus = 10, Hind = 0.99m, KategooriaId = 1 },
            new Toode { Toodenimetus = "Mahl", Kogus = 5, Hind = 1.50m, KategooriaId = 1 });
        Db.SaveChanges();

        var vesi = Db.Toodetabel.Single(t => t.Toodenimetus == "Vesi");
        Db.Toodetabel.Remove(vesi);
        Db.SaveChanges();

        Assert.Equal(1, Db.Toodetabel.Count());
        Assert.Equal("Mahl", Db.Toodetabel.Single().Toodenimetus);
    }

    [Fact]
    public void LogiSisse_TuhiParool_TagastabNull()
    {
        Db.Kasutajad.Add(new Kasutaja
        {
            Nimi = "Test",
            Email = "test@pood.ee",
            ParoolHash = PasswordHelper.Hash("salajane")
        });
        Db.SaveChanges();

        var kasutaja = new KasutajaTeenus(Db).LogiSisse("test@pood.ee", "");

        Assert.Null(kasutaja);
    }

    [Fact]
    public void Toode_PiltSalvestub_JaLuetakseTagasiSamana()
    {
        byte[] pilt = { 1, 2, 3, 250 };
        Db.Toodetabel.Add(new Toode
        {
            Toodenimetus = "Piltidega",
            Kogus = 1,
            Hind = 1m,
            KategooriaId = 1,
            Pilt = pilt
        });
        Db.SaveChanges();
        Db.ChangeTracker.Clear();

        var loetud = Db.Toodetabel.Single();

        Assert.Equal(pilt, loetud.Pilt);
    }
}
