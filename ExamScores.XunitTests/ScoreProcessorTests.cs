// ПР8, вариант 15. Тесты для экзаменационных ведомостей в xUnit
//
// шпора по функциям
// ScoreProcessorTests() - конструктор, создаёт свежие массивы перед каждым тестом
// ValidateEntry_AcceptsScoreInRange - проверяет 0, обычный балл и 100
// ValidateEntry_RejectsMissingName - проверяет null, пустую строку и пробелы
// ValidateEntry_RejectsScoreOutsideRange - проверяет баллы -1 и 101
// IsPassed_UsesInclusiveThreshold - проверяет 59, 60 и 61 балл
// IsPassed_RejectsMissingName - проверяет ошибку при пустом имени
// IsPassed_RejectsInvalidScore - проверяет ошибку при балле больше 100
// SummarizePassed_CountsPassingScoresAndRepeats - проверяет число сдавших и сумму с повторами
// SummarizePassed_ReturnsZerosForEmptyArray - ждёт два нуля для пустого массива
// SummarizePassed_ReturnsZerosWhenNobodyPassed - ждёт два нуля, когда никто не сдал
// SummarizePassed_IncludesSingleScoreAtThreshold - учитывает одну запись с 60 баллами
// SummarizePassed_RejectsNullArray - проверяет ошибку при массиве null
// SummarizePassed_RejectsMissingName - проверяет пустое имя даже у несдавшего
// SummarizePassed_RejectsInvalidScore - проверяет ошибку при отрицательном балле
// MergeSorted_KeepsDuplicatesAndFirstArrayWinsTies - проверяет повторы, порядок при равенстве и сохранность входов
// MergeSorted_ReturnsCopyWithOneEmptyInput - проверяет копию, когда один вход пуст
// MergeSorted_ReturnsNewEmptyArrayWhenBothInputsAreEmpty - ждёт новый пустой массив
// MergeSorted_RejectsUnsortedInput - проверяет сбитый порядок в каждом входе
// MergeSorted_RejectsNullInput - проверяет null по очереди в обоих входах
// MergeSorted_RejectsMissingName - проверяет пустое имя в первой ведомости
// MergeSorted_RejectsInvalidScore - проверяет неверный балл во второй ведомости
// FindFirstCommonScore_ReturnsSmallestSharedScore - ждёт меньший из двух общих баллов
// FindFirstCommonScore_ReturnsZeroWhenBothSinglesHaveZero - ждёт общий балл 0
// FindFirstCommonScore_ReturnsNullForDisjointScores - ждёт null без общих баллов
// FindFirstCommonScore_ReturnsNullWithOneEmptyInput - проверяет пустоту по очереди в обоих входах
// FindFirstCommonScore_ReturnsNullWhenBothInputsAreEmpty - ждёт null при двух пустых входах
// FindFirstCommonScore_ChecksOrderEvenWithAnEarlyMatch - проверяет порядок даже после общего балла
// FindFirstCommonScore_RejectsNullInput - проверяет null по очереди в обоих входах
// FindFirstCommonScore_RejectsMissingName - проверяет пустое имя в первой ведомости
// FindFirstCommonScore_RejectsInvalidScore - проверяет неверный балл во второй ведомости
//
// как читать тесты
// [Fact] - один тест без параметров
// [Theory] + [InlineData] - тот же тест с разными входными данными
// Record.Exception - возвращает исключение или null, если ошибки не было
// Assert.Equal сравнивает значения, Assert.NotSame проверяет разные объекты
// Assert.Throws проверяет точный тип исключения
// ToArray делает копию массива, чтобы потом сравнить её с исходником

namespace ExamScores.XunitTests;

public class ScoreProcessorTests
{
    private readonly ScoreEntry[] _first;
    private readonly ScoreEntry[] _second;

    public ScoreProcessorTests()
    {
        // в обеих ведомостях есть 60 и 90, а в первой два раза по 60
        _first = [new("Анна", 10), new("Иван", 60), new("Олег", 60), new("Вера", 90)];
        _second = [new("Лена", 20), new("Дима", 60), new("Маша", 90), new("Пётр", 100)];
    }

