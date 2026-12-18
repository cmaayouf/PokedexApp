namespace PokedexApp.Ereduak;

public abstract class Pokemon
{
    private static Random zoria = new Random();

    private int hp;

    public int Zenbakia { get; }
    public string Izena { get; }
    public string Mota { get; }
    public int HpMaximoa { get; }
    public int Erasoa { get; }
    public bool Harrapatuta { get; set; }

    public int Hp
    {
        get { return hp; }
        private set
        {
            if (value < 0)
                hp = 0;
            else if (value > HpMaximoa)
                hp = HpMaximoa;
            else
                hp = value;
        }
    }
    public Pokemon(int zenbakia, string izena, string mota,
               int hpMaximoa, int erasoa)
    {
        Zenbakia = zenbakia;
        Izena = izena;
        Mota = mota;
        HpMaximoa = hpMaximoa;
        Erasoa = erasoa;

        Hp = hpMaximoa;
        Harrapatuta = false;
    }

    public void JasoKaltea(int kaltea)
    {
        Hp -= kaltea;
    }

    public void Sendatu(int kopurua)
    {
        Hp += kopurua;
    }

    public void GuztizSendatu()
    {
        Hp = HpMaximoa;
    }

    public bool KOdago()
    {
        return Hp == 0;
    }
    public virtual double Eraginkortasuna(string aurkariarenMota)
    {
        return 1.0;
    }
    public virtual ConsoleColor Kolorea()
    {
        return ConsoleColor.Red;
    }
    public string FitxategiLerroa()
    {
        return $"{Zenbakia};{Izena};{Mota};{HpMaximoa};{Erasoa}";
    }

    public int Erasotu(Pokemon aurkaria)
    {
        double eraginkortasuna =
            Eraginkortasuna(aurkaria.Mota);

        int kaltea =
            (int)(Erasoa / 4.0 * eraginkortasuna)
            + zoria.Next(0, 4);

        if (kaltea < 1)
            kaltea = 1;

        aurkaria.JasoKaltea(kaltea);

        return kaltea;
    }
    public override string ToString()
    {
        return "#" + Zenbakia.ToString("000")
            + " " + Izena.PadRight(12)
            + " " + Mota.PadRight(12)
            + "HP " + Hp.ToString().PadLeft(3)
            + "/" + HpMaximoa.ToString().PadRight(4)
            + "Erasoa " + Erasoa;
    }

}

