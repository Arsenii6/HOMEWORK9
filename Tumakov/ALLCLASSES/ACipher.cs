using ICiphers;
namespace ACiphers
{
    public class ACipher : ICipher
    {
        public string Encode(string text)
        {
            char[] result = new char[text.Length];
            for (int i = 0; i < text.Length; i++)
            {
                if (char.IsLetter(text[i]))
                {
                    result[i] = (char)(text[i] + 1);
                }
                else
                {
                    result[i] = text[i];
                }
            }
            return new string(result);
        }
        public string Decode(string text)
        {
            char[] result = new char[text.Length];
            for (int i = 0; i < text.Length; i++)
            {
                if (char.IsLetter(text[i]))
                {
                    result[i] = (char)(text[i] - 1);
                }
                else
                {
                    result[i] = text[i];
                }
            }
            return new string(result);
        }
    }
}
