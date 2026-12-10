using System.Collections.Generic;
using System.IO;
using System.Text;

string dataDirectory = "data";
string inputPath = Path.Combine(dataDirectory, "scores.txt");
string reportPath = Path.Combine(dataDirectory, "report.txt");
string historyPath = Path.Combine(dataDirectory, "history.txt");

try
{
    Directory.CreateDirectory(dataDirectory);
    Console.WriteLine($"Входной файл: {Path.GetFullPath(inputPath)}");

    if (!File.Exists(inputPath))
    {
        Console.WriteLine("Входной файл не найден или недоступен");
        return;
    }

    string[] lines = File.ReadAllLines(inputPath, Encoding.UTF8);
    List<int> scores = ParseScores(lines);
    int skipped = lines.Length - scores.Count;
    List<string> report = BuildReport(scores, skipped);

    File.WriteAllLines(reportPath, report, Encoding.UTF8);

    string validScoresPath = Path.Combine(dataDirectory, "valid-scores.txt");
    SaveValidScores(validScoresPath, scores);
    Console.WriteLine($"Корректные результаты сохранены: {Path.GetFullPath(validScoresPath)}");

    string historyEntry = $"Сохранено: {scores.Count}; пропущено: {skipped}; сумма: {SumScores(scores)}";
    File.AppendAllText(historyPath, historyEntry + Environment.NewLine, Encoding.UTF8);

    Console.WriteLine(">>> Отчёт по файлу <<<");

    foreach (string line in report)
    {
        Console.WriteLine(line);
    }

    Console.WriteLine($"Отчёт сохранён: {Path.GetFullPath(reportPath)}");
    Console.WriteLine($"История дополнена: {Path.GetFullPath(historyPath)}");
}
catch (FileNotFoundException)
{
    Console.WriteLine("Файл для чтения не найден");
}
catch (UnauthorizedAccessException)
{
    Console.WriteLine("Нет доступа к файлу или папке");
}
catch (IOException)
{
    Console.WriteLine("Ошибка чтения или записи файла");
}

List<int> ParseScores(string[] lines)
{
    List<int> scores = new List<int>();

    foreach (string line in lines)
    {
        if (int.TryParse(line, out int score) && score >= 0 && score <= 100)
        {
            scores.Add(score);
        }
    }

    return scores;
}

int SumScores(List<int> scores)
{
    int sum = 0;

    foreach (int score in scores)
    {
        sum += score;
    }

    return sum;
}

List<string> BuildReport(List<int> scores, int skipped)
{
    List<string> report = new List<string>
    {
        $"Сохранено результатов: {scores.Count}",
        $"Пропущено строк: {skipped}",
        $"Сумма: {SumScores(scores)}"
    };

    if (scores.Count == 0)
    {
        report.Add("Среднее не вычисляется: список пуст");
    }
    else
    {
        report.Add($"Среднее: {(double)SumScores(scores) / scores.Count}");
    }

    report.Add("Результаты:");

    if (scores.Count == 0)
    {
        report.Add("Список пуст");
    }
    else
    {
        foreach (int score in scores)
        {
            report.Add(score.ToString());
        }
    }

    return report;
}

void SaveValidScores(string path, List<int> scores)
{
    List<string> validLines = new List<string>();

    foreach (int score in scores)
    {
        validLines.Add(score.ToString());
    }

    File.WriteAllLines(path, validLines, Encoding.UTF8);
}
