using System.Text;

namespace Task1.Compression;

public static class StringCompressor
{
    public static string Compress(string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        StringBuilder result = new StringBuilder();
        int i = 0;

        while (i < input.Length)
        {
            char currentChar = input[i];
            int count = 1;

            while (i + count < input.Length && input[i + count] == currentChar)
            {
                count++;
            }

            result.Append(currentChar);

            if (count > 1)
            {
                result.Append(count);
            }

            i += count;
        }

        return result.ToString();
    }

    public static string Decompress(string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        StringBuilder result = new StringBuilder();
        int i = 0;

        while (i < input.Length)
        {
            char currentChar = input[i];
            i++;

            int count = 0;
            while (i < input.Length && char.IsDigit(input[i]))
            {
                //конвертация из char[] в число через ascii сдвиг
                count = count * 10 + (input[i] - '0');
                i++;
            }

            if (count == 0)
            {
                count = 1;
            }

            for (int j = 0; j < count; j++)
            {
                result.Append(currentChar);
            }
        }

        return result.ToString();
    }
}