using System;
using System.Runtime.CompilerServices;

class Program
{
    static void Main(string[] args)
    {
        // Asks user for their grade
        Console.Write("What is your grade percentage? ");
        string input = Console.ReadLine();
        int grade = int.Parse(input);
        string letterGrade = "";
        string gradeSign = "";
        int gradeValue = grade % 10;

        // determines users letter grade based on their input
        if (grade >= 90)
        {
            letterGrade = "A";
        }


        else if (grade >= 80)
        {
            letterGrade = "B";
        }


        else if (grade >= 70)
        {
            letterGrade = "C";
        }


        else if (grade >= 60)
        {
            letterGrade = "D";
        }

        else
        {
            letterGrade = "F";
        }

        // determines the grade sign
        if (gradeValue >= 7)
        {
            gradeSign = "+";
        }
        else if (gradeValue < 3)
        {
            gradeSign = "-";
        }
        else
        {
            gradeSign = "";
        }

        // stops the grade sign for A+ or F- or F+ from showing up as they don't exist
        if (grade >= 97)
        {
            gradeSign = "";
        }
        else if (letterGrade == "F")
        {
            gradeSign = "";
        }

        // Lets user know if they passed or failed
        if (grade >= 70)
        {
            Console.WriteLine("You have passed! Congrats!");
        }
        else
        {
            Console.WriteLine("Sorry, you didn't pass. Keep trying!");
        }

        // displays result
        Console.WriteLine($"Your grade is {letterGrade}{gradeSign}.");
    }
}