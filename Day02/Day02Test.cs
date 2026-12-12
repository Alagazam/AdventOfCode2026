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

        readonly string input5 =
@"rybryb";
        readonly string input6 =
@"vrvbvg";
        readonly string input7 =
@"groovyyoyo";
        readonly string input8 =
@"roygbvroygbvroygbv";

        readonly Int64 resultB5 = 32;
        readonly Int64 resultB6 = 33;
        readonly Int64 resultB7 = 55;
        readonly Int64 resultB8 = 103;

        [Fact]
        public void Day02b()
        {
            var sw = Stopwatch.StartNew();
            var lines = input5.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
            var result = Day02.Day02b(lines);
            Assert.Equal(resultB5, result);
            var lines6 = input6.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
            var result6 = Day02.Day02b(lines6);
            Assert.Equal(resultB6, result6);
            var lines7 = input7.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
            var result7 = Day02.Day02b(lines7);
            Assert.Equal(resultB7, result7);
            var lines8 = input8.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
            var result8 = Day02.Day02b(lines8);
            Assert.Equal(resultB8, result8);

            Console.WriteLine("Day02b : {0}   Time: {1}", result8, sw.ElapsedMilliseconds);
        }

        public Day02Test(ITestOutputHelper output)
        {
            var converter = new AoCUtils.Converter(output);
            Console.SetOut(converter);
        }

    }

}
