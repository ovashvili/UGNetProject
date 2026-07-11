namespace OrdersApi.Messaging;

public interface IMessagePublisher
{
    Task PublishAsync(string queueName, string message);
}
