using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score;

    public void Start()
    {
        bool running = true;
        while (running)
        {
            Console.WriteLine();
            DisplayPlayerInfo();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("1. Create a new goal");
            Console.WriteLine("2. List goals");
            Console.WriteLine("3. Save goals");
            Console.WriteLine("4. Load goals");
            Console.WriteLine("5. Record an event");
            Console.WriteLine("6. Quit");

            switch (ReadText("Select a choice from the menu: "))
            {
                case "1": CreateGoal(); break;
                case "2": ListGoalDetails(); break;
                case "3": SaveGoals(ReadText("Filename: ")); break;
                case "4": LoadGoals(ReadText("Filename: ")); break;
                case "5": RecordEvent(); break;
                case "6": running = false; break;
                default: Console.WriteLine("Invalid option."); break;
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        int level = _score / 500 + 1;
        string title = "Beginner";

        if (level >= 5)
        {
            title = "Master";
        }
        else if (level >= 3)
        {
            title = "Warrior";
        }
        else if (level >= 2)
        {
            title = "Explorer";
        }

        Console.WriteLine($"Player Score: {_score}");
        Console.WriteLine($"Level {level} - {title}");
        Console.WriteLine($"Points to next level: {500 - _score % 500}");
    }

    public void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals yet.");
            return;
        }
        Console.WriteLine("Goals:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("1.Simple Goal");
        Console.WriteLine("2.Eternal Goal");
        Console.WriteLine("3.Checklist Goal");
        string type = ReadText("Which type of goal? ");
        if (type != "1" && type != "2" && type != "3")
        {
            Console.WriteLine("Invalid type.");
            return;
        }
        string name = ReadText("Goal name: ").Replace("|", "");
        string description = ReadText("Goal description: ").Replace("|", "");
        int points = ReadNumber("Goal points: ");
        if (type == "1")
        {
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (type == "2")
        {
            _goals.Add(new EternalGoal(name, description, points));
        }
        else
        {
            int target = ReadNumber("How many times to complete it? ");
            while (target < 1)
            {
                target = ReadNumber("Please enter a number greater than 0: ");
            }
            int bonus = ReadNumber("Bonus points: ");
            _goals.Add(new Checklist(name, description, points, target, bonus));
        }
        Console.WriteLine($"Goal '{name}' created successfully!");
    }

    public void RecordEvent()
    {
        ListGoalDetails();
        if (_goals.Count == 0)
        {
            return;
        }

        int number = ReadNumber("Which goal did you accomplish? (type the number)");
        if (number < 1 || number > _goals.Count)
        {
            Console.WriteLine("Goal not found.");
            return;
        }

        _score += _goals[number - 1].RecordEvent();
        Console.WriteLine($"Your new score is: {_score}");
    }

    public void SaveGoals(string filename)
    {
        try
        {
            using (var writer = new StreamWriter(filename))
            {
                writer.WriteLine(_score);
                foreach (var goal in _goals)
                {
                    writer.WriteLine(goal.GetStringRepresentation());
                }
            }
            Console.WriteLine($"Goals saved to {filename}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Could not save: {ex.Message}");
        }
    }

    public void LoadGoals(string filename)
    {
        if(!File.Exists(filename))
        {
            Console.WriteLine($"File {filename} not found.");
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines(filename);
            int score = int.Parse(lines[0]);
            var goals = new List<Goal>();
            for (int i = 1; i < lines.Length; i++)
            {
                string[] p = lines[i].Split('|');
                string name = p[1];
                string description = p[2];
                int points = int.Parse(p[3]);

                switch (p[0])
                {
                    case "SimpleGoal":
                        goals.Add(new SimpleGoal(name, description, points, bool.Parse(p[4])));
                        break;
                    case "EternalGoal":
                        goals.Add(new EternalGoal(name, description, points, int.Parse(p[4])));
                        break;
                    case "Checklist":
                        goals.Add(new Checklist(name, description, points, int.Parse(p[4]), int.Parse(p[5]), int.Parse(p[6])));
                        break;
                    default:
                        throw new FormatException($"Unknown goal type: {p[0]}");
                }
            }

            _score = score;
            _goals = goals;
            Console.WriteLine($"Goals loaded from {filename}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Could not load: {ex.Message}");
        }
    }

    private string ReadText(string prompt)
    {
        Console.Write(prompt);
        string text = Console.ReadLine();
        if (text == null)
        {
            Environment.Exit(0);
        }
        return text.Trim();
    }

    private int ReadNumber(string prompt)
    {
        int number;
        while (!int.TryParse(ReadText(prompt), out number) || number < 0)
        {
            Console.WriteLine("Please enter a valid number.");
        }
        return number;
    }
}