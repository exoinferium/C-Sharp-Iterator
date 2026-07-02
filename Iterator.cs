using System;
using System.Collections.Generic;

public class Iterator
{
    public static IEnumerable<int> GetOddNumbers(int[] numbers)
    {
        int counter = 0; // number counter

        foreach (int num in numbers)
        {
            if (counter >= 3)
            {
                yield break; // stop
            }

            if (num % 2 != 0) // odd
            {
                counter++;
                yield return num;
            }
        }
    }

    public static void Main(string[] args)
    {
        int[] numbers = {1,2,3,4,5,6,7,8,9,10};
        foreach (var item in GetOddNumbers(numbers))
        {
            Console.WriteLine(item);
        }
    }
}