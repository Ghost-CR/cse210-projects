using System.Reflection.Metadata.Ecma335;

public class Rectangle : Shape
{
    private double _length;
    private double _width;

    public Rectangle (string color, double length, double width) : base(color)
    {
        _length = length;
        _width = width;
    }

    public override double GetArea()
    {
        return Math.Round((_length * _width), 2);
    }

}