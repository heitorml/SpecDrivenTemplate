using FluentAssertions;
using Moq;
using SpecDrivenTemplate.Application.Abstractions;
using SpecDrivenTemplate.Application.Orders;
using SpecDrivenTemplate.Domain.Orders;

namespace SpecDrivenTemplate.UnitTests.Application;

public sealed class CreateOrderHandlerTests
{
    [Fact] // REQ-ORD-001, REQ-ORD-005: handler persiste pedido sem desconto com DiscountPercentage = 0 e Total = Subtotal via UnitOfWork
    public async Task Handle_ValidCommand_AddsAndSaves()
    {
        var repository = new Mock<IOrderRepository>();
        Order? persistedOrder = null;
        repository
            .Setup(r => r.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
            .Callback<Order, CancellationToken>((order, _) => persistedOrder = order)
            .Returns(Task.CompletedTask);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new CreateOrderHandler(repository.Object, unitOfWork.Object);

        var result = await handler.Handle(
            new CreateOrderCommand(Guid.NewGuid(), [new OrderItemDto("SKU-1", 2, 10m)]),
            CancellationToken.None);

        result.DiscountPercentage.Should().Be(0m);
        result.Total.Should().Be(20m);
        persistedOrder.Should().NotBeNull();
        persistedOrder!.DiscountPercentage.Should().Be(0m);
        persistedOrder.Total.Should().Be(persistedOrder.Subtotal);
        repository.Verify(r => r.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Once);
        unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact] // REQ-ORD-002: validator barra comando sem itens antes do handler
    public void Validator_WithoutItems_Fails()
    {
        var validator = new CreateOrderValidator();
        var result = validator.Validate(new CreateOrderCommand(Guid.NewGuid(), []));
        result.IsValid.Should().BeFalse();
    }

    [Fact] // REQ-ORD-004: cancelar pedido inexistente retorna false (endpoint responde 404)
    public async Task Cancel_NotFound_ReturnsFalse()
    {
        var repository = new Mock<IOrderRepository>();
        repository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Order?)null);
        var handler = new CancelOrderHandler(repository.Object, Mock.Of<IUnitOfWork>());

        var result = await handler.Handle(new CancelOrderCommand(Guid.NewGuid()), CancellationToken.None);

        result.Should().BeFalse();
    }
}
