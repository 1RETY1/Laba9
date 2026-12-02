using System;
namespace Laba9
{
    internal class Program
    {
        private const int FirstThreeDigitNumber = 100;
        private const int LastThreeDigitNumber = 999;
        private const int DigitSumDivisor = 7;
        private const int ProductCount = 8;
        private const double ProductLimit = 10000;
        private const int LessThanLimit = 20;
        private const int RequiredCount = 5;
        static void Main(string[] args)
        {
            while (true)
            {
                ShowMenu();
                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Ошибка: введите целое число.");
                    continue;
                }
                if (choice == 0)
                {
                    break;
                }
                Console.WriteLine();
                RunTask(choice);
                Console.WriteLine("\nНажмите любую клавишу, чтобы продолжить...");
                Console.ReadKey();
                Console.Clear();
            }
        }
        private static void ShowMenu()
        {
            Console.WriteLine("ЛАБОРАТОРНАЯ РАБОТА №9 (вариант 11)");
            Console.WriteLine("ВЫБЕРИТЕ НОМЕР ЗАДАЧИ (11, 22, 33, 44, 55)");
            Console.WriteLine(" 0. Выход из программы");
            Console.WriteLine("11. Трехзначные числа: квадраты оканчиваются на само число / кратность семи");
            Console.WriteLine("22. Верно ли, что произведение 8 чисел меньше 10 000");
            Console.WriteLine("33. Верно ли, что количество чисел, меньших 20, равно пяти");
            Console.WriteLine("44. Среднее арифметическое чисел, кратных n");
            Console.WriteLine("55. Является ли число простым");
            Console.Write("\nВаш выбор: ");
        }
        private static void RunTask(int choice)
        {
            switch (choice)
            {
                case 11:
                    RunTask11();
                    break;
                case 22:
                    RunTask22();
                    break;
                case 33:
                    RunTask33();
                    break;
                case 44:
                    RunTask44();
                    break;
                case 55:
                    RunTask55();
                    break;
                default:
                    Console.WriteLine("Такой задачи нет в списке (11, 22, 33, 44, 55).");
                    break;
            }
        }
        // ЗАДАЧА 11: Трехзначные числа
        private static void RunTask11()
        {
            Console.WriteLine("Задача 11");
            Console.WriteLine("а) Трехзначные числа, чьи квадраты оканчиваются этими же тремя цифрами:");
            for (int number = FirstThreeDigitNumber; number <= LastThreeDigitNumber; number++)
            {
                if (number * number % 1000 == number)
                {
                    Console.WriteLine(number);
                }
            }
            Console.WriteLine("б) Трехзначные числа, кратные 7, с суммой цифр, кратной 7:");
            for (int number = FirstThreeDigitNumber; number <= LastThreeDigitNumber; number++)
            {
                if (number % DigitSumDivisor == 0 && GetDigitSum(number) % DigitSumDivisor == 0)
                {
                    Console.WriteLine(number);
                }
            }
        }
        // ЗАДАЧА 22: Произведение восьми чисел меньше 10 000
        private static void RunTask22()
        {
            Console.WriteLine("Задача 22: Верно ли, что произведение a1..a8 меньше 10 000");
            int[] numbers = ReadIntArray(ProductCount);
            if (numbers == null)
            {
                return;
            }
            double product = 1;
            for (int i = 0; i < numbers.Length; i++)
            {
                product *= numbers[i];
            }
            Console.WriteLine($"Произведение: {product}");
            PrintAnswer(product < ProductLimit);
        }
        // ЗАДАЧА 33: Количество чисел, меньших 20, равно пяти
        private static void RunTask33()
        {
            Console.WriteLine("Задача 33: Верно ли, что количество чисел ai < 20 равно пяти");
            if (!TryReadNaturalNumber("Введите количество чисел n: ", out int count))
            {
                return;
            }
            int[] numbers = ReadIntArray(count);
            if (numbers == null)
            {
                return;
            }
            int lessCount = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] < LessThanLimit)
                {
                    lessCount++;
                }
            }
            Console.WriteLine($"Количество чисел, меньших {LessThanLimit}: {lessCount}");
            PrintAnswer(lessCount == RequiredCount);
        }
        // ЗАДАЧА 44: Среднее арифметическое чисел, кратных n
        private static void RunTask44()
        {
            Console.WriteLine("Задача 44: Среднее арифметическое чисел ai, кратных n");
            if (!TryReadNaturalNumber("Введите количество чисел m: ", out int count))
            {
                return;
            }
            if (!TryReadNaturalNumber("Введите число n: ", out int divisor))
            {
                return;
            }
            int[] numbers = ReadIntArray(count);
            if (numbers == null)
            {
                return;
            }
            int sum = 0;
            int multiplesCount = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] % divisor == 0)
                {
                    sum += numbers[i];
                    multiplesCount++;
                }
            }
            if (multiplesCount == 0)
            {
                Console.WriteLine($"Среди заданных чисел нет кратных {divisor}.");
                return;
            }
            double average = (double)sum / multiplesCount;
            Console.WriteLine($"Среднее арифметическое чисел, кратных {divisor}: {average:F2}");
        }
        // ЗАДАЧА 55: Простое ли число (без цикла с условием)
        private static void RunTask55()
        {
            Console.WriteLine("Задача 55: Является ли число простым");
            if (!TryReadNaturalNumber("Введите натуральное число: ", out int number))
            {
                return;
            }
            PrintAnswer(IsPrime(number));
        }
        // Простое число: больше 1 и не имеет других делителей, кроме 1 и самого себя
        private static bool IsPrime(int number)
        {
            if (number < 2)
            {
                return false;
            }
            for (int divisor = 2; divisor <= number / divisor; divisor++)
            {
                if (number % divisor == 0)
                {
                    return false;
                }
            }
            return true;
        }
        private static int GetDigitSum(int number)
        {
            int sum = 0;
            for (int rest = number; rest > 0; rest /= 10)
            {
                sum += rest % 10;
            }
            return sum;
        }
        private static void PrintAnswer(bool isTrue)
        {
            Console.WriteLine(isTrue ? "Ответ: да" : "Ответ: нет");
        }
        // Считывает count целых чисел, при ошибке ввода возвращает null
        private static int[] ReadIntArray(int count)
        {
            int[] numbers = new int[count];
            for (int i = 0; i < count; i++)
            {
                Console.Write($"Число {i + 1}: ");
                if (!int.TryParse(Console.ReadLine(), out numbers[i]))
                {
                    Console.WriteLine("Ошибка ввода числа.");
                    return null;
                }
            }
            return numbers;
        }
        private static bool TryReadNaturalNumber(string message, out int number)
        {
            Console.Write(message);
            if (!int.TryParse(Console.ReadLine(), out number) || number <= 0)
            {
                Console.WriteLine("Ошибка: нужно ввести натуральное число.");
                return false;
            }
            return true;
        }
    }
}