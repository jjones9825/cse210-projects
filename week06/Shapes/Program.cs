using System;

class Program
{
    static void Main(string[] args)
    {
        Square s = new Square("blue", 5);

        Console.WriteLine(s.GetColor());
        Console.WriteLine(s.GetArea());

        List<Shape> shapes = new List<Shape>();

        shapes.Add(s);

        Rectangle r = new Rectangle("green", 10, 5);
        shapes.Add(r);

        Circle c = new Circle("orange", 6);
        shapes.Add(c);

        foreach(Shape x in shapes)
        {
            string color = x.GetColor();

            double area = x.GetArea();
            Console.WriteLine($"The {color} shape has an area of {area}.");
        }

    }
}