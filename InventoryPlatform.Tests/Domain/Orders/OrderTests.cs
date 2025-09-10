using FluentAssertions;
using InventoryPlatform.Domain.Orders;
using Xunit;

namespace InventoryPlatform.Tests;

public class OrderTests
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

    [Fact]
    public void CanBeSubmitted_ReturnsTrue_WhenPendingAndHasLines()
    {
        // Arrange
        var order = new Order();
        order.AddLine(Guid.NewGuid(), 2, new Money(10, "USD"));

        // Act
        var result = order.CanBeSubmitted();

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void Submit_Throws_WhenOrderNotPending()
    {
        var order = new Order();
        order.AddLine(Guid.NewGuid(), 1, new Money(10, "USD"));
        order.Submit("alice");

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => order.Submit("bob"));
    }

    [Fact]
    public void Approve_Throws_WhenOrderNotSubmitted()
    {
        var order = new Order();
        order.AddLine(Guid.NewGuid(), 1, new Money(10, "USD"));

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            order.Approve("manager1", expectedTotal: 10));
    }

    [Fact]
    public void Approve_Throws_WhenExpectedTotalDoesNotMatch()
    {
        var order = new Order();
        order.AddLine(Guid.NewGuid(), 2, new Money(10, "USD")); // Total = 20
        order.Submit("user1");

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() =>
            order.Approve("approver1", expectedTotal: 30));

        Assert.Contains("does not match", ex.Message);
    }

    [Fact]
    public void Approve_Succeeds_WhenStatusSubmittedAndTotalMatches()
    {
        var order = new Order();
        order.AddLine(Guid.NewGuid(), 2, new Money(10, "USD")); // Total = 20
        order.Submit("user1");

        order.Approve("manager1", expectedTotal: 20);

        Assert.Equal(OrderStatus.Approved, order.Status);
        Assert.Equal("manager1", order.ApprovedBy);
    }
    
}

//phase 2 step 7.2. testing domain business rules. 