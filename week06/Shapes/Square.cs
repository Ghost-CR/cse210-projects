public class Square : Shape
{
    private double _side;

    public Square (string color, double side) : base(string color)
    {
        _color = color;
        _side = side;
    }

    public override double GetArea()
    {

    }

}