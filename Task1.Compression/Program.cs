namespace Task1.Compression;

class Program
{
    static void Main()
    {
        Console.WriteLine("Тестирование компрессии\n");

        Test("aaabbcccdde", "a3b2c3d2e");

        Test("abcde", "abcde");

        Test("aaaaa", "a5");

        Test("aaaaaaaaaaaaaaa", "a15");

        Test("", "");

        Test("z", "z");
    }

    static void Test(string input, string expected)
    {
        string compressed = StringCompressor.Compress(input);
        string decompressed = StringCompressor.Decompress(compressed);
        
        bool compressOk = compressed == expected;
        bool decompressOk = decompressed == input;
        
        Console.WriteLine($"Вход:        \"{input}\"");
        Console.WriteLine($"Сжатая:      \"{compressed}\" (Ожид: \"{expected}\") [{(compressOk ? "OK" : "FAIL")}]");
        Console.WriteLine($"Восстановл.: \"{decompressed}\" [{(decompressOk ? "OK" : "FAIL")}]");
        Console.WriteLine();
    }
}