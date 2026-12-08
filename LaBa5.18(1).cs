using System;
using System.Linq;

namespace MyApp
{
    class Program
    {
        static void Main(string[] args)
        {
            int N = int.Parse(Console.ReadLine());
            int[] a = Console.ReadLine().Split().Select(int.Parse).Take(N).OrderBy(x => x).ToArray();
            int M = int.Parse(Console.ReadLine());
            int[] b = Console.ReadLine().Split().Select(int.Parse).Take(M).ToArray();
            int [] answer = b.Select(x => Array.BinarySearch(a, x)+1).ToArray();
            Console.WriteLine(string.Join(" ", answer));
        }
    }
}
