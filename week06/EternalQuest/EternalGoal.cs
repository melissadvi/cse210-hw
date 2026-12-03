using System;

public class EternalGoal : Goal
{
    private int _completionCount;

    public EternalGoal(string name, string description, int points, int completionCount = 0)
        : base(name, description, points)
    {
        _completionCount = completionCount;
    }

    public override int RecordEvent()
    {
        _completionCount++;
        Console.WriteLine($"Event recorded for goal '{GetName()}'. You earned {GetPoints()} points!");
        return GetPoints();
    }

    // An eternal goal is never completed.
    public override bool IsCompleted() => false;

    public override string GetDetailsString()
    {
        return $"{base.GetDetailsString()} -- Recorded {_completionCount} times";
    }

    public override string GetStringRepresentation()
    {
        return $"EternalGoal|{GetName()}|{GetDescription()}|{GetPoints()}|{_completionCount}";
    }
}