using System;

public class Program
{
    static IEnumerable<int>ElementsLessThan(SortedSet<int> set, int value)
    {
        return set.GetViewBetween(int.MinValue, value - 1);
    }
    public static void Main()
    {
        SortedSet<int> numbers = new SortedSet<int> { 1, 2, 3, 4, 5 };
        int value = 4;
        Console.WriteLine(string.Join(", ", ElementsLessThan(numbers, value)));

        Console.ReadKey();
    }
}