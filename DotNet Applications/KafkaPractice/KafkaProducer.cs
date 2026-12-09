
using Confluent.Kafka;

public static class KafkaProducer
{
    public static async Task ProduceAsync(string topic, string message)
    {
        var config = new ProducerConfig { BootstrapServers = "localhost:9092" };

        using (var producer = new ProducerBuilder<Null, string>(config).Build())
        {
            try
            {
                var result = await producer.ProduceAsync(topic, new Message<Null, string> { Value = message });
                Console.WriteLine($"Delivered '{result.Value}' to '{result.TopicPartitionOffset}'");
            }
            catch (ProduceException<Null, string> e)
            {
                Console.WriteLine($"Delivery failed: {e.Error.Reason}");
            }
        }
    }

    public static async Task RunAsync()
{
    while (true)
    {
        Console.Write("Message to send (type exit to stop): ");
        var message = Console.ReadLine();

        if (message is null ||
            message.Equals("exit", StringComparison.OrdinalIgnoreCase))
        {
            break;
        }

        if (!string.IsNullOrWhiteSpace(message))
        {
            await ProduceAsync("practice", message);
        }
    }
}
}