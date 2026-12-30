namespace SpecDrivenTemplate.Application.Orders;

public sealed partial class ListOrdersHandler
{
    public async Task<IReadOnlyList<OrderDto>> Handle(ListOrdersQuery request, CancellationToken cancellationToken)
    {
        var take = Math.Clamp(request.Take, 1, 200);
        var orders = await _repository.ListAsync(Math.Max(0, request.Skip), take, cancellationToken);
        return orders.Select(OrderDto.From).ToList();
    }
}
