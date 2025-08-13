using System.Net.Sockets;
using System.Text;

var server = "127.0.0.1";
var port = 5000;

using var client = new TcpClient(server, port);
Console.WriteLine($"Connected to {server}:{port}");

var stream = client.GetStream();

// Send message
var message = "Hello from client!";
var messageBytes = Encoding.UTF8.GetBytes(message);
await stream.WriteAsync(messageBytes, 0, messageBytes.Length);
Console.WriteLine($"Sent: {message}");

// Read response
var buffer = new byte[1024];
var bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
var response = Encoding.UTF8.GetString(buffer, 0, bytesRead);
Console.WriteLine($"Received: {response}");