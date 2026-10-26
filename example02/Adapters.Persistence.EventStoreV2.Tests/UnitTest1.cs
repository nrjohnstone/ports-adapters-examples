using Adapters.Persistence.EventStoreV2;
using Domain.Entities;

namespace Adapters.Persistence.EventStore.Tests;

public class Tests
{
    [SetUp]
    public void Setup()
    {
    }
    
    private BookOrderRepository CreateSut()
    {
        return new BookOrderRepository();
    }
    
    [Test]
    public void CanStoreAndRetrieve_ANewBookOrder_WithNoLines()
    {
        var sut = CreateSut();

        var orderId = Guid.NewGuid();
        sut.Store(BookOrder.CreateNew("SomeSupplier", orderId));

        var bookOrder = sut.Get(orderId);

        bookOrder.Supplier.Should().Be("SomeSupplier");
        bookOrder.Id.Should().Be(orderId);
        bookOrder.State.Should().Be(BookOrderState.New);
    }
}