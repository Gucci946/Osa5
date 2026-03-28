using Models;

namespace Tasks;

public class Task1_Calories
{
    public static void Run()
    {
        List<Toode> tooted = new List<Toode>()
        {
            new Toode { Nimi = "Õun", Kalorid100g = 52 },
            new Toode { Nimi = "Leib", Kalorid100g = 265 },
            new Toode { Nimi = "Kana", Kalorid100g = 239 }
        };

        Console.Write("Sugu (M/F): ");
        string sugu = Console.ReadLine();

        Console.Write("Kaal: ");
        double kaal = double.Parse(Console.ReadLine());

        Console.Write("Pikkus: ");
        double pikkus = double.Parse(Console.ReadLine());

        Console.Write("Vanus: ");
        int vanus = int.Parse(Console.ReadLine());

        double bmr;

        if (sugu == "M")
            bmr = 88.36 + (13.4 * kaal) + (4.8 * pikkus) - (5.7 * vanus);
        else
            bmr = 447.6 + (9.2 * kaal) + (3.1 * pikkus) - (4.3 * vanus);

        Console.WriteLine($"Päevane kalorivajadus: {bmr}");

        foreach (var t in tooted)
        {
            double grammid = (bmr / t.Kalorid100g) * 100;
            Console.WriteLine($"{t.Nimi}: {grammid:F2} g");
        }
    }
}