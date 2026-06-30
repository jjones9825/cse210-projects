using System;

class Program
{
    static void Main(string[] args)
    {
        // Calls all functions
        DisplayWelcome();
        string userName = PromptUserName();
        int userNumber = PromptUserNumber();
        int result = SquareNumber(userNumber);
        DisplayResult(userName, result);

    }

    static void DisplayWelcome()
    {
        //Prints welcome statement
        Console.WriteLine("Welcome to the Program!");
    }

    static string PromptUserName ()
    {
        // Prompts user for username
        Console.Write("Enter your name: ");
        string userName = Console.ReadLine();
        return userName;
    }

    static int PromptUserNumber ()
    {
        // Prompts user for favorite number
        Console.Write("Enter your favorite number: ");
        int userNumber = int.Parse(Console.ReadLine());
        return userNumber;
    }

    static int SquareNumber (int squared)
    {
        // uses Math library - .Pow raises a number by a specified power
        int result = (int)Math.Pow(squared, 2);
        return result;
    }

    static void DisplayResult (string userName, int result)
    {
        // Displays everything
        Console.WriteLine($"{userName}, the square of you number is {result}");
    }
}