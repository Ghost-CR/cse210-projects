using System.Reflection.Metadata.Ecma335;

public class Square : Shape
{
    // A square needs only one side length to calculate its area.
    private double _side;

    // Pass the color to Shape and store the square-specific side length here.
    public Square (string color, double side) : base(color)
    {
        _side = side;
    }

    // Override Shape.GetArea with the square formula: side multiplied by side.
    public override double GetArea()
    {
        return Math.Round((_side * _side), 2);
    }

}
