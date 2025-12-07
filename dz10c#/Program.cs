using System;

namespace MyConsoleApp
{
    class Program
    {
        public static object FindMedian<T>(IEnumerable<T> items) where T : IComparable<T>
        {
            var sorted = items.OrderBy(x => x).ToList();
            int n = sorted.Count;

            if (n == 0)
                throw new InvalidOperationException("Collection is empty");

            int mid = n / 2;

            if (n % 2 == 1)
                return sorted[mid];

            T a = sorted[mid - 1];
            T b = sorted[mid];

            if (typeof(T) == typeof(string))
            {
                return $"{a} | {b}";
            }
            else
            {
                dynamic x = a;
                dynamic y = b;
                return (x + y) / 2.0;
            }
        }



        static void Main(string[] args)
        {
            int[] x = { 1, 5, 6, 10 };
            var y = FindMedian(x);
            Console.WriteLine(y);

            string[] words = { "lol", "banana", "cherry", "date" };
            var m = FindMedian(words);
            Console.WriteLine(m);
        }
    }
}