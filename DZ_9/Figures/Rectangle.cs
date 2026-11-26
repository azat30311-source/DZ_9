

namespace DZ_9
{
    public class Rectangle : Point
    {
        private double _width;
        private double _height;

        public double Width
        {
            get { return _width; }
            private set
            {
                if (value <= 0)
                    throw new ArgumentException("Ширина прямоугольника должна быть больше 0!");
                _width = value;
            }
        }

        public double Height
        {
            get { return _height; }
            private set
            {
                if (value <= 0)
                    throw new ArgumentException("Высота прямоугольника должна быть больше 0!");
                _height = value;
            }
        }

        public Rectangle(string color, bool isVisible, int x, int y, double width, double height)
            : base(color, isVisible, x, y)
        {
            Width = width;
            Height = height;
        }

        public Rectangle(string color, int x, int y, double width, double height)
            : base(color, x, y)
        {
            Width = width;
            Height = height;
        }

        public double GetArea()
        {
            return _width * _height;
        }

        public override void Print()
        {
            Console.WriteLine($"Прямоугольник | Позиция: ({X}, {Y}) | Размер: {Width:F2} x {Height:F2} | Площадь: {GetArea():F2} | Цвет: {Color} | Видимость: {(IsVisible ? "видимый" : "невидимый")}");
        }
    }
}