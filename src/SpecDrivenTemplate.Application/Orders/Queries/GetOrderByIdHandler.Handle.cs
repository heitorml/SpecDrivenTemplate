namespace SpecDrivenTemplate.Application.Orders;

public sealed partial class GetOrderByIdHandler
{
    public async Task<OrderDto?> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        // O cache (Redis) fica no decorator do repositório — o handler nem sabe que existe.
        var order = await _repository.GetByIdAsync(request.Id, cancellationToken);
        return order is null ? null : OrderDto.From(order);
    }
}
