using System.Diagnostics;

namespace AoC
{
    public static class Day04
    {
       // static string colors = "roygbv";

        public static int match(string input, string pattern)
        {
            for (int i = 0; i < input.Length; i++)
            {
                if (input[i] == '?') continue;
                if (input[i] != pattern[i % pattern.Length]) return i;
            }
            return -1;    
        }


        static int tryMatch(string line)
        {
            string pattern = "";
            while (true)
            {
                var c = line[pattern.Length];
                if (c != '?')
                {
                    pattern += c;
                    var m = match(line, pattern);
                    if (m == -1)
                    {
                        return pattern.Length;
                    }
                }
                else
                {
                    var c2 = 'x';
                    for (var i = pattern.Length; i < line.Length; i += pattern.Length + 1)
                    {
                        if (line[i] != '?')
                        {
                            c2 = line[i];
                            break;
                        }
                    }
                    pattern += c2;
                    var m = match(line, pattern);
                    if (m == -1)
                    {
                        return pattern.Length;
                    }
                }
            }
        }

        public static Int64 Day04a(string[] input)
        {
            var sum = 0;
            foreach (var line in input)
            {
               sum += tryMatch(line);
            }

            return sum;
        }

        public static Int64 Day04b(string[] input)
        {
            return 0;
        }


        static void Main(string[] args)
        {
            var lines = File.ReadAllLines("Day04.txt");
            var sw = Stopwatch.StartNew();
            Console.WriteLine("Day04a : {0}   Time: {1}", Day04a(lines), sw.ElapsedMilliseconds);
            sw.Restart();
            Console.WriteLine("Day04b : {0}   Time: {1}", Day04b(lines), sw.ElapsedMilliseconds);
        }
    }
}
