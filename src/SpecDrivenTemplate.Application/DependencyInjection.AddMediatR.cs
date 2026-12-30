using System.Reflection;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using SpecDrivenTemplate.Application.Common;

namespace SpecDrivenTemplate.Application;

public static partial class DependencyInjection
{
    private static IServiceCollection AddMediatRWithBehaviors(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        });
        return services;
    }
}
