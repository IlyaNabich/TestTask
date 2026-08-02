using Kleverens_test;
using NUnit.Framework;

namespace kleverens_test_zadanie1_unit;

[TestFixture]
public class StringCompressorTests
{
    // rjvghtcbz
    [Test]
    public void Compress_ExampleFromTask_ReturnsCorrectString()
    {
        var input = "aaabbcccdde";
        var expected = "a3b2c3d2e";
        
        var actual = StringCompressor.Compress(input);
        
        Assert.That(actual, Is.EqualTo(expected));
    }

    [Test]
    public void Compress_SingleCharacters_NoNumbersAdded()
    {
        var input = "abcdef";
        var expected = "abcdef";
        
        var actual = StringCompressor.Compress(input);
        
        Assert.That(actual, Is.EqualTo(expected));
    }

    [Test]
    public void Compress_LongSeries_HandlesDoubleDigitCounts()
    {
        var input = "aaaaaaaaaaaa"; 
        var expected = "a12";
        
        var actual = StringCompressor.Compress(input);
        
        Assert.That(actual, Is.EqualTo(expected));
    }

    [Test]
    public void Compress_EmptyAndNull_ReturnsSame()
    {
        Assert.That(StringCompressor.Compress(""), Is.EqualTo(""));
        Assert.That(StringCompressor.Compress(null), Is.EqualTo(null));
    }


    // ltrjvghtccbz

    [Test]
    public void Decompress_ExampleFromTask_ReturnsCorrectString()
    {
        var input = "a3b2c3d2e";
        var expected = "aaabbcccdde";
        
        var actual = StringCompressor.Decompress(input);
        
        Assert.That(actual, Is.EqualTo(expected));
    }

    [Test]
    public void Decompress_NoNumbers_ReturnsSameString()
    {
        var input = "abcdef";
        var expected = "abcdef";
        
        var actual = StringCompressor.Decompress(input);
        
        Assert.That(actual, Is.EqualTo(expected));
    }

    [Test]
    public void Decompress_DoubleDigitCounts_ExpandsCorrectly()
    {
        var input = "a12";
        var expected = "aaaaaaaaaaaa";
        
        var actual = StringCompressor.Decompress(input);
        
        Assert.That(actual, Is.EqualTo(expected));
    }

    [Test]
    public void Decompress_EmptyAndNull_ReturnsSame()
    {
        Assert.That(StringCompressor.Decompress(""), Is.EqualTo(""));
        Assert.That(StringCompressor.Decompress(null), Is.EqualTo(null));
    }
}