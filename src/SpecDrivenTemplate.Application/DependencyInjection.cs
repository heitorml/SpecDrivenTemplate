using Microsoft.Extensions.DependencyInjection;

namespace SpecDrivenTemplate.Application;

/// <summary>Registro da Application, segregado por responsabilidade nos arquivos parciais.</summary>
public static partial class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatRWithBehaviors();
        services.AddValidators();
        return services;
    }
}
