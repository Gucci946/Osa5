namespace Tasks;

public class Task2_DictionaryGame
{
    public static void Run()
    {
        Dictionary<string, string> maakonnad = new()
        {
            { "Harjumaa", "Tallinn" },
            { "Tartumaa", "Tartu" }
        };

        Console.Write("Sisesta maakond: ");
        string m = Console.ReadLine();

        if (maakonnad.ContainsKey(m))
            Console.WriteLine("Pealinn: " + maakonnad[m]);
        else
        {
            Console.Write("Lisa pealinn: ");
            string p = Console.ReadLine();
            maakonnad.Add(m, p);
        }
    }
}