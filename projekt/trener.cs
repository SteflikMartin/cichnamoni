class Trener
{
    public string Jmeno { get; set; }
    public int Level { get; set; }
    public List<Cichnamon> Cichnamoni { get; set; }
    public Cichnamon VybranyCichnamon { get; set; }

    public Trener(string jmeno)
    {
        Jmeno = jmeno;
        Level = 1;
        Cichnamoni = new List<Cichnamon>();
    }

    public void PridejCichnamona(Cichnamon cichnamon)
    {
        Cichnamoni.Add(cichnamon);
    }

    public void VypisCichnamony()
    {
        for (int i = 0; i < Cichnamoni.Count; i++)
        {
            Console.Write($"{i + 1} - ");
            Cichnamoni[i].VypisInfo();
        }
    }
}