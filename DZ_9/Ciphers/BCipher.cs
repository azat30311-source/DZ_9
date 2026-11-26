using System.Text;

namespace DZ_9
{
    internal class BCipher : ICipher
    {
        private const string LowerAlphabet = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";
        private const string UpperAlphabet = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";

        public string Decode(string text)
        {
            return Encode(text);
        }
        public string Encode(string text)
        {
            StringBuilder result = new StringBuilder();
            int length = LowerAlphabet.Length;
            foreach(char c in text)
            {
                int lowerIndex = LowerAlphabet.IndexOf(c);
                int upperIndex = UpperAlphabet.IndexOf(c);
                if (lowerIndex != -1)
                {
                    int newIndex = length - lowerIndex - 1;
                    result.Append(LowerAlphabet[newIndex]);
                }
                else if (upperIndex != -1)
                {
                    int newIndex = length - upperIndex - 1;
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
