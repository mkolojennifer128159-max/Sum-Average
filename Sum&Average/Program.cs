using System;

class Program
{
    static void Main()
    {
        double[] marks = { 85.5, 90.0, 78.5, 88.0, 92.5 };
        double total = 0;

        for (int i = 0; i < marks.Length; i++)
        {
            total += marks[i];
        }

        double average = total / marks.Length;

        Console.WriteLine("Total Marks: " + total);
        Console.WriteLine("Average Marks: " + average);
    }
}