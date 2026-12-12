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
            var count = 0;
            foreach (var row in Enumerable.Range(0, input.Length - 1))
            {
                foreach (var col in Enumerable.Range(0, input[row].Length - 1))
                {
                    if (input[row][col] == '#')
                    {
                        foreach (var col2 in Enumerable.Range(col + 1, input[row].Length - col - 1))
                        {
                            foreach (var row2 in Enumerable.Range(row, input.Length - row - 1))
                            {
                                if (input[row2][col2] == '#')
                                {
                                    var dR = row2 - row;
                                    var dC = col2 - col;
                                    var row3 = row + dC;
                                    var col3 = col - dR;
                                    var row4 = row2 + dC;
                                    var col4 = col2 - dR;

                                    if (row3 >= 0 && row3 < input.Length
                                        && col3 >= 0 && col3 < input[row3].Length
                                        && row4 >= 0 && row4 < input.Length
                                        && col4 >= 0 && col4 < input[row4].Length
                                        && input[row3][col3] == '#'
                                        && input[row4][col4] == '#'
                                        )
                                    {
                                        count++;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return count;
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
