namespace Practices.Tests;

[TestFixture]
public class CalculatorTests
{
    private Calculator calculator;

    // Метод выполняется перед каждым тестовым методом
    [SetUp]
    public void Setup()
    {
        calculator = new Calculator();
    }

    // Проверяем операцию сложения
    [TestCase(2, 3, ExpectedResult = 5)]
    [TestCase(-1, 1, ExpectedResult = 0)]
    [TestCase(0, 0, ExpectedResult = 0)]
    public int TestAddition(int a, int b)
    {
        return calculator.Additional(a, b);
    }

    // Проверяем операцию вычитания
    [TestCase(5, 3, ExpectedResult = 2)]
    [TestCase(-1, -1, ExpectedResult = 0)]
    [TestCase(0, 0, ExpectedResult = 0)]
    public int TestSubtraction(int a, int b)
    {
        return calculator.Subtraction(a, b);
    }

    // Проверяем операцию умножения
    [TestCase(2, 3, ExpectedResult = 6)]
    [TestCase(-1, 1, ExpectedResult = -1)]
    [TestCase(0, 5, ExpectedResult = 0)]
    public int TestMultiplication(int a, int b)
    {
        return calculator.Miltiplication(a, b);
    }

    // Проверяем операцию деления
    [TestCase(8, 2, ExpectedResult = 4)]
    [TestCase(-10, -2, ExpectedResult = 5)]
    [TestCase(0, 5, ExpectedResult = 0)]
    public int TestDivision(int a, int b)
    {
        return calculator.Division(a, b);
    }

    // Тестирование исключения при делении на ноль
    [Test]
    public void TestDivision_ThrowsDivideByZeroException()
    {
        Assert.Throws<DivideByZeroException>(() => calculator.Division(5, 0));
    }
}
