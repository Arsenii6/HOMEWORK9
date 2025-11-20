namespace Figures
{
    public abstract class Figure
    {
        protected string color;
        protected bool visible;
        protected int x, y;
        public Figure(string color, bool visible, int x, int y)
        {
            this.color = color;
            this.visible = visible;
            this.x = x;
            this.y = y;
        }
        public void MoveHorizontal(int distance)
        {
            x += distance;
        }
        public void MoveVertical(int distance)
        {
            y += distance;
        }
        public void ChangeColor(string newColor)
        {
            color = newColor;
        }
        public bool IsVisible()
        {
            return visible;
        }
        public virtual void Display()
        {
            Console.WriteLine($"Цвет: {color}");
            Console.WriteLine($"Видимость: {visible}");
            Console.WriteLine($"Позиция: ({x}, {y})");
        }
    }
}
