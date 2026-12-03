using System.Reflection.Metadata.Ecma335;

public class Circle : Shape
{
    // A circle stores its radius, which is needed to calculate its area.
    private double _radius;

    // Pass the shared color to Shape and store the circle-specific radius.
    public Circle (string color, double radius) : base(color)
    {
        _radius = radius;
    }

    // Override Shape.GetArea with the circle formula and round the result to two decimals.
    public override double GetArea()
    {
        return Math.Round(Math.PI * Math.Pow(_radius, 2), 2);
    }

}
