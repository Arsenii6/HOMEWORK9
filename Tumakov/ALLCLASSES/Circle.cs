using Points;
namespace Circles
{
    public class Circle : Point
    {
        private double radius;

        public Circle(string color, bool visible, int x, int y, double radius) : base(color, visible, x, y)
        {
            this.radius = radius;
        }

        public double GetArea()
        {
            return Math.PI * radius * radius;
        }

        public override void Display()
        {
            Console.WriteLine("Окружность:");           
            Console.WriteLine($"Радиус: {radius}");
            Console.WriteLine($"Площадь: {GetArea():F2}");
        }
    }
}
