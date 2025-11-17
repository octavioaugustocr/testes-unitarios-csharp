namespace calculator_project.Tests;

public class CalculatorTests
{
    [Fact(DisplayName = "Given valid numbers, when sum then should success.")]
    public void GivenValidNumbers_WhenSum_ThenShouldSuccess()
    {
        // arrange
        const int resultExpected = 5;
        const int firstNumber = 3;
        const int secondNumber = 2;
        
        // act
        var resultActual = Calculator.Sum(firstNumber, secondNumber);
        
        // assert
        Assert.Equal(resultExpected, resultActual);
    }
    
    [Fact(DisplayName = "Given that the first number is invalid, but the second is valid, the sum of the results is a failure.")]
    public void GivenThatTheFirstNumberIsInvalidButTheSecondIsValidTheSumOfTheResultsIsAFailure()
    {
        // arrange
        const int resultExpected = -1;
        const int firstNumber = -5;
        const int secondNumber = 2;

        // act
        var resultActual = Calculator.Sum(firstNumber, secondNumber);

        // assert
        Assert.Equal(resultExpected, resultActual);
    }

    [Fact(DisplayName = "Given that the second number is invalid, but the first number is valid, the sum of the results is a failure.")]
    public void GivenThatTheSecondNumberIsInvalidButTheFirstNumberIsValidTheSumOfTheResultsIsAFailure()
    {
        // arrange
        const int resultExpected = -1;
        const int firstNumber = 2;
        const int secondNumber = -3;

        // act
        var resultActual = Calculator.Sum(firstNumber, secondNumber);

        // assert
        Assert.Equal(resultExpected, resultActual);
    }

    [Fact(DisplayName = "Given invalid numbers, when sum then should failure.")]
    public void GivenInvalidNumbersWhenSumThenShouldFailure()
    {
        // arrange
        const int resultExpected = -1;
        const int firstNumber = -3;
        const int secondNumber = -2;

        // act
        var resultActual = Calculator.Sum(firstNumber, secondNumber);

        // assert
        Assert.Equal(resultExpected, resultActual);
    }
}