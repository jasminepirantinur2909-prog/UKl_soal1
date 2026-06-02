using System;

class Stand
{
    protected string namaStand;
    protected double hargaPerHari;
    protected int lamaSewa;

    public Stand(string namaStand, double hargaPerHari, int lamaSewa)
    {
        this.namaStand = namaStand;
        this.hargaPerHari = hargaPerHari;
        this.lamaSewa = lamaSewa;
    }

    public virtual double HitungBiaya()
    {
        return 0;
    }
}

class StandOutdoor : Stand
{
    public StandOutdoor(string namaStand, double hargaPerHari, int lamaSewa)
        : base(namaStand, hargaPerHari, lamaSewa)
    {
    }

    public override double HitungBiaya()
    {
        double biayaDasar = hargaPerHari * lamaSewa;
        double biayaTenda = biayaDasar * 0.10;
        return biayaDasar + biayaTenda;
    }
}

class StandIndoor : Stand
{
    public StandIndoor(string namaStand, double hargaPerHari, int lamaSewa)
        : base(namaStand, hargaPerHari, lamaSewa)
    {
    }

    public override double HitungBiaya()
    {
        double biayaDasar = hargaPerHari * lamaSewa;
        double biayaListrik = 100000 * lamaSewa;
        return biayaDasar + biayaListrik;
    }
}

class StandPremium : Stand
{
    public StandPremium(string namaStand, double hargaPerHari, int lamaSewa)
        : base(namaStand, hargaPerHari, lamaSewa)
    {
    }

    public override double HitungBiaya()
    {
        double biayaDasar = hargaPerHari * lamaSewa;
        double biayaKeamanan = 300000 * lamaSewa;
        return biayaDasar + biayaKeamanan;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Stand stand1 = new StandOutdoor("Outdoor-1", 400000, 3);
        Stand stand2 = new StandIndoor("Indoor-1", 700000, 2);
        Stand stand3 = new StandPremium("Premium-1", 1800000, 2);

        Console.WriteLine("Total Biaya " + stand1.HitungBiaya());
        Console.WriteLine("Total Biaya " + stand2.HitungBiaya());
        Console.WriteLine("Total Biaya " + stand3.HitungBiaya());
    }
}