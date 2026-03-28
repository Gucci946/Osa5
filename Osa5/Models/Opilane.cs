namespace Models;

public class Opilane
{
    public string Nimi { get; set; }
    public List<int> Hinded { get; set; }

    public double Keskmine()
    {
        return Hinded.Average();
    }
}