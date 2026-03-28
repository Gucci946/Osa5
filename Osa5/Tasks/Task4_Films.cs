using Models;

namespace Tasks;

public class Task4_Films
{
    public static void Run()
    {
        List<Film> films = new()
        {
            new Film{Pealkiri="Film1",Aasta=2020,Zanr="Action"},
            new Film{Pealkiri="Film2",Aasta=2023,Zanr="Drama"},
            new Film{Pealkiri="Film3",Aasta=2019,Zanr="Action"}
        };

        var newest = films.OrderByDescending(f => f.Aasta).First();
        Console.WriteLine("Uusim: " + newest.Pealkiri);

        var grouped = films.GroupBy(f => f.Zanr);

        foreach (var g in grouped)
        {
            Console.WriteLine(g.Key);
            foreach (var f in g)
                Console.WriteLine(f.Pealkiri);
        }
    }
}