using System.Drawing;

// Base class for shapes that share a color and an area-calculation contract.
public abstract class Shape
{
    // The color is stored once in the base class so every shape can use the same behavior.
    string _color;

    // Derived shape constructors pass their color here with base(color).
    public Shape(string color)
    {
        _color = color;
    }

    // Return the shared color so the program can display it for every shape.
    public string GetColor()
    {
        return _color;
    }

    // Update the shared color if a shape needs to be recolored after construction.
    public void SetColor(string color)
    {
        _color = color;
    }

    // Each derived shape must provide its own area formula.
    public abstract double GetArea();
}
