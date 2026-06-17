class Cichnamon
{
    public string Jmeno { get; set; }
    public int AktualniZdravi { get; set; }
    public int MaxZdravi { get; set; }
    public int BonusUtok { get; set; }
    public Utok ZakladniUtok { get; set; }
    public Utok SpecialniUtok { get; set; }

    public Cichnamon(string jmeno, int zdravi, int bonusUtok, Utok zakladniUtok, Utok specialniUtok)
    {
        Jmeno = jmeno;
        MaxZdravi = zdravi;
        AktualniZdravi = zdravi;
        BonusUtok = bonusUtok;
        ZakladniUtok = zakladniUtok;
        SpecialniUtok = specialniUtok;
    }

    public void ProvedZakladniUtok(Cichnamon protivnik)
    {
        int poskozeni = ZakladniUtok.VratPoskozeni() + BonusUtok;
        Console.WriteLine($"{Jmeno} použil útok {ZakladniUtok.Nazev}!");
        Console.WriteLine(ZakladniUtok.Popis);
        protivnik.SnizZdravi(poskozeni);
    }

    public void ProvedSpecialniUtok(Cichnamon protivnik)
    {
        int poskozeni = SpecialniUtok.VratPoskozeni() + BonusUtok;
        Console.WriteLine($"{Jmeno} použil speciální útok {SpecialniUtok.Nazev}!");
        Console.WriteLine(SpecialniUtok.Popis);
        protivnik.SnizZdravi(poskozeni);
    }

    public void SnizZdravi(int poskozeni)
    {
        AktualniZdravi -= poskozeni;

        if (AktualniZdravi < 0)
            AktualniZdravi = 0;

        Console.WriteLine($"{Jmeno} ztratil {poskozeni} životů.");
    }

    public void Uzdrav(int kolik)
    {
        AktualniZdravi += kolik;

        if (AktualniZdravi > MaxZdravi)
            AktualniZdravi = MaxZdravi;

        Console.WriteLine($"{Jmeno} se uzdravil o {kolik} životů.");
    }

    public bool JeNazivu()
    {
        return AktualniZdravi > 0;
    }

    public void VypisInfo()
    {
        Console.WriteLine($"{Jmeno} | Životy: {AktualniZdravi}/{MaxZdravi} | Bonus útok: {BonusUtok}");
    }
}

