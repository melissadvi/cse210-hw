using System;

public class SimpleGoal : Goal
{
    private bool _isCompleted;

    public SimpleGoal(string name, string description, int points, bool isCompleted = false)
        : base(name, description, points)
    {
        _isCompleted = isCompleted;
    }

    public override int RecordEvent()
    {
        if (_isCompleted)
        {
            Console.WriteLine($"Goal '{GetName()}' has already been completed.");
            return 0;
        }

        _isCompleted = true;
        Console.WriteLine($"Goal '{GetName()}' completed! You earned {GetPoints()} points!");
        return GetPoints();
    }

    public override bool IsCompleted() => _isCompleted;

    public override string GetStringRepresentation()
    {
        return $"SimpleGoal|{GetName()}|{GetDescription()}|{GetPoints()}|{_isCompleted}";
    }
}