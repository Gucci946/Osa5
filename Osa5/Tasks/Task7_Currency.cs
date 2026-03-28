using Models;

namespace Tasks;

public class Task7_Currency
{
    public static void Run()
    {
        Dictionary<string, Valuuta> val = new()
        {
            { "USD", new Valuuta{Nimetus="USD",KurssEurSuhte=1.1} },
            { "GBP", new Valuuta{Nimetus="GBP",KurssEurSuhte=0.85} }
        };

        Console.Write("Summa: ");
        double sum = double.Parse(Console.ReadLine());

        Console.Write("Valuuta: ");
        string v = Console.ReadLine();

        if (val.ContainsKey(v))
        {
            double eur = sum / val[v].KurssEurSuhte;
            Console.WriteLine($"EUR: {eur}");
        }
    }
}