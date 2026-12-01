using System;
using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        Shape shape1 = new Square("Red", 4);

        Shape shape2 = new Rectangle("Green", 4, 4);

        Shape shape3 = new Circle("Blue", 4);

        List<Shape> shapes = new List<Shape>();
        shapes.Add(shape1);
        shapes.Add(shape2);
        shapes.Add(shape3);

        foreach(Shape shape in shapes)
        {
        double area = shape.GetArea();
        Console.WriteLine($"The color is {shape.GetColor()} and has area of {shape.GetArea()}m");
        }

    }
}