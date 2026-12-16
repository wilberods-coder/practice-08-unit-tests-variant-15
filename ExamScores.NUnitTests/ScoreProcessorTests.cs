// ПР8, вариант 15. Тесты для экзаменационных ведомостей в NUnit
//
// шпора по функциям
// SetUp() - создаёт свежие массивы перед каждым тестом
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
// [TestFixture] - отмечает класс с тестами
// [Test] - один тест, [TestCase] - запуск с указанными входными данными
// Assert.DoesNotThrow проверяет, что метод отработал без ошибки
// Assert.That с Is.EqualTo сравнивает значения, с Is.Not.SameAs проверяет разные объекты
// Assert.Throws проверяет точный тип исключения
// ToArray делает копию массива, чтобы потом сравнить её с исходником

namespace ExamScores.NUnitTests;

[TestFixture]
public class ScoreProcessorTests
{
    private ScoreEntry[] _first = null!;
    private ScoreEntry[] _second = null!;

    [SetUp]
    public void SetUp()
    {
        // в обеих ведомостях есть 60 и 90, а в первой два раза по 60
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
        // один вход специально пуст, второй всё равно надо проверить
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
