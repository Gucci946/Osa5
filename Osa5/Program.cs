using Tasks;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Выбери задание (1-7): ");
        int choice = int.Parse(Console.ReadLine());

        switch (choice)
        {
            case 1: Task1_Calories.Run(); break;
            case 2: Task2_DictionaryGame.Run(); break;
            case 3: Task3_Students.Run(); break;
            case 4: Task4_Films.Run(); break;
            case 5: Task5_ArrayStats.Run(); break;
            case 6: Task6_Pets.Run(); break;
            case 7: Task7_Currency.Run(); break;
        }
    }
}