using FluentAssertions;
using Moq;
using SpecDrivenTemplate.Application.Abstractions;
using SpecDrivenTemplate.Application.Orders;
using SpecDrivenTemplate.Domain.Orders;

namespace SpecDrivenTemplate.UnitTests.Application;

public sealed class ApplyOrderDiscountHandlerTests
{
    [Fact] // REQ-ORD-005, REQ-ORD-008: handler aplica desconto, atualiza repositório e persiste via UnitOfWork
    public async Task Handle_ValidCommand_AppliesDiscountUpdatesAndSaves()
    {
        var order = Order.Create(Guid.NewGuid(), [new OrderItem("SKU-1", 2, 50m)]);
        order.ClearDomainEvents();

        var repository = new Mock<IOrderRepository>();
        repository.Setup(r => r.GetByIdAsync(order.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new ApplyOrderDiscountHandler(repository.Object, unitOfWork.Object);

        var result = await handler.Handle(
            new ApplyOrderDiscountCommand(order.Id, 15m),
            TestContext.Current.CancellationToken);

        result.Should().NotBeNull();
        result!.DiscountPercentage.Should().Be(15m);
        result.Total.Should().Be(85m);
        order.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<OrderDiscountAppliedDomainEvent>();
        repository.Verify(r => r.Update(order), Times.Once);
        unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact] // REQ-ORD-005, REQ-ORD-008: desconto 0% remove desconto, levanta evento e persiste
    public async Task Handle_ZeroPercent_RemovesDiscountUpdatesAndSaves()
    {
        var order = Order.Create(Guid.NewGuid(), [new OrderItem("SKU-1", 2, 100m)]);
        order.ApplyDiscount(20m);
        order.ClearDomainEvents();

        var repository = new Mock<IOrderRepository>();
        repository.Setup(r => r.GetByIdAsync(order.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new ApplyOrderDiscountHandler(repository.Object, unitOfWork.Object);

        var result = await handler.Handle(
            new ApplyOrderDiscountCommand(order.Id, 0m),
            TestContext.Current.CancellationToken);

        result.Should().NotBeNull();
        result!.DiscountPercentage.Should().Be(0m);
        result.Total.Should().Be(200m);
        var evt = order.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<OrderDiscountAppliedDomainEvent>().Subject;
        evt.DiscountPercentage.Should().Be(0m);
        evt.Total.Should().Be(200m);
        repository.Verify(r => r.Update(order), Times.Once);
        unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact] // REQ-ORD-005: pedido inexistente retorna null (endpoint responde 404)
    public async Task Handle_NotFound_ReturnsNullWithoutUpdatingOrSaving()
    {
        var repository = new Mock<IOrderRepository>();
        repository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Order?)null);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new ApplyOrderDiscountHandler(repository.Object, unitOfWork.Object);

        var result = await handler.Handle(
            new ApplyOrderDiscountCommand(Guid.NewGuid(), 10m),
            TestContext.Current.CancellationToken);

        result.Should().BeNull();
        repository.Verify(r => r.Update(It.IsAny<Order>()), Times.Never);
        unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory] // REQ-ORD-006: percentuais fora de [0, 30] ou com mais de 2 casas decimais falham na validação
    [InlineData(-1)]
    [InlineData(-0.01)]
    [InlineData(30.01)]
    [InlineData(10.123)]
    public void Validator_InvalidDiscountPercentage_Fails(decimal discountPercentage)
    {
        var validator = new ApplyOrderDiscountValidator();

        var result = validator.Validate(new ApplyOrderDiscountCommand(Guid.NewGuid(), discountPercentage));

        result.IsValid.Should().BeFalse();
    }

    [Fact] // REQ-ORD-006: Id vazio falha na validação
    public void Validator_EmptyId_Fails()
    {
        var validator = new ApplyOrderDiscountValidator();

        var result = validator.Validate(new ApplyOrderDiscountCommand(Guid.Empty, 10m));

        result.IsValid.Should().BeFalse();
    }

    [Theory] // REQ-ORD-005: percentuais válidos (limites e até 2 casas decimais) passam na validação
    [InlineData(0)]
    [InlineData(15.25)]
    [InlineData(30)]
    public void Validator_ValidCommand_Succeeds(decimal discountPercentage)
    {
        var validator = new ApplyOrderDiscountValidator();

        var result = validator.Validate(new ApplyOrderDiscountCommand(Guid.NewGuid(), discountPercentage));

        result.IsValid.Should().BeTrue();
    }
}

