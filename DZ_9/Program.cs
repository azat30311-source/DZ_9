namespace DZ_9
{
    class Program
    {
        static void Main(string[] args)
        {
            task1();
            task2();
        }

        /// <summary>
        /// Упражнение 10.1
        /// </summary>
        static void task1()
        {
            Console.WriteLine("Упражнение 10.1. Шифрование и дешифрование строк (ACipher и BCipher).");
            Console.Write("Введите текст для шифрования: ");
            string text = Console.ReadLine();
            if (text == null || text == "")
            {
                Console.WriteLine("Ошибка: введен пустой текст.");
                return;
            }
            ICipher aCipher = new ACipher();
            string aEncoded = aCipher.Encode(text);
            string aDecoded = aCipher.Decode(aEncoded);
            Console.WriteLine($"ACipher зашифровано: {aEncoded}");
            Console.WriteLine($"ACipher расшифровано: {aDecoded}");

            ICipher bCipher = new BCipher();
            string bEncoded = bCipher.Encode(text);
            string bDecoded = bCipher.Decode(bEncoded);
            Console.WriteLine($"BCipher зашифровано: {bEncoded}");
            Console.WriteLine($"BCipher расшифровано: {bDecoded}");
        }

        /// <summary>
        /// Домашнее задание 10.1
        /// </summary>
        static void task2()
        {
            Point point = new Point("Красный", true, 1, 2);
            point.Print();
            point.MoveHorizontal(5);
            point.MoveVertical(-1);
            point.ChangeColor("Белый");
            point.Print();
            Console.WriteLine($"Видимость точки: {point.CheckVisibility()}\n");

            Circle circle = new Circle("Синий", 3, 4, 5.5);
            circle.Print();
            circle.MoveHorizontal(2);
            circle.MoveVertical(3);
            circle.ChangeColor("Жёлтый");
            circle.Print();
            Console.WriteLine($"Площадь окружности: {circle.GetArea():F2}\n");

            Rectangle rectangle = new Rectangle("Зелёный", false, 0, 0, 4, 6);
            rectangle.Print();
            rectangle.MoveHorizontal(-2);
            rectangle.MoveVertical(4);
            rectangle.ChangeColor("Чёрный");
            rectangle.Print();
            Console.WriteLine($"Площадь прямоугольника: {rectangle.GetArea():F2}");
        }
    }
}

