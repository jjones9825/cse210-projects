using System;

class Word
{
    // member variables
    private string _text;
    private bool _isHidden;

    //sets our initial member variables
    // constructor - text and sets isHidden to false
    public Word(string text)
    {
        _text = text;
        _isHidden = false;
    }

    //Sets hidden to true 
    public void Hide()
    {
        _isHidden = true;
    }

    // sets hidden to false
    public void Show()
    {
        _isHidden = false;
    }
    
    //returns true or false based on the above
    public bool IsHidden()
    {
        return _isHidden;
    }
    
    //Displays _ character if the word received is meant to be hidden
    public string GetDisplayText()
    {
        if (_isHidden)
        {
            return new string('_', _text.Length);
        }
        return _text;
    }
}