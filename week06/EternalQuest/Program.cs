using System;
// This is the main program file for the EternalQuest application. It demonstrates the usage of different goal types: SimpleGoal, EternalGoal, and Checklist.
// Creativity: I added a leveling system. The player goes up one level every 500 points, earns a title (Beginner, Explorer, Warrior, Master), and can see how many points are needed to reach the next level.
// Author: Melissa A. Vieira

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Welcome to EternalQuest!");
        GoalManager goalManager = new GoalManager();
        goalManager.Start();
    }
}