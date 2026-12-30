using MediatR;

namespace SpecDrivenTemplate.Application.Orders;

public sealed record CancelOrderCommand(Guid Id) : IRequest<bool>;
