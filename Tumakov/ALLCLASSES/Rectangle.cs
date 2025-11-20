using Points;
namespace Rectangles
{
    public class Rectangle : Point
{
    private double width;
    private double height;
    
    public Rectangle(string color, bool visible, int x, int y, double width, double height) : base(color, visible, x, y)
    {
        this.width = width;
        this.height = height;
    }
    
    public double GetArea()
    {
        return width * height;
    }    
    public override void Display()
    {
        Console.WriteLine("Прямоугольник:");
        base.Display();
        Console.WriteLine($"Ширина: {width}, Высота: {height}");
        Console.WriteLine($"Площадь: {GetArea():F2}");
    }
}
}
