using ACiphers;
using BCiphers;
using Circles;
using ICiphers;
using Points;
using Rectangles;
namespace Tumakov
{
    class Program
    {
        static void Main()
        {
            //Задание 1
            Console.WriteLine("№1");
            ICipher aCipher = new ACipher();
            ICipher bCipher = new BCipher();
            string test = "АБВГД Привет";
            Console.WriteLine("Исходный текст: " + test);
            string aEncoded = aCipher.Encode(test);
            Console.WriteLine("ACipher encode: " + aEncoded);
            Console.WriteLine("ACipher decode: " + aCipher.Decode(aEncoded));
            string bEncoded = bCipher.Encode(test);
            Console.WriteLine("BCipher encode: " + bEncoded);
            Console.WriteLine("BCipher decode: " + bCipher.Decode(bEncoded));

            //Задание 2
            Console.WriteLine("№2");
            Point point = new Point("Красный", true, 10, 20);
            Circle circle = new Circle("Синий", true, 30, 40, 5);
            Rectangle rect = new Rectangle("Зеленый", false, 50, 60, 4, 6);
            Console.WriteLine("Начальное состояние===");
            point.Display();
            circle.Display();
            rect.Display();
            Console.WriteLine("\nПосле перемещения===");
            point.MoveHorizontal(15);
            point.MoveVertical(-5);
            point.Display();
            circle.MoveHorizontal(-10);
            circle.MoveVertical(20);
            circle.Display();
            rect.MoveVertical(30);
            rect.Display();
            Console.WriteLine("\nПосле изменения цвета===");
            point.ChangeColor("Желтый");
            circle.ChangeColor("Фиолетовый");
            point.Display();
            circle.Display();
            Console.WriteLine("\nПроверка видимости===");
            Console.WriteLine($"Видимость точки: {point.IsVisible()}");
            Console.WriteLine($"Видимость прямоугольника: {rect.IsVisible()}");
        }
    }
}