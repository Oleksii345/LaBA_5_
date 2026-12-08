using System;

namespace program
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());
            int L = int.Parse(Console.ReadLine());
            int[] a = new int[n];
            for (int i = 0; i < n; i++)
            {
                a[i] = int.Parse(Console.ReadLine());
            }
            Sorting(a, 0, n - 1);

            int count = 0;
            int c = 0;
            while (c < n)
            {
                count++;
                int limit = a[c] + L-1;
                while (c < n && a[c] <= limit)
                {
                    c++;
                }
            }

            for (int i = 0; i < n; i++)
            {
                Console.Write(a[i] + " ");
            }
            Console.WriteLine();
            Console.WriteLine(count);

            static void Sorting(int[] arr, int left, int right)
            {
                int pivot = arr[left + (right - left) / 2];
                int i = left;
                int j = right;
                while (i <= j)
                {
                    while (arr[i] < pivot)
                    {
                        i++;
                    }
                    while (arr[j] > pivot)
                    {
                        j--;
                    }
                    if (i <= j)
                    {
                        int temp = arr[i];
                        arr[i] = arr[j];
                        arr[j] = temp;
                        i++;
                        j--;
                    }
                }
                if (left < j)
                {
                    Sorting(arr, left, j);
                }
                if (i < right)
                {
                    Sorting(arr, i, right);
                }
            }
        }
    }
}
