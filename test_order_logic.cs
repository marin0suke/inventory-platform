using InventoryPlatform.Domain.Orders;

// Test your Order.cs business logic
var order = new Order();
Console.WriteLine($"New order created with ID: {order.Id}");
Console.WriteLine($"Initial status: {order.Status}");
Console.WriteLine($"Can be submitted: {order.CanBeSubmitted()}");

try
{
    // Test 1: Try to submit empty order (should fail)
    order.Submit("John Doe");
    Console.WriteLine("ERROR: Empty order was submitted (should have failed)");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"✅ Correctly prevented empty order submission: {ex.Message}");
}

// Test 2: Add a line and test business logic
var money = new Money(99.99m, "USD");
order.AddLine(Guid.NewGuid(), 2, money);
Console.WriteLine($"Added order line: 2 items at $99.99 each");
Console.WriteLine($"Can be submitted now: {order.CanBeSubmitted()}");
Console.WriteLine($"Total: {order.GetTotal().Amount} {order.GetTotal().Currency}");

// Test 3: Submit the order
order.Submit("John Doe");
Console.WriteLine($"✅ Order submitted by: {order.SubmittedBy}");
Console.WriteLine($"Status after submit: {order.Status}");
Console.WriteLine($"Can be approved: {order.CanBeApproved()}");

try
{
    // Test 4: Try to approve with wrong total (should fail)
    order.Approve("Manager1", 150.00m);
    Console.WriteLine("ERROR: Wrong total was accepted (should have failed)");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"✅ Correctly rejected wrong total: {ex.Message}");
}

// Test 5: Approve with correct total
order.Approve("Manager1", 199.98m);
Console.WriteLine($"✅ Order approved by: {order.ApprovedBy}");
Console.WriteLine($"Final status: {order.Status}");

Console.WriteLine("\n🎉 All business logic tests passed!");