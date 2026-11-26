

namespace DZ_9
{
    public class Circle : Point
    {
        private double _radius;

        public double Radius
        {
            get { return _radius; }
            private set
            {
                if (value <= 0)
                    throw new ArgumentException("Радиус окружности должен быть больше 0!");
                _radius = value;
            }
        }

        public Circle(string color, bool isVisible, int x, int y, double radius)
            : base(color, isVisible, x, y)
        {
            Radius = radius;
        }

        public Circle(string color, int x, int y, double radius)
            : base(color, x, y)
        {
            Radius = radius;
        }

        public double GetArea()
        {
            return Math.PI * _radius * _radius;
        }

        public override void Print()
        {
            Console.WriteLine($"Окружность | Центр: ({X}, {Y}) | Радиус: {Radius:F2} | Площадь: {GetArea():F2} | Цвет: {Color} | Видимость: {(IsVisible ? "видимый" : "невидимый")}");
        }
    }
}
