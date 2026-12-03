using System;
using System.IO.Pipelines;

class Program
{
    static void Main(string[] args)
    {
        // Store different derived shapes in one list using their common base type.
        List<Shape> shapes = new List<Shape>();

        // Each constructor passes its color to Shape and stores its own dimensions.
        shapes.Add(new Square("red", 22));
        shapes.Add(new Rectangle("green", 32.3, 11));
        shapes.Add(new Circle("blue", 15));

        // Polymorphism lets the same calls use each shape's own GetArea implementation.
        foreach(Shape shape in shapes)
        {
            string shapeColor = shape.GetColor();
            double shapeArea = shape.GetArea();

            Console.WriteLine($"The area of the {shapeColor} figure is {shapeArea}cm²");
            
        }
    }
}
