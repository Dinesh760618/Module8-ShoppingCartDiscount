
using ShoppingApp;

namespace ShoppingApp.Tests;

public class DiscountCalculatorTests
{
    private readonly DiscountCalculator calculator = new();

    [Fact]
    public void StandardDiscount_ReturnsReducedPrice()
    {
        decimal result = calculator.CalculateFinalPrice(1000, 10);

        Assert.Equal(900, result);
    }

    [Fact]
    public void ZeroDiscount_ReturnsOriginalPrice()
    {
        decimal result = calculator.CalculateFinalPrice(1000, 0);

        Assert.Equal(1000, result);
    }

    [Fact]
    public void DiscountAboveHundred_ThrowsException()
    {
        Assert.Throws<ArgumentException>(
            () => calculator.CalculateFinalPrice(1000, 120)
        );
    }

    [Fact]
    public void NegativePrice_ThrowsException()
    {
        Assert.Throws<ArgumentException>(
            () => calculator.CalculateFinalPrice(-500, 10)
        );
    }
}
