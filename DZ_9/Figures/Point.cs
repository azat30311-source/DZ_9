

namespace DZ_9
{
    public class Point : Figure
    {
        public int X { get; protected set; }
        public int Y { get; protected set; }

        public Point(string color, bool isVisible, int x, int y)
            : base(color, isVisible)
        {
            X = x;
            Y = y;
        }

        public Point(string color, int x, int y)
            : base(color)
        {
            X = x;
            Y = y;
        }

        public override void MoveHorizontal(int dx)
        {
            X += dx;
        }

        // Перегруженный метод: сдвиг на 1 по умолчанию
        public void MoveHorizontal()
        {
            MoveHorizontal(1);
        }

        public override void MoveVertical(int dy)
        {
            Y += dy;
        }

        // Перегруженный метод: сдвиг на 1 по умолчанию
        public void MoveVertical()
        {
            MoveVertical(1);
        }

        public override void Print()
        {
            Console.WriteLine($"Точка | Координаты: ({X}, {Y}) | Цвет: {Color} | Видимость: {(IsVisible ? "видимый" : "невидимый")}");
        }
    }
}
