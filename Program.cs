using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string filePath = "../../../Files/Letters.txt";
        string text = File.ReadAllText(filePath);

        // Создаём список символов из прочитанного текста
        List<char> chars = new List<char>(text);

        int countVowels = 0;
        int countConsonants = 0;

        string vowelsList = "аеёиоуыэюяАЕЁИОУЫЭЮЯaeiouAEIOU";

        // Перебираем элементы списка
        for (int i = 0; i < chars.Count; i++)
        {
            char currentChar = chars[i];

            // Проверяем, является ли символ буквой
            if (char.IsLetter(currentChar))
            {
                if (vowelsList.IndexOf(currentChar) >= 0)
                {
                    countVowels++;
                }
                else
                {
                    countConsonants++;
                }
            }
        }

        Console.WriteLine($"Гласных букв: {countVowels}");
        Console.WriteLine($"Согласных букв: {countConsonants}");
    }
}