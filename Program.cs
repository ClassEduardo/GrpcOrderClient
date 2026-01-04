
using Grpc.Core;
using Grpc.Net.Client;
using GrpcOrderServer;

// Cria o canal gRPC (HTTP/2)
using var channel = GrpcChannel.ForAddress("http://192.168.100.200:5242");

// Cria o client (stub)
var client = new OrderService.OrderServiceClient(channel);

Console.WriteLine("=== Chamada Unary ===");

// Chamada Unary
var orderResponse = await client.GetOrderAsync(
    new OrderRequest { OrderId = 42 });

Console.WriteLine($"OrderId: {orderResponse.OrderId}");
Console.WriteLine($"Produto: {orderResponse.ProductName}");
Console.WriteLine($"Preço: {orderResponse.Price}");

Console.WriteLine();
Console.WriteLine("=== Chamada Streaming ===");

// Chamada Server Streaming
using var streamCall = client.StreamOrders(
    new OrderStreamRequest { MaxOrders = 3 });

await foreach (var order in streamCall.ResponseStream.ReadAllAsync())
{
    Console.WriteLine(
        $"[Stream] OrderId: {order.OrderId} | Produto: {order.ProductName} | Preço: {order.Price}");
}

Console.WriteLine("Fim das chamadas gRPC.");
