public class PromptGenerator
{
    // Member Variables
    // Sets up the list of prompts
    public List<string> _prompts = new List<string>();
    
    //Needed to generate the random prompt.
    public Random _random;

    public PromptGenerator()
    {
        // sets up the random number index
        _random = new Random();

        // Adds prompts to the prompt list
        _prompts.Add("What are three things I'm proud of accomplishing recently?");
        _prompts.Add("Who has had a positive impact on my life recently?");
        _prompts.Add("What is one skill I'd like to improve over the next six months?");
        _prompts.Add("What brings me peace?");
        _prompts.Add("Describe your dream home in vivid detail.");
        _prompts.Add("What boundaries would improve my relationships?");
        _prompts.Add("What motivates me to do my best work?");
        _prompts.Add("If I could relive one day from my life, which would it be?");
        _prompts.Add("If today were the last page of this chapter of my life, what would the title be?");
        _prompts.Add("How have I grown this week?");
    }

    // Random Prompt Method - uses a random number based on the length of the _prompts list
    // returns the prompt with the specified index
    public string GetRandomPrompt()
    {
        int index = _random.Next(_prompts.Count);
        return _prompts[index];
    }
}