using System.Text;

namespace DZ_9
{
    internal class ACipher : ICipher
    {
        private const string LowerAlphabet = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";
        private const string UpperAlphabet = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";

        public string Encode(string text)
        {
            return Shift(text, 1);
        }

        public string Decode(string text)
        {
            return Shift(text, -1);
        }

        private string Shift(string text, int step)
        {
            StringBuilder result = new StringBuilder();
            int length = LowerAlphabet.Length;

            foreach (char c in text)
            {
                int lowerIndex = LowerAlphabet.IndexOf(c);
                int upperIndex = UpperAlphabet.IndexOf(c);

                if (lowerIndex != -1)
                {
                    int newIndex = (lowerIndex + step + length) % length;
                    result.Append(LowerAlphabet[newIndex]);
                }
                else if (upperIndex != -1)
                {
                    int newIndex = (upperIndex + step + length) % length;
                    result.Append(UpperAlphabet[newIndex]);
                }
                else
                {
                    result.Append(c);
                }
            }

            return result.ToString();
        }
    }
}
