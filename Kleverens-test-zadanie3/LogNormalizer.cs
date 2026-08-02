using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Kleverens_test_zadanie3;

public static class LogNormalizer
{
    private const string OutputDateFormat = "dd-MM-yyyy";

    private static readonly Regex Format1Regex = new(
        @"^(?<date>\d{2}\.\d{2}\.\d{4})\s+(?<time>\d{2}:\d{2}:\d{2}\.\d+)\s+(?<level>[A-Z]+)\s+(?<message>.+)$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private static readonly Regex Format2Regex = new(
        @"^(?<date>\d{4}-\d{2}-\d{2})\s+(?<time>\d{2}:\d{2}:\d{2}\.\d+)\|\s*(?<level>[A-Z]+)\|\d+\|(?<method>[^|]+)\|\s*(?<message>.+)$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public static void Main()
    {
        const string inputFile = "input.txt";
        const string outputFile = "output.txt";
        const string problemsFile = "problems.txt";

        if (!File.Exists(inputFile))
        {
            Console.WriteLine($"Файл не найден: {Path.GetFullPath(inputFile)}");
            return;
        }

        using var outputWriter = new StreamWriter(outputFile, false, new UTF8Encoding(false));
        using var problemsWriter = new StreamWriter(problemsFile, false, new UTF8Encoding(false));

        foreach (var rawLine in File.ReadLines(inputFile))
        {
            if (string.IsNullOrWhiteSpace(rawLine))
            {
                continue;
            }

            var line = rawLine.Trim();

            if (TryParseFormat1(line, out var standardizedLine) ||
                TryParseFormat2(line, out standardizedLine))
            {
                outputWriter.WriteLine(standardizedLine);
            }
            else
            {
                problemsWriter.WriteLine(rawLine);
            }
        }

        Console.WriteLine("Обработка завершена.");
    }

    public static bool TryParseFormat1(string line, out string result)
    {
        result = string.Empty;

        var match = Format1Regex.Match(line);
        if (!match.Success)
        {
            return false;
        }

        if (!DateTime.TryParseExact(
                match.Groups["date"].Value,
                "dd.MM.yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var date))
        {
            return false;
        }

        var level = NormalizeLevel(match.Groups["level"].Value);
        if (level is null)
        {
            return false;
        }

        var time = match.Groups["time"].Value;
        var message = match.Groups["message"].Value;

        result = string.Join('\t',
            date.ToString(OutputDateFormat, CultureInfo.InvariantCulture),
            time,
            level,
            "DEFAULT",
            message);

        return true;
    }

    public static bool TryParseFormat2(string line, out string result)
    {
        result = string.Empty;

        var match = Format2Regex.Match(line);
        if (!match.Success)
        {
            return false;
        }

        if (!DateTime.TryParseExact(
                match.Groups["date"].Value,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var date))
        {
            return false;
        }

        var level = NormalizeLevel(match.Groups["level"].Value);
        if (level is null)
        {
            return false;
        }

        var time = match.Groups["time"].Value;
        var method = match.Groups["method"].Value.Trim();
        var message = match.Groups["message"].Value;

        if (string.IsNullOrWhiteSpace(method))
        {
            method = "DEFAULT";
        }

        result = string.Join('\t',
            date.ToString(OutputDateFormat, CultureInfo.InvariantCulture),
            time,
            level,
            method,
            message);

        return true;
    }

    public static string? NormalizeLevel(string level)
    {
        return level.Trim().ToUpperInvariant() switch
        {
            "INFORMATION" => "INFO",
            "INFO" => "INFO",
            "WARNING" => "WARN",
            "WARN" => "WARN",
            "ERROR" => "ERROR",
            "DEBUG" => "DEBUG",
            _ => null
        };
    }
}