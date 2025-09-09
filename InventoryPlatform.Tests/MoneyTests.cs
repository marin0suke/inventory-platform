using FluentAssertions;
using InventoryPlatform.Domain.Orders;
using Xunit;

namespace InventoryPlatform.Tests;

public class MoneyTests
{
    [Fact]
    public void Money_WithNegativeAmount_ShouldThrow()
    {
        Action act = () => new Money(-5, "NZD");
        act.Should().Throw<ArgumentException>()
            .WithMessage("Amount cannot be negative*")
            .Which.ParamName.Should().Be("amount");
    }

    [Fact]
    public void TwoEqualMoneyInstances_ShouldBeEqual()
    {
        var m1 = new Money(5, "NZD");
        var m2 = new Money(5, "NZD");

        m1.Equals(m2).Should().BeTrue();
    }
}

//phase 2 step 7.2. testing domain business rules. 