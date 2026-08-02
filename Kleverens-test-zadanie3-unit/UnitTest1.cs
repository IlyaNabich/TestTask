using Kleverens_test_zadanie3;

namespace Kleverens_test_zadanie3_unit;

[TestFixture]
public class LogNormalizerTests
{

    [Test]
    public void TryParseFormat1_ValidLine_ReturnsTrueAndCorrectString()
    {
        var input = "10.03.2025 15:14:49.523 INFORMATION Версия программы: '3.4.0.48729'";
        var expected = "10-03-2025\t15:14:49.523\tINFO\tDEFAULT\tВерсия программы: '3.4.0.48729'";

        
        var success = LogNormalizer.TryParseFormat1(input, out string actual);

        
        Assert.That(success, Is.True);
        Assert.That(actual, Is.EqualTo(expected));
    }

    [Test]
    public void TryParseFormat1_InvalidDate_ReturnsFalse()
    {
        var input = "45.03.2025 15:14:49.523 INFORMATION Ошибка даты";
        var success = LogNormalizer.TryParseFormat1(input, out _);
        
        Assert.That(success, Is.False);
    }

    [Test]
    public void TryParseFormat1_Format2LinePassed_ReturnsFalse()
    {
        var input = "2025-03-10 15:14:51.5882| INFO|11|MobileComputer.GetDeviceId| Код устройства";
        var success = LogNormalizer.TryParseFormat1(input, out _);

        
        Assert.That(success, Is.False);
    }


    

    [Test]
    public void TryParseFormat2_ValidLine_ReturnsTrueAndCorrectString()
    {
        var input = "2025-03-10 15:14:51.5882| INFO|11|MobileComputer.GetDeviceId| Код устройства: '@MINDEO-M40-D-410244015546'";
        var expected = "10-03-2025\t15:14:51.5882\tINFO\tMobileComputer.GetDeviceId\tКод устройства: '@MINDEO-M40-D-410244015546'";

        
        var success = LogNormalizer.TryParseFormat2(input, out string actual);

        
        Assert.That(success, Is.True);
        Assert.That(actual, Is.EqualTo(expected));
    }

    [Test]
    public void TryParseFormat2_EmptyMethod_FallbackToDefault()
    {
        // Поле метода состоит только из пробелов
        var input = "2025-03-10 15:14:51.5882| INFO|11|   | Сообщение без метода";
        var expected = "10-03-2025\t15:14:51.5882\tINFO\tDEFAULT\tСообщение без метода";

        
        var success = LogNormalizer.TryParseFormat2(input, out string actual);

        
        Assert.That(success, Is.True);
        Assert.That(actual, Is.EqualTo(expected));
    }

    [Test]
    public void TryParseFormat2_InvalidDate_ReturnsFalse()
    {
        // Несуществующий месяц 13
        var input = "2025-13-10 15:14:51.5882| INFO|11|Method| Текст";
        var success = LogNormalizer.TryParseFormat2(input, out _);

        
        Assert.That(success, Is.False);
    }

    

    [TestCase("INFORMATION", "INFO")]
    [TestCase("info", "INFO")]
    [TestCase("WARNING", "WARN")]
    [TestCase("warn", "WARN")]
    [TestCase("ERROR", "ERROR")]
    [TestCase("DEBUG", "DEBUG")]
    public void NormalizeLevel_ValidLevels_ReturnsCorrectStandard(string inputLevel, string expectedLevel)
    {
        var actual = LogNormalizer.NormalizeLevel(inputLevel);
        
        Assert.That(actual, Is.EqualTo(expectedLevel));
    }

    [Test]
    public void NormalizeLevel_UnknownLevel_ReturnsNull()
    {
        
        var actual = LogNormalizer.NormalizeLevel("CRITICAL");
        
        Assert.That(actual, Is.Null);
    }
}