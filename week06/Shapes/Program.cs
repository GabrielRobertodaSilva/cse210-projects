using System;

class Program
{
    static void Main(string[] args)
    {
        List<Shape> shapes = new List<Shape>();

        shapes.Add(new Circle("Blue" , 22));
        shapes.Add(new Square("Green", 2));
        shapes.Add(new Rectangle("Black", 10, 14));
        
        foreach (Shape shape in shapes)
        {
            Console.WriteLine($"Colo:{shape.GetColor()} - Area: {shape.GetArea()}");
        }
    }
}