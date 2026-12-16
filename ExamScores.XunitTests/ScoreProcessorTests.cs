namespace ExamScores.XunitTests;

public class ScoreProcessorTests
{
    private readonly ScoreEntry[] _first;
    private readonly ScoreEntry[] _second;

    public ScoreProcessorTests()
    {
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
        ScoreEntry[] firstBefore = _first.ToArray();
        ScoreEntry[] secondBefore = _second.ToArray();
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
