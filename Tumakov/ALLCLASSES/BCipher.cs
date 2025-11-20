using ICiphers;
namespace BCiphers
{
    public class BCipher : ICipher
    {
        public string Encode(string text)
        {
            char[] result = new char[text.Length];
            for (int i = 0; i < text.Length; i++)
            {
                if (char.IsUpper(text[i]) && text[i] >= 'А' && text[i] <= 'Я')
                {
                    result[i] = (char)('Я' - (text[i] - 'А'));
                }
                else if (char.IsLower(text[i]) && text[i] >= 'а' && text[i] <= 'я')
                {
                    result[i] = (char)('я' - (text[i] - 'а'));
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
            return Encode(text);
        }
    }

}
