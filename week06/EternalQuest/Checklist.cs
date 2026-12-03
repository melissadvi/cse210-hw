using System;

public class Checklist : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;

    public Checklist(string name, string description, int points, int target, int bonus, int amountCompleted = 0)
        : base(name, description, points)
    {
        _target = target;
        _bonus = bonus;
        _amountCompleted = amountCompleted;
    }

    public override int RecordEvent()
    {
        if (IsCompleted())
        {
            Console.WriteLine($"Goal '{GetName()}' has already been completed.");
            return 0;
        }

        _amountCompleted++;
        int earned = GetPoints();

        if (IsCompleted())
        {
            earned += _bonus;
            Console.WriteLine($"Congratulations! You completed '{GetName()}' and got a bonus of {_bonus} points!");
        }

        Console.WriteLine($"You earned {earned} points! Progress: {_amountCompleted}/{_target}");
        return earned;
    }

    public override bool IsCompleted() => _amountCompleted >= _target;

    public override string GetDetailsString()
    {
        return $"{base.GetDetailsString()} -- Completed {_amountCompleted}/{_target} times";
    }

    public override string GetStringRepresentation()
    {
        return $"Checklist|{GetName()}|{GetDescription()}|{GetPoints()}|{_target}|{_bonus}|{_amountCompleted}";
    }
}