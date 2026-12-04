using System;
using System.Diagnostics;

namespace L3
{
    class Program
    {
        static void Main(string[] args)
        {
            bool exit = false;
            while (exit == false)
            {
                Console.Clear();
                Console.WriteLine("1. Отгадай ответ\n2. Об авторе\n3. Сортировка массива\n4. Выход");
                Console.Write("Выберите пункт: ");

                int choice;
                while (!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > 4)
                    Console.Write("Ошибка! Введите число 1 - 4: ");

                switch (choice)
                {
                    case 1:
                        Game();
                        break;
                    case 2:
                        ShowAuthor(); 
                        break;
                    case 3:
                        SortArraysTask(); 
                        break;
                    case 4:
                        exit = TryExit();
                        break;
                }
            }
        }

        static void ShowAuthor()
        {
            Console.WriteLine("\nФИО: Жильцова Полина Павловна\nГруппа: 6103 - 090301D\nНажмите Enter...");
            Console.ReadLine();
        }

        static bool TryExit()
        {
            bool ok = false;
            bool exitStatus = false;
            while (!ok)
            {
                Console.Write("Выйти? (д/н): ");
                string s = Console.ReadLine();
                if (s == "д" || s == "Д") { exitStatus = true; ok = true; }
                else if (s == "н" || s == "Н") ok = true;
                else Console.WriteLine("Ошибка! Введите 'д' или 'н'");
            }
            return exitStatus;
        }

        static void Game()
        {
            Console.Clear();
            Console.WriteLine("f = log_b( √(b + sin a) / cos ^ 3(a))\n");

            double a;
            Console.Write("Введите a: ");
            while (!double.TryParse(Console.ReadLine(), out a))
                Console.Write("Ошибка! Повторите ввод a: ");

            double b;
            Console.Write("Введите b (b > 0, b != 1): ");
            while (!double.TryParse(Console.ReadLine(), out b) || b <= 0 || b == 1)
                Console.Write("Ошибка! Повторите ввод b: ");

            double correct = CalculateFunction(a, b);

            if (double.IsNaN(correct))
            {
                Console.ReadLine();
                return;
            }

            PlayGuessingGame(correct);
        }
        static double CalculateFunction(double a, double b)
        {
            if (b + Math.Sin(a) < 0)
            {
                Console.WriteLine("b + sin a < 0 — корень из отрицательного! Enter...");
                return double.NaN; 
            }

            double cosA = Math.Cos(a);
            if (cosA == 0)
            {
                Console.WriteLine("cos(a) = 0 — деление на ноль. Enter...");
                return double.NaN;
            }

            double arg = Math.Sqrt(b + Math.Sin(a)) / Math.Pow(cosA, 3);
            if (arg <= 0)
            {
                Console.WriteLine("Аргумент логарифма <= 0! Enter...");
                return double.NaN;
            }

            return Math.Round(Math.Log(arg, b), 2);
        }
        static void PlayGuessingGame(double correct)
        {
            int tries = 3;
            bool won = false;

            while (tries > 0 && !won)
            {
                Console.Write($"Ваш ответ(попыток: {tries}): ");
                double ans;
                while (!double.TryParse(Console.ReadLine(), out ans))
                    Console.Write($"Ошибка! Повторите(попыток: {tries}): ");

                if (Math.Round(ans, 2) == correct)
                {
                    Console.WriteLine("***Вы угадали. * **");
                    won = true;
                }
                else
                {
                    tries--;
                    if (tries > 0) Console.WriteLine($"Неверно.Осталось: {tries}");
                }
            }

            if (!won) Console.WriteLine($"Вы проиграли.Правильный ответ: {correct}");
            Console.WriteLine("Нажмите Enter...");
            Console.ReadLine();
        }
        static void SortArraysTask()
        {
            Console.Clear();
            Console.WriteLine("СОРТИРОВКА МАССИВА");

            int length = GetArrayLength();
            int[] originalArray = CreateAndFillArray(length);

            int[] arrayForSelection = CloneArray(originalArray);
            int[] arrayForShell = CloneArray(originalArray);

            Console.WriteLine("\nИсходный массив:");
            PrintArray(originalArray);

            Stopwatch sw1 = Stopwatch.StartNew();
            SelectionSort(arrayForSelection);
            sw1.Stop();

            Stopwatch sw2 = Stopwatch.StartNew();
            ShellSort(arrayForShell);
            sw2.Stop();

            Console.WriteLine("\nРезультаты");

            Console.WriteLine("Сортировка выбором:");
            PrintArray(arrayForSelection);
            Console.WriteLine($"Время: {sw1.Elapsed.TotalMilliseconds} мс\n");

            Console.WriteLine("Сортировка Шелла:");
            PrintArray(arrayForShell);
            Console.WriteLine($"Время: {sw2.Elapsed.TotalMilliseconds} мс\n");

            Console.WriteLine("Нажмите Enter...");
            Console.ReadLine();
        }

        static int GetArrayLength()
        {
            int length;
            Console.Write("Введите размер массива n (больше 0): ");
            while (!int.TryParse(Console.ReadLine(), out length) || length <= 0)
            {
                Console.Write("Ошибка! Длина должна быть целым числом > 0. Повторите: ");
            }
            return length;
        }

        static int[] CreateAndFillArray(int length)
        {
            int[] arr = new int[length];
            Random rnd = new Random();
            for (int i = 0; i < length; i++)
            {
                arr[i] = rnd.Next(1, 100);
            }
            return arr;
        }

        static int[] CloneArray(int[] original)
        {
            int[] copy = new int[original.Length];
            Array.Copy(original, copy, original.Length);
            return copy;
        }

        static void PrintArray(int[] arr)
        {
            if (arr.Length > 10)
            {
                Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10.");
            }
            else
            {
                for (int i = 0; i < arr.Length; i++)
                {
                    Console.Write(arr[i] + " ");
                }
                Console.WriteLine();
            }
        }

        static void SelectionSort(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[j] < arr[minIndex])
                    {
                        minIndex = j;
                    }
                }
                int temp = arr[i];
                arr[i] = arr[minIndex];
                arr[minIndex] = temp;
            }
        }

        static void ShellSort(int[] arr)
        {
            for (int gap = arr.Length / 2; gap > 0; gap /= 2)
            {
                for (int i = gap; i < arr.Length; i++)
                {
                    int temp = arr[i];
                    int j;
                    for (j = i; j >= gap && arr[j - gap] > temp; j -= gap)
                    {
                        arr[j] = arr[j - gap];
                    }
                    arr[j] = temp;
                }
            }
        }
    }
}