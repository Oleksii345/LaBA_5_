using System;

class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine().Trim());
        string[] firstTokens = Console.ReadLine().Trim().Split();
        int[] a = new int[n];
        for (int i = 0; i < n; i++)
        {
            a[i] = int.Parse(firstTokens[i]);
        }

        if (n > 1)
        {
            Sorting(a, 0, n - 1);
        }

        int m = int.Parse(Console.ReadLine().Trim());
        string[] secondTokens = Console.ReadLine().Trim().Split();

        for (int i = 0; i < m; i++)
        {
            int target = int.Parse(secondTokens[i]);
            int index = BinarySearch(a, target);

            if (i > 0)
            {
                Console.Write(" ");
            }
            Console.Write(index + 1);
        }
        Console.WriteLine();
    }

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

    static int BinarySearch(int[] arr, int target)
    {
        int left = 0;
        int right = arr.Length - 1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;

            if (arr[mid] == target)
            {
                return mid;
            }
            else if (arr[mid] < target)
            {
                left = mid + 1;
            }
            else
            {
                right = mid - 1;
            }
        }

        return -1;
    }
}

