using System.Diagnostics;
using Xunit;
using Xunit.Abstractions;

namespace AoC
{
    public class Day02Test
    {
        readonly string input =
@"obbvb";
        readonly string input2 =
@"roygbv";
        readonly string input3 =
@"vbgyor";
        readonly string input4 =
@"vvvvvv";

        readonly Int64 resultA = 16;
        readonly Int64 resultA2 = 11;
        readonly Int64 resultA3 = 30;
        readonly Int64 resultA4 = 35;

        readonly Int64 resultB = 0;

        [Fact]
        public void Day02a()
        {
            var sw = Stopwatch.StartNew();
            var lines = input.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
            var result = Day02.Day02a(lines);
            Assert.Equal(resultA, result);
            var lines2 = input2.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
            var result2 = Day02.Day02a(lines2);
            Assert.Equal(resultA2, result2);
            var lines3 = input3.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
            var result3 = Day02.Day02a(lines3);
            Assert.Equal(resultA3, result3);
            var lines4 = input4.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
            var result4 = Day02.Day02a(lines4);
            Assert.Equal(resultA4, result4);

            Console.WriteLine("Day02a : {0}   Time: {1}", result, sw.ElapsedMilliseconds);
        }


        [Fact]
        public void Day02b()
        {
            var sw = Stopwatch.StartNew();
            var lines = input.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

            var result = Day02.Day02b(lines);
            Assert.Equal(resultB, result);

            Console.WriteLine("Day02b : {0}   Time: {1}", result, sw.ElapsedMilliseconds);
        }

        public Day02Test(ITestOutputHelper output)
        {
            var converter = new AoCUtils.Converter(output);
            Console.SetOut(converter);
        }

    }

}
