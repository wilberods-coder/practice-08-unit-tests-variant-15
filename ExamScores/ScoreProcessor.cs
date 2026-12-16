// ПР8, вариант 15. Слияние экзаменационных ведомостей
//
// шпора по функциям
// ScoreEntry - запись с именем студента (Student) и целым баллом (Score)
// ValidateEntry - проверяет имя и балл от 0 до 100, при ошибке кидает исключение
// IsPassed - проверяет запись и возвращает true, если балл 60 или больше
// SummarizePassed - возвращает число сдавших и сумму их баллов
// MergeSorted - сливает две ведомости в новый массив, при равенстве берёт запись из первой
// FindFirstCommonScore - ищет самый маленький общий балл, без совпадений отдаёт null
// ValidateSorted - проверяет записи и порядок баллов, одинаковые баллы допустимы
// void - метод ничего не возвращает, bool - true или false, int? - число или null
// IsNullOrWhiteSpace - проверяет, пустое ли имя или состоит ли оно из пробелов
// ThrowIfNull - кидает ArgumentNullException, если передали null
// nameof - берёт имя параметра для текста исключения
// Array.Copy - копирует часть одного массива в другой

namespace ExamScores;

public readonly record struct ScoreEntry(string Student, int Score);

public static class ScoreProcessor
{
    // порог один и тот же для проверки зачёта и сводки
    private const int PassingScore = 60;

    public static void ValidateEntry(ScoreEntry entry)
    {
        if (string.IsNullOrWhiteSpace(entry.Student))
        {
            throw new ArgumentException("Укажи имя студента.", nameof(entry));
        }

        // 0 и 100 тоже допустимы
        if (entry.Score < 0 || entry.Score > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(entry), entry.Score, "Балл должен быть от 0 до 100.");
        }
    }

    public static bool IsPassed(ScoreEntry entry)
    {
        ValidateEntry(entry);
        // ровно 60 баллов уже достаточно
        return entry.Score >= PassingScore;
    }

    public static (int Count, long TotalScore) SummarizePassed(ScoreEntry[] entries)
    {
        ArgumentNullException.ThrowIfNull(entries);

        int count = 0;
        // беру long, чтобы большая сумма поместилась
        long totalScore = 0;

        foreach (ScoreEntry entry in entries)
        {
            // IsPassed заодно проверяет запись
            if (IsPassed(entry))
            {
                count++;
                totalScore += entry.Score;
            }
        }

        return (count, totalScore);
    }

    public static ScoreEntry[] MergeSorted(ScoreEntry[] first, ScoreEntry[] second)
    {
        ValidateSorted(first, nameof(first));
        ValidateSorted(second, nameof(second));

        // выделяю новый массив сразу под все записи
        ScoreEntry[] merged = new ScoreEntry[first.Length + second.Length];
        int i = 0;
        int j = 0;
        // i и j читают входы, position показывает, куда пишу
        int position = 0;

        while (i < first.Length && j < second.Length)
        {
            // при равных баллах сначала беру запись из первого массива
            if (first[i].Score <= second[j].Score)
            {
                merged[position++] = first[i++];
            }
            else
            {
                merged[position++] = second[j++];
            }
        }

        // один массив уже закончился, копирую оставшиеся записи
        Array.Copy(first, i, merged, position, first.Length - i);
        Array.Copy(second, j, merged, position, second.Length - j);

        return merged;
    }

    public static int? FindFirstCommonScore(ScoreEntry[] first, ScoreEntry[] second)
    {
        // проверяю оба входа целиком до поиска первого совпадения
        ValidateSorted(first, nameof(first));
        ValidateSorted(second, nameof(second));

        int i = 0;
        int j = 0;

        while (i < first.Length && j < second.Length)
        {
            int firstScore = first[i].Score;
            int secondScore = second[j].Score;

            // из-за сортировки это самый маленький общий балл
            if (firstScore == secondScore)
            {
                return firstScore;
            }

            // двигаю индекс там, где балл меньше
            if (firstScore < secondScore)
            {
                i++;
            }
            else
            {
                j++;
            }
        }

        // общий балл 0 вернулся бы выше, null означает, что совпадений нет
        return null;
    }

    private static void ValidateSorted(ScoreEntry[] entries, string parameterName)
    {
        ArgumentNullException.ThrowIfNull(entries, parameterName);

        for (int i = 0; i < entries.Length; i++)
        {
            ValidateEntry(entries[i]);

            // только падение балла нарушает порядок
            if (i > 0 && entries[i - 1].Score > entries[i].Score)
            {
                throw new ArgumentException("Баллы должны идти по неубыванию.", parameterName);
            }
        }
    }
}
