using System;

class Program
{
    static void Main(string[] args)
    {
        // Creates a new Random number generator
        Random randomGenerator = new Random();

        string playAgain = "yes";
        
        int guessCount = 0;
       // runs while playAgain is yes
       while (playAgain == "yes")
        {
            // gets a random number between 1-100
            int magicNumber = randomGenerator.Next(1, 100);
            //Prompts user for their guess
            Console.Write("What is your guess? ");
            string guess = Console.ReadLine();
            int guessNum = int.Parse(guess);
            
            while (guessNum != magicNumber)
            {
                // runs until the guess number matches the random number
                if(guessNum < magicNumber)
                {
                    // increases the guess count tells the user they need to guess higher then prompts a new guess
                    guessCount++;
                    Console.WriteLine("Higher");
                    Console.Write("What is your guess? ");
                    guess = Console.ReadLine();
                    guessNum = int.Parse(guess);
                }
                else if (guessNum > magicNumber)
                {
                    // increases guess count and tells user to guess lower then prompts for a new guess
                    guessCount++;
                    Console.WriteLine("Lower.");
                    Console.Write("What is your guess? ");
                    guess = Console.ReadLine();
                    guessNum = int.Parse(guess);
                }
    
            }
            
            // Lets user know they guessed the number and how many guesses it took
            Console.WriteLine($"You guessed it! It took you {guessCount}.");
        
            //prompts user to change Play again to either yes or no
            Console.WriteLine("Would you like to play again? (Enter yes or no): ");
            playAgain = Console.ReadLine();
            
        }
        
        
    }
}