using System;
using System.IO;

public class Journal
{
    // Member variables
    public List<Entry> _entries = new List<Entry>();

    // Add Entry Method - Adds entries to the list
    public void AddEntry(Entry entry)
    {
       _entries.Add(entry);
       
    }

    // Display Method - Iterates the list and calls the Entry Display() method to display each entry from the list
    public void DisplayAll()
    {
        foreach (Entry entry in _entries)
        {
            entry.Display();
        }
    }

    // Save Method - Writes entry list into a file specified by the user
    public void SaveToFile(string fileName)
    {
        using (StreamWriter journalFile = new StreamWriter(fileName))
        {
            foreach (Entry entry in _entries)
            {
                journalFile.WriteLine($"{entry._date}|{entry._promptText}|{entry._entryText}|{entry._mood}");
            }
        }

        Console.WriteLine("Journal saved!");
    }

    // Load Method - clears entry list
    // Pulls in file from user and reads the lines
    // iterates through the stored file to load in all entries currently in the file.
    public void LoadFromFile(string fileName)
    {
        _entries.Clear();

        string[] lines = System.IO.File.ReadAllLines(fileName);

        foreach (string line in lines)
        {
            string[] parts = line.Split("|");

            string date = parts[0];
            string promptText = parts[1];
            string entryText = parts[2];
            string mood = parts[3];

            Entry entry = new Entry(date, promptText, entryText, mood);

            _entries.Add(entry);
        }
        Console.WriteLine("Journal loaded!");
    }
}