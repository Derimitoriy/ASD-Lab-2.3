using System;
using System.IO;
using System.Collections.Generic;

namespace CombinatorialLab
{
    class Program
    {
        static string filePath = @"C:\Users\user\source\repos\ASD Lab 2.3\TextFile1.txt";

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
// Рівень 1
            Console.WriteLine("=== Завдання першого рівня ===");
            int n1 = 6;
            int k1 = 2;
            Console.WriteLine("Тип вибірки: комбінації без повторень (сполучення)");
            long combinationsCount = Combinations(n1, k1);
            Console.WriteLine($"Кількість варіантів обрати {k1} з {n1}: {combinationsCount}");
            Console.WriteLine();
// Рівень 2
            Console.WriteLine("=== Завдання другого рівня ===");
            int digitsCount = 4;
            int length = 8;
            Console.WriteLine("Тип вибірки: розміщення з повтореннями");
            long placementsWithRep = (long)Math.Pow(digitsCount, length);
            Console.WriteLine($"Кількість восьмизначних номерів: {placementsWithRep}");
            Console.WriteLine();

// Рівень 3
            Console.WriteLine("=== Завдання третього рівня ===");
            Console.WriteLine("Генерація всіх сполучень з 2 по 6 у лексикографічному порядку...");
            try
            {
                WriteCombinationsToFile(filePath, n1, k1);
                Console.WriteLine($"Результат успішно записано у файл: {filePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка запису у файл: {ex.Message}");
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }

        static long Factorial(int x)
        {
            if (x < 0) throw new ArgumentException("Факторіал визначений тільки для невід'ємних чисел");
            long result = 1;
            for (int i = 2; i <= x; i++)
                result *= i;
            return result;
        }

        static long Combinations(int n, int k)
        {
            if (k < 0 || k > n) return 0;
            long result = 1;
            for (int i = 1; i <= k; i++)
            {
                result = result * (n - i + 1) / i;
            }
            return result;
        }

        static void WriteCombinationsToFile(string path, int n, int k)
        {
            using (StreamWriter writer = new StreamWriter(path, false, System.Text.Encoding.UTF8))
            {
                if (k == 0)
                {
                    writer.WriteLine("(порожня множина)");
                    return;
                }
                int[] comb = new int[k];
                for (int i = 0; i < k; i++)
                    comb[i] = i + 1;

                while (true)
                {
                    writer.WriteLine(string.Join(" ", comb));

                    int i = k - 1;
                    while (i >= 0 && comb[i] == n - k + i + 1)
                        i--;

                    if (i < 0) break;

                    comb[i]++;
                    for (int j = i + 1; j < k; j++)
                        comb[j] = comb[j - 1] + 1;
                }
            }
        }
    }
}