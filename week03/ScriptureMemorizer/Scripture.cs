using System;
using System.Collections.Generic;

class Scripture
{
    //member variables
    private Reference _reference;
    private List<Word> _words = new List<Word>();
    private Random _random = new Random();

    // constructor - pulls in the reference and the text
    public Scripture(Reference reference, string text)
    {
        _reference = reference;
        string[] words = text.Split(' ');

        // iterates through each word of the text and adds to the word list
        foreach (string word in words)
        {
            _words.Add(new Word(word));
        }
    }

    // hides random words and replaces them with _
    public void HideRandomWords(int numberToHide)
    {
        List<Word> visibleWords = new List<Word>();

        foreach (Word word in _words)
        {
            // checks to see what words are still visible
            if (!word.IsHidden())
            {
                visibleWords.Add(word);
            }
        }

        // hides words until each word is hidden
        for (int i = 0; i < numberToHide && visibleWords.Count > 0; i++)
        {
            int index = _random.Next(visibleWords.Count);

            visibleWords[index].Hide();
            // once the word is hidden it removes it from the list so that it doesn't get checked again in the next pass through
            visibleWords.RemoveAt(index);
        }
    }

    // displays the word as hidden via _
    public string GetDisplayText()
    {
        string text = _reference.GetDisplayText() + " ";

        foreach (Word word in _words)
        {
            text += word.GetDisplayText() + " ";
        }
        
        return text.Trim();
    }

    // checks to see if the entire scripture is hidden. Ends the program if it is.
    public bool IsCompletelyHidden()
    {
        foreach (Word word in _words)
        {
            if (!word.IsHidden())
            {
                return false;
            }
        }
        return true;
    }
}