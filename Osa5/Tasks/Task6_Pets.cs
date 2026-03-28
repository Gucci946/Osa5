using Models;

namespace Tasks;

public class Task6_Pets
{
    public static void Run()
    {
        List<Lemmikloom> pets = new()
        {
            new Lemmikloom{Nimi="Muri",Liik="kass",Vanus=5},
            new Lemmikloom{Nimi="Rex",Liik="koer",Vanus=7}
        };

        var kassid = pets.Where(p => p.Liik == "kass");

        foreach (var k in kassid)
            Console.WriteLine(k.Nimi);

        Console.WriteLine("Keskmine vanus: " + pets.Average(p => p.Vanus));

        var vanim = pets.OrderByDescending(p => p.Vanus).First();
        Console.WriteLine("Vanim: " + vanim.Nimi);
    }
}