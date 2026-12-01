using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Random random = new Random();
        int[][] stream = new int[random.Next(3, 6)][];

        Console.WriteLine($"Кількість груп на потоці: {stream.Length}\n");

        for (int i = 0; i < stream.Length; i++)
        {
            stream[i] = CreateGroup(random);

            Console.WriteLine($"Група {i + 1} (Студентів: {stream[i].Length}):");
            PrintStatistics(stream[i]);
            Console.WriteLine();
        }

        int[] allGrades = stream.SelectMany(group => group).ToArray();

        Console.WriteLine("======================================");
        Console.WriteLine($"ЗАГАЛЬНА СТАТИСТИКА ПОТОКУ (Студентів: {allGrades.Length}):");
        PrintStatistics(allGrades);
    }

    static int[] CreateGroup(Random random)
    {
        int[] grades = new int[random.Next(10, 31)];

        for (int i = 0; i < grades.Length; i++)
            grades[i] = random.Next(1, 101);

        return grades;
    }

    static void PrintStatistics(int[] grades)
    {
        Console.WriteLine($"- Мінімальна оцінка: {grades.Min()}");
        Console.WriteLine($"- Максимальна оцінка: {grades.Max()}");
        Console.WriteLine($"- Середній бал:      {grades.Average():F2}");
    }
}
