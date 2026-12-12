using System.Diagnostics;

namespace AoC
{
    public static class Day01
    {
        public static Int64 Day01a(string[] input)
        {
            IOrderedEnumerable<KeyValuePair<long, long>> sortedDict = ParseAndSort(input);
            var result = sortedDict.Take(3).Aggregate((Int64)1, (a, b) => a * b.Key);

            return result;
        }

        private static IOrderedEnumerable<KeyValuePair<long, long>> ParseAndSort(string[] input)
        {
            Dictionary<Int64, Int64> counts = new Dictionary<Int64, Int64>();
            foreach (var line in input)
            {
                var value = Int64.Parse(line);
                counts.TryGetValue(value, out var count);
                counts[value] = count + 1;
            }
            ;
            var sortedDict = from entry in counts orderby entry.Value descending select entry;
            return sortedDict;
        }

        public static Int64 Day01b(string[] input)
        {
            IOrderedEnumerable<KeyValuePair<long, long>> sortedDict = ParseAndSort(input);
            var result = sortedDict.TakeLast(3).Aggregate((Int64)1, (a, b) => a * b.Key);

            return result;
        }


        static void Main(string[] args)
        {
            var lines = File.ReadAllLines("Day01.txt");
            var sw = Stopwatch.StartNew();
            Console.WriteLine("Day01a : {0}   Time: {1}", Day01a(lines), sw.ElapsedMilliseconds);
            sw.Restart();
            Console.WriteLine("Day01b : {0}   Time: {1}", Day01b(lines), sw.ElapsedMilliseconds);
        }
    }
}
