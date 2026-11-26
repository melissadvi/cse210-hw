using System;

// Exceeding Requirements: To go beyond the core requirements, I improved the Breathing activity with a more elaborate animation instead of a simple text countdown:
// - Animated bar: while the user breathes in, a bar of blocks grows one block per second.
// - Synchronized countdown: a number counts down next to the bar, so each number matches the number of blocks shown. This is done by moving the cursor with Console.SetCursorPosition, which allows updating the number and the bar on the same line.
// - Encapsulation: the animation logic is in private methods (GrowBar and ShrinkBar) inside BreathingActivity, and the speed is controlled by a single constant (_blocksPerSecond), so it is easy to change.

class Program
{
    static void Main(string[] args)
    {
        bool running = true;

        while (running)
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Quit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine();

            Activity activity = null;

            if (choice == "1")
            {
                activity = new BreathingActivity();
            }
            else if (choice == "2")
            {
                activity = new ReflectionActivity();
            }
            else if (choice == "3")
            {
                activity = new ListingActivity();
            }
            else if (choice == "4")
            {
                running = false;
            }

            if (activity != null)
            {
                activity.Run();
            }
        }
    }
}