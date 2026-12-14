using System.Diagnostics;
using System.Numerics;

namespace AoC
{
    public static class Day05
    {
        public static Int64 Press(string operation, Int64 number)
        {
            string numberStr = number.ToString();
            if (operation == "[bksp]")
            {
                if (numberStr.Length > 1)
                {
                    numberStr = numberStr.Substring(0, numberStr.Length - 1);
                    return Int64.Parse(numberStr);
                }
                else
                {
                    return 0;
                }
            }
            else if (operation == "[oct]")
            {
                numberStr = Convert.ToString(number, 8);
                return Convert.ToInt64(numberStr);
            }
            else if (operation.Contains("->"))
            {
                numberStr = numberStr.Replace(operation[1], operation[4]);
                return Int64.Parse(numberStr);
            }
            else if (operation.StartsWith("[*"))
            {
                return number * Int64.Parse(operation[2].ToString());
            }
            else if (operation.StartsWith("[/"))
            {
                return number / Int64.Parse(operation[2].ToString());
            }
            else if (operation.StartsWith("["))
            {
                return number*10 + Int64.Parse(operation[1].ToString());
            }
            return 0;
        }

        public static void DoOperation(string[] operations, Int64 number, HashSet<Int64> numbers, int opLeft)
        {
            foreach (var operation in operations)
            {
                var newNumber = Press(operation, number);
                numbers.Add(newNumber);
                if (opLeft > 1)
                {
                    DoOperation(operations, newNumber, numbers, opLeft - 1);
                }
            }
        }

        public static Int64 Day05a(string[] input)
        {
            var numbers = new HashSet<Int64>();

            var operations = input[0].Split(' ', StringSplitOptions.RemoveEmptyEntries);

            DoOperation(operations, 0, numbers, 3);

            var sum = numbers.Sum();
            return sum;
        }

        public static Int64 Day05b(string[] input)
        {
            return 0;
        }


        static void Main(string[] args)
        {
            var lines = File.ReadAllLines("Day05.txt");
            var sw = Stopwatch.StartNew();
            Console.WriteLine("Day05a : {0}   Time: {1}", Day05a(lines), sw.ElapsedMilliseconds);
            sw.Restart();
            Console.WriteLine("Day05b : {0}   Time: {1}", Day05b(lines), sw.ElapsedMilliseconds);
        }
    }
}
