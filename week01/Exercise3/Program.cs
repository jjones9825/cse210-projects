using System;

class Program
{
    static void Main(string[] args)
    {
        Random randomGenerator = new Random();

        string playAgain = "yes";
        
        int guessCount = 0;
       
       while (playAgain == "yes")
        {
            int magicNumber = randomGenerator.Next(1, 100);
            
            Console.Write("What is your guess? ");
            string guess = Console.ReadLine();
            int guessNum = int.Parse(guess);
            
            while (guessNum != magicNumber)
            {
                if(guessNum < magicNumber)
                {
                    guessCount++;
                    Console.WriteLine("Higher");
                    Console.Write("What is your guess? ");
                    guess = Console.ReadLine();
                    guessNum = int.Parse(guess);
                }
                else if (guessNum > magicNumber)
                {
                    guessCount++;
                    Console.WriteLine("Lower.");
                    Console.Write("What is your guess? ");
                    guess = Console.ReadLine();
                    guessNum = int.Parse(guess);
                }
    
            }
            
            Console.WriteLine($"You guessed it! It took you {guessCount}.");
        
            
            Console.WriteLine("Would you like to play again? (Enter yes or no): ");
            playAgain = Console.ReadLine();
            
        }
        
        
    }
}