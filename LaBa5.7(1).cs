using System;

namespace MyApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Введіть кількість елементів масиву: ");
            int n = int.Parse(Console.ReadLine());
            int[] arr = null;

            Console.WriteLine("Якщо ви хочете ввести масив?:");
            Console.WriteLine("1 - Випадковим чином");
            Console.WriteLine("2 - Вручну");
            Console.WriteLine("Введіть ваш вибір: ");   

            int firstchoice = int.Parse(Console.ReadLine());

            if (firstchoice == 1)
            {
                arr = new int[n];
                Random rand = new Random();
                Console.WriteLine("Введіть межі для випадкових чисел: ");
                Console.WriteLine("Мінімальне значення: ");
                int min = int.Parse(Console.ReadLine());
                Console.WriteLine("Максимальне значення: ");
                int max = int.Parse(Console.ReadLine());
                for (int i = 0; i < n; i++)
                {
                    arr[i] = rand.Next(min, max);
                }
            }
            else if (firstchoice == 2)
            {
                arr = new int[n];
                Console.WriteLine("Як бажаєте ввести? В одну стрічку чи в кілька? (1 - в одну стрічку, 2 - в кілька)");
                int secondchoice = int.Parse(Console.ReadLine());
                if (secondchoice == 1)
                {
                    Console.WriteLine("Введіть елементи масиву через пробіл: ");
                    string[] input = Console.ReadLine().Split(' ');
                    for (int i = 0; i < n; i++)
                    {
                        arr[i] = int.Parse(input[i]);
                    }
                }
                else if (secondchoice == 2)
                {
                    Console.WriteLine("Введіть елементи масиву: ");
                    for (int i = 0; i < n; i++)
                    {
                        arr[i] = int.Parse(Console.ReadLine());
                    }
                }
            }
            else
            {
                Console.WriteLine("Невірний вибір. Будь ласка, спробуйте ще раз.");
                return;
            }

            for (int i = 0; i < n; i++)
            {
                if (arr[i] < 0)
                {
                    arr[i] = Math.Abs(arr[i]);
                }
            }

            for (int i = 0; i < n; i++)
            {
                Console.Write(arr[i] + " ");
            }
            Console.WriteLine();
            MinimalElement(arr);
            static void MinimalElement(int[] arr)
            {
                int min1 = arr[0];
                int min2 = int.MaxValue;
                for (int i = 1; i < arr.Length; i++)
                {
                    if (arr[i] < min1)
                    {
                        min2 = min1;
                        min1 = arr[i];
                    }
                    else if (arr[i] < min2 && arr[i] != min1)
                    {
                        min2 = arr[i];
                    }
                }
                Console.WriteLine("Minimal element: " + min1);
                Console.WriteLine("Second minimal element: " + min2);
                
            }
        }
    }
}
