using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace SpecDrivenTemplate.Application;

public static partial class DependencyInjection
{
    private static IServiceCollection AddValidators(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        return services;
    }
}
