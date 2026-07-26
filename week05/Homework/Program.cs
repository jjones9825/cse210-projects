using System;

class Program
{
    static void Main(string[] args)
    {
        Assignment assignment1 = new Assignment("Julie Jones", "Multiplication");
        Console.WriteLine(assignment1.GetSummary());

        MathAssignment mathAssignment1 = new MathAssignment("Julie Jones", "Fractions", "7.3", "8-19");
        Console.WriteLine(mathAssignment1.GetSummary());
        Console.WriteLine(mathAssignment1.GetHomeworkList());

        WritingAssignment a3 = new WritingAssignment("Julie Jones", "Creative Writing", "The Day the Robots Took Over");
        Console.WriteLine(a3.GetSummary());
        Console.WriteLine(a3.GetWritingInformation());
    }
}