using System;

if (args.Length > 0 &&
    args[0].Equals("consumer", StringComparison.OrdinalIgnoreCase))
{
    KafkaConsumer.Consume("practice");
}
else
{
    //await KafkaProducer.ProduceAsync("practice", "Hello from C#");
    await KafkaProducer.RunAsync();
}