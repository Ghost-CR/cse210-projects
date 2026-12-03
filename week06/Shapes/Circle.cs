using System.Reflection.Metadata.Ecma335;

public class Circle : Shape
{
    private double _radius;

    public Circle (string color, double radius) : base(color)
    {
        _radius = radius;
    }

    public override double GetArea()
    {
        return Math.Round(Math.PI * Math.Pow(_radius, 2), 2);
    }

}