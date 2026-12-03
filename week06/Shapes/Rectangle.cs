using System.Reflection.Metadata.Ecma335;

public class Rectangle : Shape
{
    // A rectangle stores both dimensions because its area uses length and width.
    private double _length;
    private double _width;

    // Pass the shared color to Shape and save the rectangle's two dimensions.
    public Rectangle (string color, double length, double width) : base(color)
    {
        _length = length;
        _width = width;
    }

    // Override Shape.GetArea with the rectangle formula: length multiplied by width.
    public override double GetArea()
    {
        return Math.Round((_length * _width), 2);
    }

}
