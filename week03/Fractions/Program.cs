using System;

class Program
{
    static void Main(string[] args)
    {
        Fractions first = new Fractions();
        Fractions second = new Fractions(6);
        Fractions third = new Fractions(6,7);
        Fractions fourth = new Fractions(1);
        Fractions fifth = new Fractions(5);
        Fractions sixth = new Fractions(3,4);
        Fractions seventh = new Fractions(1,3);

        Console.WriteLine(first.GetFractionString());
        Console.WriteLine(first.GetDecimalValue());

        Console.WriteLine(second.GetFractionString());
        Console.WriteLine(second.GetDecimalValue());

        Console.WriteLine(third.GetFractionString());
        Console.WriteLine(third.GetDecimalValue());

        Console.WriteLine(fourth.GetFractionString());
        Console.WriteLine(fourth.GetDecimalValue());

        Console.WriteLine(fifth.GetFractionString());
        Console.WriteLine(fifth.GetDecimalValue());

        Console.WriteLine(sixth.GetFractionString());
        Console.WriteLine(sixth.GetDecimalValue());

        Console.WriteLine(seventh.GetFractionString());
        Console.WriteLine(seventh.GetDecimalValue());

        
    }
}