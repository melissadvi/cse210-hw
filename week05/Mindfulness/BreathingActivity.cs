using System;
using System.Threading;

public class BreathingActivity : Activity
{
    private const int _blocksPerSecond = 5;
    public BreathingActivity() : base(
        "Breathing",
        "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
    }

    public override void Run()
    {
        DisplayStartingMessage();
        DateTime finalTime = DateTime.Now.AddSeconds(_duration);
        while (DateTime.Now < finalTime)
        {
            Console.WriteLine();
            Console.Write("Breath in...");
            ShowCountDown(4);
            GrowBar(4);

            Console.WriteLine();
            Console.Write("Now breathe out...");
            ShowCountDown(6);
            ShrinkBar(6);

            Console.WriteLine();
        }

        DisplayEndingMessage();
    }

    private void GrowBar(int seconds)
    {
        int top = Console.CursorTop;
        int numberLeft = Console.CursorLeft;  
        int barLeft = numberLeft + 3;          
        int written = 0;                       

        for (int s = seconds; s > 0; s--)
        {
            Console.SetCursorPosition(numberLeft, top);
            Console.Write(s);

            Console.SetCursorPosition(barLeft + written, top);
            for (int i = 0; i < _blocksPerSecond; i++)
            {
                Console.Write("■");
                written++;
                Thread.Sleep(1000 / _blocksPerSecond);
            }
        }
    }
    private void ShrinkBar(int seconds)
    {
        int top = Console.CursorTop;
        int numberLeft = Console.CursorLeft;
        int barLeft = numberLeft + 3;
        int remaining = seconds * _blocksPerSecond;

        Console.SetCursorPosition(barLeft, top);
        Console.Write(new string('■', remaining));

        for (int s = seconds; s > 0; s--)
        {
            Console.SetCursorPosition(numberLeft, top);
            Console.Write(s);

            for (int i = 0; i < _blocksPerSecond; i++)
            {
                Thread.Sleep(1000 / _blocksPerSecond);
                remaining--;
                Console.SetCursorPosition(barLeft + remaining, top);
                Console.Write(" ");
            }
        }
    }
}