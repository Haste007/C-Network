using System.Net;
using System.Net.Sockets;
using System.Text;

public class TcpConn
{
    public async Task CreateServer()
    {
        int port = 5000;
        var listener = new TcpListener(IPAddress.Any, port);
        listener.Start();

        string localIp = Dns
        .GetHostEntry(Dns.GetHostName())
        .AddressList
        .First(x => x.AddressFamily == AddressFamily.InterNetwork)
        .ToString();
        Console.WriteLine($"Server listening on port {localIp}:{port}...");

        while(true)
        {  
        System.Console.WriteLine("Listening");
        TcpClient client = await listener.AcceptTcpClientAsync();

        Console.WriteLine("Client connected");
        using NetworkStream stream = client.GetStream();
        var cts = new CancellationTokenSource();
        var receiveTask = ReceiveMessages(stream,cts.Token);
        var sendTask = SendMessages(stream, cts.Token);
        await Task.WhenAny(receiveTask, sendTask);
        cts.Cancel();
        Console.WriteLine("Client disconnected, ready for next.");
        }
    }
    public async Task CreateClient(string serverIp)
    {
        int port = 5000;
        using var client = new TcpClient();
        await client.ConnectAsync(serverIp, port);

        Console.WriteLine("Connected to server");

        using var stream = client.GetStream();
        var cts = new CancellationTokenSource();

        var receiveTask = ReceiveMessages(stream, cts.Token);
        var sendTask = SendMessages(stream, cts.Token);

        await Task.WhenAny(receiveTask, sendTask);
        cts.Cancel();
    }
    static async Task ReceiveMessages(NetworkStream stream, CancellationToken cancellationToken)
    {
        var buffer = new byte[1024];
        try
        {
            
        while (!cancellationToken.IsCancellationRequested)
        {
            int bytesRead = await stream.ReadAsync(buffer);
            if (bytesRead == 0)
                {
                break;
                }
            string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
            Console.WriteLine($"\n{message}");
        }
        }
        catch (IOException)
        {
            System.Console.WriteLine("Client Lost");
        }
    }
    static async Task SendMessages(NetworkStream stream, CancellationToken cancellationToken)
    {
        try
        {
            
        while (!cancellationToken.IsCancellationRequested)
        {
            string? message = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(message)) break;

            byte[] data = Encoding.UTF8.GetBytes(message);
            await stream.WriteAsync(data);
        }
        }catch(Exception)
        {
            System.Console.WriteLine("Client Disconnected");
        }
    }
}