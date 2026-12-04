public class Rectangle : Shape
{
    private double _side1;
    private double _side2;

    public Rectangle(string color, double sideUm, double sideDois): base(color)
    {
        _side1 = sideUm;
        _side2 = sideDois;
    }

    public override double GetArea()
    {
        return _side1 * _side2;
    }
}