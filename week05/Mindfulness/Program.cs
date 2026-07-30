// For Creativity, I added the feature for the listing
// and reflection activities to not have repeated prompts until all
// prompts and questions have been used.

using System;
using System.Diagnostics;


class Program
{
    static void Main(string[] args)
    {
        bool menu = true;
        
        
        while (menu)
        {
            Console.Clear();

            Console.WriteLine("-----Mindfulness Guru-----");
            Console.WriteLine("Menu Options: ");
            Console.WriteLine("  1. Start Breathing Activity");
            Console.WriteLine("  2. Start Reflection Activity");
            Console.WriteLine("  3. Start Listing Activity");
            Console.WriteLine("  4. Quit");
            Console.Write("\nSelect a choice: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    BreathingActivity breathing = new BreathingActivity();
                    breathing.Run();
                    break;
                
                case "2":
                    ReflectionActivity reflection = new ReflectionActivity();
                    reflection.Run();
                    break;
                
                case "3":
                    ListingActivity listing = new ListingActivity();
                    listing.Run();
                    break;
                
                case "4":
                    menu = false;
                    break;
            }

        }
    }
}