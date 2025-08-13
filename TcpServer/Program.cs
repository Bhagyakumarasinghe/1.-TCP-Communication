using System.Net;
using System.Net.Sockets;
using System.Text;

var ipAddress = IPAddress.Parse("127.0.0.1");
var port = 5000;

var server = new TcpListener(ipAddress, port);
server.Start();

Console.WriteLine($"Server started on {ipAddress}:{port}");

while (true)
{
    var client = await server.AcceptTcpClientAsync();
    Console.WriteLine("Client connected");
    
    var stream = client.GetStream();
    
    // Read message from client
    var buffer = new byte[1024];
    var bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
    var message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
    Console.WriteLine($"Received: {message}");
    
    // Send response
    var response = $"Server received: {message}";
    var responseBytes = Encoding.UTF8.GetBytes(response);
    await stream.WriteAsync(responseBytes, 0, responseBytes.Length);
    
    client.Close();
    Console.WriteLine("Client disconnected");
}