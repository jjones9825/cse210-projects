/* For Creativity: I added a Mood Tracker to the Journal Entries so that users 
can enter their mood when they journal. I also added more prompts for further variety in the journal. 

Author: Julie Jones

Journal Program
*/

using System;

class Program
{
    static void Main(string[] args)
    {
        // Sets up user selected options to get into the loop, the journal and the prompt generator
        int option = 0;
        Journal theJournal = new Journal();
        PromptGenerator promptGenerator = new PromptGenerator();

        Console.WriteLine("Welcome to your Journal!");

        // runs while the user does not type 5
        while (option != 5)
        {
            // Displays menu options
            Console.WriteLine("Please select an option (type 1-5):");
            Console.WriteLine("1. Add New Entry");
            Console.WriteLine("2. Display Entries");
            Console.WriteLine("3. Save Entries");
            Console.WriteLine("4. Load Entries");
            Console.WriteLine("5. Quit");

            // Gets user input for the menu
            Console.Write("What would you like to do? ");
            option = int.Parse(Console.ReadLine());

            // switch case based on the user selected option
            switch(option)
            {
                // Adds a new entry to the journal
                // Prompts user to input new entry details:
                // Mood, then displays the prompt, then allows user to respond
                // Then grabs the date to store in the Entry List
                case 1:
                    Console.Write("How are you feelings? (i.e. Happy, Sad, Excited, Nervous): ");
                    string mood = Console.ReadLine();
                    
                    string prompt = promptGenerator.GetRandomPrompt();
                    Console.WriteLine(prompt);

                    Console.Write("> ");
                    string userEntry = Console.ReadLine();
                    
                    DateTime theCurrentTime = DateTime.Now;

                    string date = theCurrentTime.ToShortDateString();
                    
                    Entry entry = new Entry(date, prompt, userEntry, mood);

                    theJournal.AddEntry(entry);
                    break;
                
                // Displays ALL journal entries - calls to the Journal class first which then calls
                // to the Entry Display class to display each entry from the List.
                // Example of Abstraction
                case 2:
                    theJournal.DisplayAll();
                    break;
                
                // Save to a file specified by the user. Currently set to just a txt file.
                case 3:
                    Console.Write("Enter a File Name to save (ex: journal.txt): ");
                    string fileName = Console.ReadLine();
                    theJournal.SaveToFile(fileName);
                    break;
                
                // Loads a file specified by the user. Currently set to just a txt file.
                case 4:
                    Console.Write("Enter a File Name to load: ");
                    string loadFileName = Console.ReadLine();
                    theJournal.LoadFromFile(loadFileName);
                    break;
            }

        }
        // Ends the program
        Console.WriteLine("Goodbye!");
    }
}