using System;
using System.Collections;
using System.Security.Cryptography.X509Certificates;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Start()
    {
        string choice = "";

        while(choice != "7")
        {
            Console.Clear();
            DisplayPlayerInfo();
            Console.WriteLine($"Current Level: {GetLevel()}");
            Console.WriteLine($"Points left until next level: {PointsToNextLevel()}");

            Console.WriteLine();
            Console.WriteLine("-------- Eternal Quest -----------");
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Save Goals");
            Console.WriteLine("4. Load Goals");
            Console.WriteLine("5. Record Event");
            Console.WriteLine("6. Display Score");
            Console.WriteLine("7. Quit");
            Console.WriteLine("Select a choice: ");

            choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateGoal();
                    break;
                case "2":
                    ListGoalDetails();
                    break;
                case "3":
                    SaveGoals();
                    break;
                case "4":
                    LoadGoals();
                    break;
                case "5":
                    RecordEvent();
                    break;
                case "6":
                    DisplayPlayerInfo();
                    Console.ReadLine();
                    break;
            }
        }
    }
    
    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"Current Score: {_score}");
    }

    public void ListGoalNames()
    {
        for(int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i+1}. {_goals[i].GetShortName()}");
        }
    }
    
    public void ListGoalDetails()
    {
        Console.WriteLine("Goals:");

        for(int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
        Console.ReadLine();
    }

    public void CreateGoal()
    {
        Console.WriteLine("Goal Types:");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");

        Console.Write("Select a Goal: ");
        string type = Console.ReadLine();

        Console.Write("What is your goal called? ");
        string name = Console.ReadLine();

        Console.Write("Write a short description of your goal: ");
        string description = Console.ReadLine();

        Console.Write("How many points is it worth? ");
        int points = int.Parse(Console.ReadLine());

        switch (type)
        {
            case "1":
                _goals.Add(new SimpleGoal(name, description, points));
                break;
            case "2":
                _goals.Add(new EternalGoal(name, description, points));
                break;
            case "3":
                Console.Write("How many times do you want to complete it? ");
                int target = int.Parse(Console.ReadLine());

                Console.Write("What is the bonus for completing it that many times? ");
                int bonus = int.Parse(Console.ReadLine());

                _goals.Add(new ChecklistGoal(name, description, points, target, bonus));

                break;
        }       
    }

    public void RecordEvent()
    {
        ListGoalNames();

        Console.Write("Which goal did you complete? ");

        int choice = int.Parse(Console.ReadLine());

        Goal goal = _goals[choice - 1];

        int oldLevel = GetLevel();

        int earned = goal.RecordEvent();

        int newLevel = GetLevel();

        if(newLevel > oldLevel)
        {
            Console.WriteLine($"Congratulations! You are now Level {newLevel}!");
        }
        _score += earned;

        Console.WriteLine($"You earned {earned} points!");

        Console.ReadLine();
    }
    
    public void SaveGoals()
    {
        Console.Write("Filename: ");
        string file = Console.ReadLine();

        using (StreamWriter output = new StreamWriter(file))
        {
            output.WriteLine(_score);

            foreach (Goal goal in _goals)
            {
                output.WriteLine(goal.GetStringRepresentation());
            }
        }
        
        Console.WriteLine("Goals saved.");
        Console.ReadLine();
    }
    
    public void LoadGoals()
    {
        Console.Write("Filename: ");
        string file = Console.ReadLine();

        _goals.Clear();

        string[] lines = File.ReadAllLines(file);

        _score = int.Parse(lines[0]);

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split('|');

            string type = parts[0];

            if (type == "SimpleGoal")
            {
                SimpleGoal goal = new SimpleGoal(parts[1], parts[2], int.Parse(parts[3]));

                if (bool.Parse(parts[4]))
                {
                    goal.RecordEvent();
                }
                _goals.Add(goal);
            }

            else if (type == "EternalGoal")
            {
                _goals.Add(new EternalGoal(parts[1], parts[2], int.Parse(parts[3])));
            }

            else if (type == "ChecklistGoal")
            {
                ChecklistGoal goal = new ChecklistGoal(parts[1], parts[2], int.Parse(parts[3]), int.Parse(parts[5]), int.Parse(parts[6]));

                int completed = int.Parse(parts[4]);

                for (int j= 0; j < completed; j++)
                {
                    goal.RecordEvent();
                }

                _goals.Add(goal);
            }
        }

        Console.WriteLine("Goals loaded.");
        Console.ReadLine();
    }    
    
    public void DisplayGoals()
    {
        foreach(Goal goal in _goals)
        {
            Console.WriteLine(goal.GetDetailsString());
        }
    }

    public void RecordEvent(int index)
    {
        int points = _goals[index].RecordEvent();
        _score += points;

        Console.WriteLine($"You earned {points} points!");
        
        int oldLevel = GetLevel();

        int newLevel = GetLevel();

        if(newLevel > oldLevel)
        {
            Console.WriteLine($"Congratulations! You are now Level {newLevel}!");
        }
    }

    public void DisplayScore()
    {
        Console.WriteLine($"Your score is {_score}");
    }

    public int GetLevel()
    {
        return (_score / 1000) + 1;
    }

    public int PointsToNextLevel()
    {
        int nextLevelScore = (GetLevel()) * 1000;
        return nextLevelScore - _score;
    }
}