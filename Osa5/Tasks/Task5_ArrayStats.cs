namespace Tasks;

public class Task5_ArrayStats
{
    public static void Run()
    {
        Console.WriteLine("Sisesta arvud (tühikuga): ");
        double[] arr = Console.ReadLine().Split().Select(double.Parse).ToArray();

        Console.WriteLine($"Max: {arr.Max()}");
        Console.WriteLine($"Min: {arr.Min()}");
        Console.WriteLine($"Avg: {arr.Average()}");
        Console.WriteLine($"Sum: {arr.Sum()}");

        double avg = arr.Average();
        Console.WriteLine("Üle keskmise: " + arr.Count(x => x > avg));

        Array.Sort(arr);
        Console.WriteLine("Sorted: " + string.Join(", ", arr));
    }
}