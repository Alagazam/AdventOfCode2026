using System.Diagnostics;
using Xunit;
using Xunit.Abstractions;

namespace AoC
{
    public class Day04Test
    {
        readonly string input1 =
@"rgbrgbrgbr";
        readonly string input2 =
@"?rv";
        readonly string input3 =
@"o??v???y";


        readonly Int64 resultA1 = 3;
        readonly Int64 resultA2 = 2;
        readonly Int64 resultA3 = 5;
        readonly Int64 resultB1 = 0;
        [Fact]
        public void TestMatch()
        {
            Assert.Equal(-1, Day04.match("rgbrgbrgbr", "rgb"));
            Assert.Equal(-1, Day04.match("?rv", "vr"));
            Assert.Equal(1, Day04.match("rgyb", "roygbv"));
        }

        [Fact]
        public void Day04a()
        {
            var sw = Stopwatch.StartNew();

            var lines = input1.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
            var result = Day04.Day04a(lines);
            Assert.Equal(resultA1, result);

            var lines3 = input3.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
            var result3 = Day04.Day04a(lines3);
            Assert.Equal(resultA3, result3);

            var lines2 = input2.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
            var result2 = Day04.Day04a(lines2);
            Assert.Equal(resultA2, result2);



            Console.WriteLine("Day04a : {0}   Time: {1}", result, sw.ElapsedMilliseconds);
        }


        [Fact]
        public void Day04b()
        {
            var sw = Stopwatch.StartNew();
            var lines = input1.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

            var result = Day04.Day04b(lines);
            Assert.Equal(resultB1, result);

            Console.WriteLine("Day04b : {0}   Time: {1}", result, sw.ElapsedMilliseconds);
        }

        public Day04Test(ITestOutputHelper output)
        {
            var converter = new AoCUtils.Converter(output);
            Console.SetOut(converter);
        }

    }

}
