namespace SpecDrivenTemplate.Api.Endpoints;

/// <summary>Endpoints de Orders. Um arquivo parcial por endpoint.</summary>
public static partial class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        var orders = app.MapGroup("/orders").WithTags("Orders");

        orders.MapCreateOrder();
        orders.MapGetOrderById();
        orders.MapListOrders();
        orders.MapCancelOrder();
        orders.MapApplyOrderDiscount();

        return app;
    }
}
