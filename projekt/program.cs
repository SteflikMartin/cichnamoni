class Program
{
    static void Main()
    {
        Console.WriteLine("Vítej v Cichnamon Aréně!");

        Console.Write("Zadej své jméno: ");
        string jmenoHrace = Console.ReadLine();

        Console.Write("Zadej jméno protivníka: ");
        string jmenoProtivnika = Console.ReadLine();

        Trener hrac = new Trener(jmenoHrace);
        Trener pocitac = new Trener(jmenoProtivnika);

        List<Cichnamon> startovni = VytvorStartovniCichnamony();

        Console.WriteLine("\nVyber si svého Cichnamona:");
        for (int i = 0; i < startovni.Count; i++)
        {
            Console.Write($"{i + 1} - ");
            startovni[i].VypisInfo();
        }

        int volba = NactiVolbu(1, 3);
        hrac.PridejCichnamona(startovni[volba - 1]);
        hrac.VybranyCichnamon = startovni[volba - 1];

        pocitac.VybranyCichnamon = new Cichnamon(
            "Zlomysl",
            85,
            3,
            new Utok("Kousnutí", 9, "Zlomysl bolestivě kousnul protivníka."),
            new Utok("Temný úder", 16, "Zlomysl udeřil temnou silou.")
        );

        Console.WriteLine($"\nVybral sis: {hrac.VybranyCichnamon.Jmeno}");
        Console.WriteLine($"Protivník je: {pocitac.VybranyCichnamon.Jmeno}");

        bool specialPouzitMinule = false;
        bool leceniPouzito = false;
        int tah = 1;

        while (hrac.VybranyCichnamon.JeNazivu() && pocitac.VybranyCichnamon.JeNazivu())
        {
            Console.WriteLine($"\n--- TAH {tah} ---");
            hrac.VybranyCichnamon.VypisInfo();
            pocitac.VybranyCichnamon.VypisInfo();

            Console.WriteLine("\n--- TVŮJ TAH ---");
            Console.WriteLine($"1 - Základní útok: {hrac.VybranyCichnamon.ZakladniUtok.Nazev}");
            Console.WriteLine($"2 - Speciální útok: {hrac.VybranyCichnamon.SpecialniUtok.Nazev}");
            Console.WriteLine("3 - Léčení");

            int akce = NactiVolbu(1, 3);

            if (akce == 1)
            {
                hrac.VybranyCichnamon.ProvedZakladniUtok(pocitac.VybranyCichnamon);
                specialPouzitMinule = false;
            }
            else if (akce == 2)
            {
                if (specialPouzitMinule)
                {
                    Console.WriteLine("Speciální útok nelze použít dva tahy po sobě!");
                    continue;
                }

                hrac.VybranyCichnamon.ProvedSpecialniUtok(pocitac.VybranyCichnamon);
                specialPouzitMinule = true;
            }
            else
            {
                if (leceniPouzito)
                {
                    Console.WriteLine("Léčení už bylo použito!");
                    continue;
                }

                hrac.VybranyCichnamon.Uzdrav(20);
                leceniPouzito = true;
                specialPouzitMinule = false;
            }

            if (!pocitac.VybranyCichnamon.JeNazivu())
                break;

            Console.WriteLine("\n--- TAH POČÍTAČE ---");

            if (tah % 2 == 0)
                pocitac.VybranyCichnamon.ProvedSpecialniUtok(hrac.VybranyCichnamon);
            else
                pocitac.VybranyCichnamon.ProvedZakladniUtok(hrac.VybranyCichnamon);

            tah++;
        }

        Console.WriteLine("\n--- KONEC SOUBOJE ---");

        if (hrac.VybranyCichnamon.JeNazivu())
        {
            Console.WriteLine("Vyhrál jsi!");
            hrac.Level++;

            Console.WriteLine("Vyber odměnu:");
            Console.WriteLine("1 - Zvýšit maximální zdraví o 10");
            Console.WriteLine("2 - Zvýšit bonus útoku o 2");

            int odmena = NactiVolbu(1, 2);

            if (odmena == 1)
            {
                hrac.VybranyCichnamon.MaxZdravi += 10;
                hrac.VybranyCichnamon.AktualniZdravi += 10;
            }
            else
            {
                hrac.VybranyCichnamon.BonusUtok += 2;
            }

            Console.WriteLine($"Tvůj trenér má nyní level {hrac.Level}.");
        }
        else
        {
            Console.WriteLine("Prohrál jsi!");
        }

        Console.WriteLine("\nStav tvého Cichnamona:");
        hrac.VybranyCichnamon.VypisInfo();

        Console.WriteLine("\nStiskni Enter pro ukončení hry.");
        Console.ReadLine();
    }

    static List<Cichnamon> VytvorStartovniCichnamony()
    {
        return new List<Cichnamon>
        {
            new Cichnamon(
                "Ohnivák Oldřich",
                100,
                4,
                new Utok("Ohníček", 10, "Malý plamen zasáhl protivníka."),
                new Utok("Plamenomet", 18, "Protivník byl sežehnut ohněm.")
            ),

            new Cichnamon(
                "Vodouch Vojtěch",
                110,
                2,
                new Utok("Vodní rána", 9, "Proud vody udeřil protivníka."),
                new Utok("Tsunami", 17, "Velká vlna smetla protivníka.")
            ),

            new Cichnamon(
                "Travomil Tonda",
                120,
                1,
                new Utok("Listový šleh", 8, "Ostré listy zasáhly protivníka."),
                new Utok("Kořenový útok", 16, "Kořeny sevřely protivníka.")
            )
        };
    }

    static int NactiVolbu(int min, int max)
    {
        int volba;

        while (true)
        {
            Console.Write("Tvoje volba: ");

            if (int.TryParse(Console.ReadLine(), out volba))
            {
                if (volba >= min && volba <= max)
                    return volba;
            }

            Console.WriteLine("Neplatná volba, zkus to znovu.");
        }
    }
}
