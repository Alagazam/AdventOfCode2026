using System.Diagnostics;

namespace AoC
{
    public static class Day02
    {
        public static Int64 Day02a(string[] input)
        {
            var pattern = "roygbv";
            var length = 0;
            var current = 0;
            foreach (var c in input[0])
            {
                var next = pattern.IndexOf(c);
                if (next <= current)
                {
                    length += pattern.Length;
                }
                current = next;
            }
            length += current;
            return length;
        }

        public static Int64 Day02b(string[] input)
        {
            var pattern = "roygbv";
            var maxPattern = pattern.Substring(1) + pattern[0];

            var sorted = input[0].ToList();
            sorted.Sort((a, b) => maxPattern.IndexOf(b).CompareTo(maxPattern.IndexOf(a)));
            string[] lines = new string[] { new string(sorted.ToArray()) };
            return Day02a(lines);
        }


        static void Main(string[] args)
        {
            var lines = File.ReadAllLines("Day02.txt");
            var sw = Stopwatch.StartNew();
            Console.WriteLine("Day02a : {0}   Time: {1}", Day02a(lines), sw.ElapsedMilliseconds);
            sw.Restart();
            Console.WriteLine("Day02b : {0}   Time: {1}", Day02b(lines), sw.ElapsedMilliseconds);
        }
    }
}
