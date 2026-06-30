using System;
using System.Collections.Generic;
using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        // Prompts user to enter a list of numbers
        Console.WriteLine("Enter a list of numbers, type 0 when finished");
        List<int> numbers = new List<int>();

        int numberVal = 1;
        int total = 0;
        int largest = 0;
        int smallest = 9999;
        float average = 0;

        // runs until 0 is inputted
        while (numberVal != 0)
        {
            Console.Write("Enter a number: ");
            string userVal = Console.ReadLine();
            numberVal = int.Parse(userVal);
            // ensures zero is not included
            if (numberVal != 0)
            {
                // Adds numbers to the list
                numbers.Add(numberVal);
            }

        }

        foreach (int number in numbers)
        {
            // iterates through the list and adds the values together
            total += number;

        }

        foreach (int number in numbers)
        {
            // checks what the largest number is
            if (number > largest)
            {
                largest = number;
            }
        }
          
        foreach(int number in numbers)
        {
            // checks the smallest positive number
            if(number> 0 && number < smallest)
            {
                smallest = number;
            }

        }

        // generates the average of the list
        average = ((float)total) / (numbers.Count); 
        
        // prints everything out
        Console.WriteLine($"The sum is: {total}");
        Console.WriteLine($"The average is: {average}");
        Console.WriteLine($"The largest number is: {largest}");
        Console.WriteLine($"The smallest number is: {smallest}"); 
        Console.WriteLine($"The sorted list is:");
        
        // Sorts and prints the list out
        numbers.Sort();
        foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }


    }
}