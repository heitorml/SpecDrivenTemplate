namespace SpecDrivenTemplate.Infrastructure;

public sealed class MessagingOptions
{
    public const string Section = "Messaging";

    /// <summary>InMemory | RabbitMq | ServiceBus | Sqs</summary>
    public string Provider { get; set; } = "InMemory";
    public string RabbitMqHost { get; set; } = "localhost";
    public string RabbitMqVirtualHost { get; set; } = "/";
    public string RabbitMqUsername { get; set; } = "guest";
    public string RabbitMqPassword { get; set; } = "guest";
    public string? ServiceBusConnectionString { get; set; }
    public string AwsRegion { get; set; } = "us-east-1";
    public string? AwsAccessKey { get; set; }
    public string? AwsSecretKey { get; set; }

    /// <summary>LocalStack em dev: http://localhost:4566. Vazio = AWS de verdade.</summary>
    public string? SqsServiceUrl { get; set; }
}
