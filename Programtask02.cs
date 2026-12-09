using System;
class Programtask02
{
    static void Main()
    {
        Console.WriteLine("===== Fruits =====");
        string[] fruits = { "Apple", "Banana", "Mango", "Orange", "Pineapple" };
        for (int i = 0; i < fruits.Length; i++)
            Console.WriteLine($"Fruit at index {i}: {fruits[i]}");
        Console.WriteLine($"Total number of fruits: {fruits.Length}");


        Console.WriteLine("\n===== Reverse Array =====");
        int[] nums = new int[5];
        Console.WriteLine("Input 5 numbers into the array:");
        for (int i = 0; i < nums.Length; i++)
        {
            Console.Write($"Number at index {i}: ");
            nums[i] = Convert.ToInt32(Console.ReadLine());
        }
        Console.WriteLine("Original array: " + string.Join(" ", nums));
        int[] reversed = new int[nums.Length];
        for (int i = 0; i < nums.Length; i++)
            reversed[i] = nums[nums.Length - 1 - i];
        Console.WriteLine("Reversed array: " + string.Join(" ", reversed));


        Console.WriteLine("\n===== Colors starting with R =====");
        string[] colors = { "Red", "Blue", "Green", "Rose", "Yellow", "Ruby" };
        int count = 0;
        Console.Write("Colors starting with 'R': ");
        foreach (string color in colors)
        {
            if (color.StartsWith("R", StringComparison.OrdinalIgnoreCase))
            {
                Console.Write(color + " ");
                count++;
            }
        }
        Console.WriteLine("\nTotal count: " + count);


        Console.WriteLine("\n===== Sum, Average, Min, Max, Sort =====");
        int[] arr = new int[6];
        Console.WriteLine("Input 6 numbers into the array:");
        for (int i = 0; i < arr.Length; i++)
        {
            Console.Write($"Number at index {i}: ");
            arr[i] = Convert.ToInt32(Console.ReadLine());
        }
        int sum = arr.Sum();
        double avg = arr.Average();
        int min = arr.Min();
        int max = arr.Max();
        int[] sorted = (int[])arr.Clone();
        Array.Sort(sorted);

        Console.WriteLine($"Sum of elements: {sum}");
        Console.WriteLine($"Average of elements: {avg}");
        Console.WriteLine($"Min : {min}");
        Console.WriteLine($"Max : {max}");
        Console.WriteLine("Sort : " + string.Join(",", sorted));

        Console.ReadKey();
    }
}