    [Theory]
    [InlineData(0)]
    [InlineData(72)]
    [InlineData(100)]
    public void ValidateEntry_AcceptsScoreInRange(int score)
    {
        Assert.Null(Record.Exception(() => ScoreProcessor.ValidateEntry(new("Аня", score))));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void ValidateEntry_RejectsMissingName(string? name)
    {
        Assert.Throws<ArgumentException>(() => ScoreProcessor.ValidateEntry(new(name!, 72)));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void ValidateEntry_RejectsScoreOutsideRange(int score)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ScoreProcessor.ValidateEntry(new("Аня", score)));
    }

    [Theory]
    [InlineData(59, false)]
    [InlineData(60, true)]
    [InlineData(61, true)]
    public void IsPassed_UsesInclusiveThreshold(int score, bool expected)
    {
        Assert.Equal(expected, ScoreProcessor.IsPassed(new("Аня", score)));
    }

    [Fact]
    public void IsPassed_RejectsMissingName()
    {
        Assert.Throws<ArgumentException>(() => ScoreProcessor.IsPassed(new("", 60)));
    }

    [Fact]
    public void IsPassed_RejectsInvalidScore()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ScoreProcessor.IsPassed(new("Аня", 101)));
    }

    [Fact]
    public void SummarizePassed_CountsPassingScoresAndRepeats()
    {
        // обе записи с 60 баллами входят в сводку
        Assert.Equal((3, 210L), ScoreProcessor.SummarizePassed([_first[3], _first[1], _first[0], _first[2]]));
    }

    [Fact]
    public void SummarizePassed_ReturnsZerosForEmptyArray()
    {
        Assert.Equal((0, 0L), ScoreProcessor.SummarizePassed([]));
    }

    [Fact]
    public void SummarizePassed_ReturnsZerosWhenNobodyPassed()
    {
        Assert.Equal((0, 0L), ScoreProcessor.SummarizePassed([new("Аня", 10), new("Иван", 59)]));
    }

    [Fact]
    public void SummarizePassed_IncludesSingleScoreAtThreshold()
    {
        Assert.Equal((1, 60L), ScoreProcessor.SummarizePassed([new("Аня", 60)]));
    }

    [Fact]
    public void SummarizePassed_RejectsNullArray()
    {
        Assert.Throws<ArgumentNullException>(() => ScoreProcessor.SummarizePassed(null!));
    }

    [Fact]
    public void SummarizePassed_RejectsMissingName()
    {
        Assert.Throws<ArgumentException>(() => ScoreProcessor.SummarizePassed([new("", 59)]));
    }

    [Fact]
    public void SummarizePassed_RejectsInvalidScore()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ScoreProcessor.SummarizePassed([new("Аня", -1)]));
    }

    [Fact]
    public void MergeSorted_KeepsDuplicatesAndFirstArrayWinsTies()
    {
        // сохраняю копии, чтобы поймать изменения во входных массивах
        ScoreEntry[] firstBefore = _first.ToArray();
        ScoreEntry[] secondBefore = _second.ToArray();
        // при равном балле записи из первой ведомости идут раньше
        ScoreEntry[] expected =
        [
            new("Анна", 10), new("Лена", 20),
            new("Иван", 60), new("Олег", 60), new("Дима", 60),
            new("Вера", 90), new("Маша", 90), new("Пётр", 100)
        ];

        ScoreEntry[] merged = ScoreProcessor.MergeSorted(_first, _second);

        Assert.Equal<ScoreEntry>(expected, merged);
        Assert.Equal<ScoreEntry>(firstBefore, _first);
        Assert.Equal<ScoreEntry>(secondBefore, _second);
        Assert.NotSame(_first, merged);
        Assert.NotSame(_second, merged);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void MergeSorted_ReturnsCopyWithOneEmptyInput(bool firstIsEmpty)
    {
        ScoreEntry[] single = [new("Аня", 0)];
        ScoreEntry[] empty = [];
        ScoreEntry[] merged = firstIsEmpty
            ? ScoreProcessor.MergeSorted(empty, single)
            : ScoreProcessor.MergeSorted(single, empty);

        Assert.Equal<ScoreEntry>([new("Аня", 0)], merged);
        Assert.Equal<ScoreEntry>([new("Аня", 0)], single);
        Assert.NotSame(single, merged);
    }

    [Fact]
    public void MergeSorted_ReturnsNewEmptyArrayWhenBothInputsAreEmpty()
    {
        ScoreEntry[] first = [];
        ScoreEntry[] second = [];
        ScoreEntry[] merged = ScoreProcessor.MergeSorted(first, second);

        Assert.Empty(merged);
        Assert.NotSame(first, merged);
        Assert.NotSame(second, merged);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void MergeSorted_RejectsUnsortedInput(bool firstIsUnsorted)
    {
        // один вход специально пуст, второй всё равно надо проверить
        ScoreEntry[] unsorted = [_first[1], _first[0]];
        ScoreEntry[] empty = [];
        ScoreEntry[] first = firstIsUnsorted ? unsorted : empty;
        ScoreEntry[] second = firstIsUnsorted ? empty : unsorted;

        Assert.Throws<ArgumentException>(() => ScoreProcessor.MergeSorted(first, second));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void MergeSorted_RejectsNullInput(bool firstIsNull)
    {
        ScoreEntry[] first = firstIsNull ? null! : _first;
        ScoreEntry[] second = firstIsNull ? _second : null!;

        Assert.Throws<ArgumentNullException>(() => ScoreProcessor.MergeSorted(first, second));
    }

    [Fact]
    public void MergeSorted_RejectsMissingName()
    {
        Assert.Throws<ArgumentException>(() => ScoreProcessor.MergeSorted([new("", 60)], _second));
    }

    [Fact]
    public void MergeSorted_RejectsInvalidScore()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ScoreProcessor.MergeSorted(_first, [new("Аня", 101)]));
    }

    [Fact]
    public void FindFirstCommonScore_ReturnsSmallestSharedScore()
    {
        Assert.Equal(60, ScoreProcessor.FindFirstCommonScore(_first, _second));
    }

    [Fact]
    public void FindFirstCommonScore_ReturnsZeroWhenBothSinglesHaveZero()
    {
        Assert.Equal(0, ScoreProcessor.FindFirstCommonScore([new("Аня", 0)], [new("Иван", 0)]));
    }

    [Fact]
    public void FindFirstCommonScore_ReturnsNullForDisjointScores()
    {
        Assert.Null(ScoreProcessor.FindFirstCommonScore([new("Аня", 59)], _second));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void FindFirstCommonScore_ReturnsNullWithOneEmptyInput(bool firstIsEmpty)
    {
        ScoreEntry[] first = firstIsEmpty ? [] : _first;
        ScoreEntry[] second = firstIsEmpty ? _second : [];

        Assert.Null(ScoreProcessor.FindFirstCommonScore(first, second));
    }

    [Fact]
    public void FindFirstCommonScore_ReturnsNullWhenBothInputsAreEmpty()
    {
        Assert.Null(ScoreProcessor.FindFirstCommonScore([], []));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void FindFirstCommonScore_ChecksOrderEvenWithAnEarlyMatch(bool firstIsUnsorted)
    {
        // первый балл общий, а порядок нарушен дальше
        ScoreEntry[] unsorted = [_first[0], _first[3], _first[1]];
        ScoreEntry[] first = firstIsUnsorted ? unsorted : _first;
        ScoreEntry[] second = firstIsUnsorted ? _first : unsorted;

        Assert.Throws<ArgumentException>(() => ScoreProcessor.FindFirstCommonScore(first, second));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void FindFirstCommonScore_RejectsNullInput(bool firstIsNull)
    {
        ScoreEntry[] first = firstIsNull ? null! : _first;
        ScoreEntry[] second = firstIsNull ? _second : null!;

        Assert.Throws<ArgumentNullException>(() => ScoreProcessor.FindFirstCommonScore(first, second));
    }

    [Fact]
    public void FindFirstCommonScore_RejectsMissingName()
    {
        Assert.Throws<ArgumentException>(() => ScoreProcessor.FindFirstCommonScore([new("", 60)], _second));
    }

    [Fact]
    public void FindFirstCommonScore_RejectsInvalidScore()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ScoreProcessor.FindFirstCommonScore(_first, [new("Аня", 101)]));
    }
}
