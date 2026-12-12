using System.Diagnostics;

namespace AoC
{
    public static class Day03
    {
        public static Int64 Day03a(string[] input)
        {
            var count = 0;
            foreach (var row in Enumerable.Range(0, input.Length - 1))
            {
                foreach (var col in Enumerable.Range(0, input[row].Length - 1))
                {
                    if (input[row][col] == '#')
                    {
                        foreach (var col2 in Enumerable.Range(col + 1, input[row].Length - col - 1))
                        {
                            var row2 = row + col2 - col;
                            if (row2 < input.Length
                                && input[row][col2] == '#'
                                && input[row2][col] == '#'
                                && input[row2][col2] == '#'
                                )
                            {
                                count++;
                            }
                        }
                    }
                }
            }
            return count;
        }

        public static Int64 Day03b(string[] input)
        {
            return 0;
        }


        static void Main(string[] args)
        {
            var lines = File.ReadAllLines("Day03.txt");
            var sw = Stopwatch.StartNew();
            Console.WriteLine("Day03a : {0}   Time: {1}", Day03a(lines), sw.ElapsedMilliseconds);
            sw.Restart();
            Console.WriteLine("Day03b : {0}   Time: {1}", Day03b(lines), sw.ElapsedMilliseconds);
        }
    }
}
