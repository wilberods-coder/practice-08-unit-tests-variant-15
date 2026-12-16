namespace ExamScores;

public readonly record struct ScoreEntry(string Student, int Score);

public static class ScoreProcessor
{
    private const int PassingScore = 60;

    public static void ValidateEntry(ScoreEntry entry)
    {
        if (string.IsNullOrWhiteSpace(entry.Student))
        {
            throw new ArgumentException("Укажи имя студента.", nameof(entry));
        }

        if (entry.Score < 0 || entry.Score > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(entry), entry.Score, "Балл должен быть от 0 до 100.");
        }
    }

    public static bool IsPassed(ScoreEntry entry)
    {
        ValidateEntry(entry);
        return entry.Score >= PassingScore;
    }

    public static (int Count, long TotalScore) SummarizePassed(ScoreEntry[] entries)
    {
        ArgumentNullException.ThrowIfNull(entries);

        int count = 0;
        long totalScore = 0;

        foreach (ScoreEntry entry in entries)
        {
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

        ScoreEntry[] merged = new ScoreEntry[first.Length + second.Length];
        int i = 0;
        int j = 0;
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
        ValidateSorted(first, nameof(first));
        ValidateSorted(second, nameof(second));

        int i = 0;
        int j = 0;

        while (i < first.Length && j < second.Length)
        {
            int firstScore = first[i].Score;
            int secondScore = second[j].Score;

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

        return null;
    }

    private static void ValidateSorted(ScoreEntry[] entries, string parameterName)
    {
        ArgumentNullException.ThrowIfNull(entries, parameterName);

        for (int i = 0; i < entries.Length; i++)
        {
            ValidateEntry(entries[i]);

            if (i > 0 && entries[i - 1].Score > entries[i].Score)
            {
                throw new ArgumentException("Баллы должны идти по неубыванию.", parameterName);
            }
        }
    }
}
