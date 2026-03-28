using Models;

namespace Tasks;

public class Task3_Students
{
    public static void Run()
    {
        List<Opilane> opilased = new()
        {
            new Opilane { Nimi="Anna", Hinded=new List<int>{4,5,5}},
            new Opilane { Nimi="Mark", Hinded=new List<int>{3,4,4}},
            new Opilane { Nimi="Liisa", Hinded=new List<int>{5,5,5}}
        };

        var best = opilased.OrderByDescending(o => o.Keskmine()).First();

        foreach (var o in opilased)
            Console.WriteLine($"{o.Nimi}: {o.Keskmine()}");

        Console.WriteLine($"Parim: {best.Nimi}");
    }
}