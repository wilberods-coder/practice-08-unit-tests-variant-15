namespace ExamScores.NUnitTests;

[TestFixture]
public class ScoreProcessorTests
{
    private ScoreEntry[] _first = null!;
    private ScoreEntry[] _second = null!;

    [SetUp]
    public void SetUp()
    {
        _first = [new("Анна", 10), new("Иван", 60), new("Олег", 60), new("Вера", 90)];
        _second = [new("Лена", 20), new("Дима", 60), new("Маша", 90), new("Пётр", 100)];
    }

    [TestCase(0)]
    [TestCase(72)]
    [TestCase(100)]
    public void ValidateEntry_AcceptsScoreInRange(int score)
    {
        Assert.DoesNotThrow(() => ScoreProcessor.ValidateEntry(new("Аня", score)));
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("  ")]
    public void ValidateEntry_RejectsMissingName(string? name)
    {
        Assert.Throws<ArgumentException>(() => ScoreProcessor.ValidateEntry(new(name!, 72)));
    }

    [TestCase(-1)]
    [TestCase(101)]
    public void ValidateEntry_RejectsScoreOutsideRange(int score)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ScoreProcessor.ValidateEntry(new("Аня", score)));
    }

    [TestCase(59, false)]
    [TestCase(60, true)]
    [TestCase(61, true)]
    public void IsPassed_UsesInclusiveThreshold(int score, bool expected)
    {
        Assert.That(ScoreProcessor.IsPassed(new("Аня", score)), Is.EqualTo(expected));
    }

    [Test]
    public void IsPassed_RejectsMissingName()
    {
        Assert.Throws<ArgumentException>(() => ScoreProcessor.IsPassed(new("", 60)));
    }

    [Test]
    public void IsPassed_RejectsInvalidScore()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ScoreProcessor.IsPassed(new("Аня", 101)));
    }

    [Test]
    public void SummarizePassed_CountsPassingScoresAndRepeats()
    {
        // обе записи с 60 баллами входят в сводку
        Assert.That(ScoreProcessor.SummarizePassed([_first[3], _first[1], _first[0], _first[2]]), Is.EqualTo((3, 210L)));
    }

    [Test]
    public void SummarizePassed_ReturnsZerosForEmptyArray()
    {
        Assert.That(ScoreProcessor.SummarizePassed([]), Is.EqualTo((0, 0L)));
    }

    [Test]
    public void SummarizePassed_ReturnsZerosWhenNobodyPassed()
    {
        Assert.That(ScoreProcessor.SummarizePassed([new("Аня", 10), new("Иван", 59)]), Is.EqualTo((0, 0L)));
    }

    [Test]
    public void SummarizePassed_IncludesSingleScoreAtThreshold()
    {
        Assert.That(ScoreProcessor.SummarizePassed([new("Аня", 60)]), Is.EqualTo((1, 60L)));
    }

    [Test]
    public void SummarizePassed_RejectsNullArray()
    {
        Assert.Throws<ArgumentNullException>(() => ScoreProcessor.SummarizePassed(null!));
    }

    [Test]
    public void SummarizePassed_RejectsMissingName()
    {
        Assert.Throws<ArgumentException>(() => ScoreProcessor.SummarizePassed([new("", 59)]));
    }

    [Test]
    public void SummarizePassed_RejectsInvalidScore()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ScoreProcessor.SummarizePassed([new("Аня", -1)]));
    }

    [Test]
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

        Assert.That(merged, Is.EqualTo(expected));
        Assert.That(_first, Is.EqualTo(firstBefore));
        Assert.That(_second, Is.EqualTo(secondBefore));
        Assert.That(merged, Is.Not.SameAs(_first));
        Assert.That(merged, Is.Not.SameAs(_second));
    }

    [TestCase(true)]
    [TestCase(false)]
    public void MergeSorted_ReturnsCopyWithOneEmptyInput(bool firstIsEmpty)
    {
        ScoreEntry[] single = [new("Аня", 0)];
        ScoreEntry[] empty = [];
        ScoreEntry[] merged = firstIsEmpty
            ? ScoreProcessor.MergeSorted(empty, single)
            : ScoreProcessor.MergeSorted(single, empty);

        Assert.That(merged, Is.EqualTo(new ScoreEntry[] { new("Аня", 0) }));
        Assert.That(single, Is.EqualTo(new ScoreEntry[] { new("Аня", 0) }));
        Assert.That(merged, Is.Not.SameAs(single));
    }

    [Test]
    public void MergeSorted_ReturnsNewEmptyArrayWhenBothInputsAreEmpty()
    {
        ScoreEntry[] first = [];
        ScoreEntry[] second = [];
        ScoreEntry[] merged = ScoreProcessor.MergeSorted(first, second);

        Assert.That(merged, Is.Empty);
        Assert.That(merged, Is.Not.SameAs(first));
        Assert.That(merged, Is.Not.SameAs(second));
    }

    [TestCase(true)]
    [TestCase(false)]
    public void MergeSorted_RejectsUnsortedInput(bool firstIsUnsorted)
    {
        ScoreEntry[] unsorted = [_first[1], _first[0]];
        ScoreEntry[] empty = [];
        ScoreEntry[] first = firstIsUnsorted ? unsorted : empty;
        ScoreEntry[] second = firstIsUnsorted ? empty : unsorted;

        Assert.Throws<ArgumentException>(() => ScoreProcessor.MergeSorted(first, second));
    }

    [TestCase(true)]
    [TestCase(false)]
    public void MergeSorted_RejectsNullInput(bool firstIsNull)
    {
        ScoreEntry[] first = firstIsNull ? null! : _first;
        ScoreEntry[] second = firstIsNull ? _second : null!;

        Assert.Throws<ArgumentNullException>(() => ScoreProcessor.MergeSorted(first, second));
    }

    [Test]
    public void MergeSorted_RejectsMissingName()
    {
        Assert.Throws<ArgumentException>(() => ScoreProcessor.MergeSorted([new("", 60)], _second));
    }

    [Test]
    public void MergeSorted_RejectsInvalidScore()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ScoreProcessor.MergeSorted(_first, [new("Аня", 101)]));
    }

    [Test]
    public void FindFirstCommonScore_ReturnsSmallestSharedScore()
    {
        Assert.That(ScoreProcessor.FindFirstCommonScore(_first, _second), Is.EqualTo(60));
    }

    [Test]
    public void FindFirstCommonScore_ReturnsZeroWhenBothSinglesHaveZero()
    {
        Assert.That(ScoreProcessor.FindFirstCommonScore([new("Аня", 0)], [new("Иван", 0)]), Is.EqualTo(0));
    }

    [Test]
    public void FindFirstCommonScore_ReturnsNullForDisjointScores()
    {
        Assert.That(ScoreProcessor.FindFirstCommonScore([new("Аня", 59)], _second), Is.Null);
    }

    [TestCase(true)]
    [TestCase(false)]
    public void FindFirstCommonScore_ReturnsNullWithOneEmptyInput(bool firstIsEmpty)
    {
        ScoreEntry[] first = firstIsEmpty ? [] : _first;
        ScoreEntry[] second = firstIsEmpty ? _second : [];

        Assert.That(ScoreProcessor.FindFirstCommonScore(first, second), Is.Null);
    }

    [Test]
    public void FindFirstCommonScore_ReturnsNullWhenBothInputsAreEmpty()
    {
        Assert.That(ScoreProcessor.FindFirstCommonScore([], []), Is.Null);
    }

    [TestCase(true)]
    [TestCase(false)]
    public void FindFirstCommonScore_ChecksOrderEvenWithAnEarlyMatch(bool firstIsUnsorted)
    {
        // первый балл общий, а порядок нарушен дальше
        ScoreEntry[] unsorted = [_first[0], _first[3], _first[1]];
        ScoreEntry[] first = firstIsUnsorted ? unsorted : _first;
        ScoreEntry[] second = firstIsUnsorted ? _first : unsorted;

        Assert.Throws<ArgumentException>(() => ScoreProcessor.FindFirstCommonScore(first, second));
    }

    [TestCase(true)]
    [TestCase(false)]
    public void FindFirstCommonScore_RejectsNullInput(bool firstIsNull)
    {
        ScoreEntry[] first = firstIsNull ? null! : _first;
        ScoreEntry[] second = firstIsNull ? _second : null!;

        Assert.Throws<ArgumentNullException>(() => ScoreProcessor.FindFirstCommonScore(first, second));
    }

    [Test]
    public void FindFirstCommonScore_RejectsMissingName()
    {
        Assert.Throws<ArgumentException>(() => ScoreProcessor.FindFirstCommonScore([new("", 60)], _second));
    }

    [Test]
    public void FindFirstCommonScore_RejectsInvalidScore()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ScoreProcessor.FindFirstCommonScore(_first, [new("Аня", 101)]));
    }
}
