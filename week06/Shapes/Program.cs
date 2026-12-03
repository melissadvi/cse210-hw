using System;

class Program
{
    static void Main(string[] args)
    {
        List<Shape> shapes = new List<Shape>();
        { 
            new Square("Blue", 2);
            new Rectangle ("Purple", 4, 6);
            new Circle ("Pink", 6);
        }

        foreach(Shape s in shapes)
        {
            Console.WriteLine($"The {s.GetColor()} shape has an area of {s.GetArea()}.");
        }
    }
}