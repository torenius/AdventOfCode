using AOC2026._01;

namespace AOCTest;

public class AOC2026
{
    [Fact]
    public void Day01A() => Assert.Equal(129518750, (long)new Day01A().Test());
    
    [Fact]
    public void Day01B() => Assert.Equal(284756420, (long)new Day01B().Test());
}