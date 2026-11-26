

namespace DZ_9
{
    public abstract class Figure : IFigure
    {
        private string _color;
        public bool IsVisible { get; protected set; }

        protected Figure(string color, bool isVisible)
        {
            Color = color;
            IsVisible = isVisible;
        }

        // Перегруженный конструктор: по умолчанию фигура видимая
        protected Figure(string color) : this(color, true)
        {
        }
        public string Color
        {
            get { return _color; }
            protected set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Цвет фигуры не может быть пустым!");
                _color = value;
            }
        }

        public void ChangeColor(string newColor)
        {
            Color = newColor;
        }

        public bool CheckVisibility()
        {
            return IsVisible;
        }

        public abstract void MoveHorizontal(int dx);
        public abstract void MoveVertical(int dy);

        public virtual void Print()
        {
            Console.WriteLine($"Цвет: {Color} | Видимость: {(IsVisible ? "видимый" : "невидимый")}");
        }
    }
}