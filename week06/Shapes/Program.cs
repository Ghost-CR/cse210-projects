using System;
using System.IO.Pipelines;

class Program
{
    static void Main(string[] args)
    {
        List<Shape> shapes = new List<Shape>();

        shapes.Add(new Square("red", 22));
        shapes.Add(new Rectangle("green", 32.3, 11));
        shapes.Add(new Circle("blue", 15));

        foreach(Shape shape in shapes)
        {
            string shapeColor = shape.GetColor();
            double shapeArea = shape.GetArea();

            Console.WriteLine($"The area of the {shapeColor} figure is {shapeArea}cm²");
            
        }
    }
}