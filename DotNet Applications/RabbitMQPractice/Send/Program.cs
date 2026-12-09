using RabbitMQ.Client;
using System.Text;

var factory = new ConnectionFactory() { HostName = "localhost" };
using var connection = await factory.CreateConnectionAsync();
using var channel = await connection.CreateChannelAsync();

await channel.QueueDeclareAsync(queue: "hello",
                     durable: true,
                     exclusive: false,
                     autoDelete: false,
                     arguments: null);
while (true)
{
    Console.WriteLine("Enter a message to send (or 'exit' to quit):");
    var input = Console.ReadLine();
    if (input?.ToLower() == "exit")
    {
        break;
    }

    var body = Encoding.UTF8.GetBytes(input ?? string.Empty);

    await channel.BasicPublishAsync(exchange: "",
                         routingKey: "hello",
                         body: body);

    Console.WriteLine(" [x] Sent {0}", input);
}
