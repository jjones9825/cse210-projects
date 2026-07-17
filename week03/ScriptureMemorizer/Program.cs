// For Creativity I added a checker to ensure that only words that are still visible are 
// hidden. I also added a way for the program to pull in scripture references from files 
// so that each time the program is run a new scripture reference is provided.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        
        // creates a new list to save the file scriptures to the lsit
        List<Scripture> scriptures = new List<Scripture>();

        // ensures that the file is actually found
        try
        {
            // goes through each line of the file
            foreach (string line in File.ReadLines("scriptures.txt"))
            {
                // stores the details of each line into an Array
                string[] parts = line.Split('|');

                string book = parts[0];
                int chapter = int.Parse(parts[1]);
                string verse = parts[2];
                string text = parts[3];

                Reference reference;

                // checks to see if there are multiple verses
                if (verse.Contains("-"))
                {
                    // stores additional verses and splits it by the -
                    string[] verses = verse.Split('-');
                    // calls one of the reference constructors that reads start and end verses
                    reference = new Reference(book, chapter, int.Parse(verses[0]), int.Parse(verses[1]));
                }

                else
                {
                    // if single verse, calls the constructor that is one verse
                    reference = new Reference(book, chapter, int.Parse(verse));
                }

                // adds the references and it's text to the list
                scriptures.Add(new Scripture (reference, text));
            }    
        }

        // if the file is not found - states as such.
        catch (FileNotFoundException)
        {
            Console.WriteLine("Could not find scriptures.txt");
        }

        // sets up a new random to randomly generate a scripture from the lsit
        Random random = new Random();
        Scripture scripture = scriptures[random.Next(scriptures.Count)];

        string input = "";

        // runs till the user types quit or if the scripture becomes fully hidden
        while(!scripture.IsCompletelyHidden() && input.ToLower() != "quit")
        {
            // clears the console
            Console.Clear();

            // displays the scripture then asks the user to press enter or type quit
            Console.WriteLine(scripture.GetDisplayText());
            Console.WriteLine();
            Console.Write("Press Enter to continue or type 'quit': ");

            // reads input
            input = Console.ReadLine();

            // as long as the user has not typed quit the scripture will continue to hide 3 random words at a time until
            // the scripture is completely hidden
            if (input.ToLower() != "quit")
            {
                scripture.HideRandomWords(3);
            }
        }

        //clears the console again
        //displays the scripture with words hidden
    
        Console.Clear();
        Console.WriteLine(scripture.GetDisplayText());
    
    }
}