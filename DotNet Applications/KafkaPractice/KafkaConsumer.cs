using Confluent.Kafka;

public static class KafkaConsumer
{
    public static void Consume(string topic)
    {
        var config = new ConsumerConfig
        {
            BootstrapServers = "localhost:9092",
            GroupId = "test-consumer-group",
            AutoOffsetReset = AutoOffsetReset.Earliest
        };

       using var consumer =
            new ConsumerBuilder<Ignore, string>(config).Build();
        using var cancellation = new CancellationTokenSource();

        ConsoleCancelEventHandler cancelHandler = (_, e) =>
        {
            e.Cancel = true;
            cancellation.Cancel();
        };

        Console.CancelKeyPress += cancelHandler;

        try
        {
            consumer.Subscribe(topic);
            Console.WriteLine($"Listening to '{topic}'. Press Ctrl+C to stop.");

            while (true)
            {
                var result = consumer.Consume(cancellation.Token);
                Console.WriteLine(
                    $"Received '{result.Message.Value}' at {result.TopicPartitionOffset}");
            }
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Consumer stopped.");
            consumer.Close();
        }
        finally
        {
            Console.CancelKeyPress -= cancelHandler;
        }
    }
}