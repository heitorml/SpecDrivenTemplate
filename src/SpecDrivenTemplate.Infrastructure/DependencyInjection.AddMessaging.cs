using Amazon.SQS;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SpecDrivenTemplate.Application.Abstractions;
using SpecDrivenTemplate.Infrastructure.Messaging;

namespace SpecDrivenTemplate.Infrastructure;

public static partial class DependencyInjection
{
    private static IServiceCollection AddMessaging(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<MessagingOptions>(configuration.GetSection(MessagingOptions.Section));
        var messaging = configuration.GetSection(MessagingOptions.Section).Get<MessagingOptions>()
            ?? new MessagingOptions();

        services.AddMassTransit(bus =>
        {
            bus.AddConsumer<OrderCreatedConsumer>();

            switch (messaging.Provider.Trim().ToLowerInvariant())
            {
                case "rabbitmq":
                    bus.UsingRabbitMq((context, cfg) =>
                    {
                        cfg.Host(messaging.RabbitMqHost, messaging.RabbitMqVirtualHost, host =>
                        {
                            host.Username(messaging.RabbitMqUsername);
                            host.Password(messaging.RabbitMqPassword);
                        });
                        cfg.ConfigureEndpoints(context);
                    });
                    break;

                case "servicebus":
                    bus.UsingAzureServiceBus((context, cfg) =>
                    {
                        cfg.Host(messaging.ServiceBusConnectionString
                            ?? throw new InvalidOperationException(
                                "Messaging:ServiceBusConnectionString é obrigatória para o provider ServiceBus."));
                        cfg.ConfigureEndpoints(context);
                    });
                    break;

                case "sqs":
                    bus.UsingAmazonSqs((context, cfg) =>
                    {
                        cfg.Host(messaging.AwsRegion, host =>
                        {
                            if (!string.IsNullOrWhiteSpace(messaging.AwsAccessKey))
                                host.AccessKey(messaging.AwsAccessKey);
                            if (!string.IsNullOrWhiteSpace(messaging.AwsSecretKey))
                                host.SecretKey(messaging.AwsSecretKey);
                            if (!string.IsNullOrWhiteSpace(messaging.SqsServiceUrl))
                                host.Config(new AmazonSQSConfig { ServiceURL = messaging.SqsServiceUrl });
                        });
                        cfg.ConfigureEndpoints(context);
                    });
                    break;

                default: // InMemory: sobe sem broker nenhum (dev/teste)
                    bus.UsingInMemory((context, cfg) => cfg.ConfigureEndpoints(context));
                    break;
            }
        });

        services.AddScoped<IMessageBroker, MassTransitMessageBroker>();
        services.AddHostedService<OutboxDispatcher>();
        return services;
    }
}
