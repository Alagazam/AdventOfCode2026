using System.Diagnostics;
using Xunit;
using Xunit.Abstractions;

namespace AoC
{
    public class Day05Test
    {
        readonly string input =
@"[9] [*9] [/2] [1->9] [oct] [bksp]";

        readonly Int64 resultA = 4268;
        readonly Int64 resultB = 35332647;
        [Fact]
        public void Press()
        {
            Assert.Equal(9, Day05.Press("[9]", 0));
            Assert.Equal(99, Day05.Press("[9]", 9));
            Assert.Equal(999, Day05.Press("[9]", 99));
            Assert.Equal(9999, Day05.Press("[9]", 999));
            Assert.Equal(9999, Day05.Press("[9]", 9999));

            Assert.Equal(9999, Day05.Press("[1->9]", 1999));

            Assert.Equal(0, Day05.Press("[bksp]", 1));
            Assert.Equal(199, Day05.Press("[bksp]", 1999));

            Assert.Equal(3717, Day05.Press("[oct]", 1999));
            Assert.Equal(5999, Day05.Press("[oct]", 5999));

            Assert.Equal(891, Day05.Press("[*9]", 99));
            Assert.Equal(2999, Day05.Press("[*9]", 2999));

            Assert.Equal(10, Day05.Press("[/9]", 98));
            Assert.Equal(1, Day05.Press("[/9]", 9));
            Assert.Equal(0, Day05.Press("[/9]", 8));
        }

        [Fact]
        public void Day05a()
        {
            var sw = Stopwatch.StartNew();
            var lines = input.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

            var result = Day05.Day05a(lines);
            Assert.Equal(resultA, result);

            Console.WriteLine("Day05a : {0}   Time: {1}", result, sw.ElapsedMilliseconds);
        }


        [Fact]
        public void Day05b()
        {
            var sw = Stopwatch.StartNew();
            var lines = input.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

            var result = Day05.Day05b(lines);
            Assert.Equal(resultB, result);

            Console.WriteLine("Day05b : {0}   Time: {1}", result, sw.ElapsedMilliseconds);
        }

        public Day05Test(ITestOutputHelper output)
        {
            var converter = new AoCUtils.Converter(output);
            Console.SetOut(converter);
        }

    }

}
