using AOC2026._01;
using AOC2026._02;
using AOC2026._03;
using AOC2026._05;
using AOC2026._07;
using AOC2026._08;
using AOC2026._09;
using AOC2026._10;
using AOC2026._11;

namespace AOCTest;

public class AOC2026
{
    [Fact]
    public void Day01A() => Assert.Equal(129518750, (long)new Day01A().Test());
    
    [Fact]
    public void Day01B() => Assert.Equal(284756420, (long)new Day01B().Test());
    
    [Fact]
    public void Day02A() => Assert.Equal(3958, new Day02A().Test());
    
    [Fact]
    public void Day02B() => Assert.Equal(6511, new Day02B().Test());
    
    [Fact]
    public void Day03A() => Assert.Equal(368, new Day03A().Test());
    
    [Fact]
    public void Day03B() => Assert.Equal(2072, new Day03B().Test());
    
    [Fact]
    public void Day05A() => Assert.Equal(18827, new Day05A().Test());
    
    [Fact]
    public void Day07A() => Assert.Equal("19621,15815", new Day07A().Test());
    
    [Fact]
    public void Day08A() => Assert.Equal("kqrbhfpvqrpfkqrb", new Day08A().Test());
    
    [Fact]
    public void Day09A() => Assert.Equal(8048844179, new Day09A().Test());
    
    [Fact]
    public void Day10A() => Assert.Equal(26040268800, new Day10A().Test());
        
    [Fact]
    public void Day11A() => Assert.Equal(21287311, (long)new Day11A().Test());
}