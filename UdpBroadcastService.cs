using System.Net;
using System.Net.Sockets;
using Nerdbank.MessagePack;
using UdpBroadcast;

class UdpBroadcastService
{
    public static async Task Start(string name)
    {
        int udpPort = 5001;
        var peerId = Guid.NewGuid();
        var HelloString = $"Hello from {name}";


        Message broadcastMessage = new(HelloString, MessageType.Announcement, peerId);

        var serializer = new MessagePackSerializer();
        var MessageBytes = serializer.Serialize(broadcastMessage);

        var udpListener = new UdpClient(new IPEndPoint(IPAddress.Any, udpPort));

        Console.WriteLine($"{name} - {peerId}: Listening for broadcasts on UDP port {udpPort}...");

        // Send Announcement
        var udpClient = new UdpClient();
        udpClient.EnableBroadcast = true;
        await udpClient.SendAsync(MessageBytes, MessageBytes.Length, new IPEndPoint(IPAddress.Broadcast, udpPort));
        udpClient.Dispose();

        //Listner
        while (true)
        {
            try
            {
                var result = await udpListener.ReceiveAsync();

                Message recievedMessage = serializer.Deserialize<Message>(result.Buffer);

                //Ignore broadcasts from yourself
                if (recievedMessage.PeerId == peerId) continue;

                System.Console.WriteLine($"Recieved from {result.RemoteEndPoint}: {recievedMessage.text}");

                if (recievedMessage.MessageType is MessageType.Announcement)
                {

                    Message acknowledgeMessage = new()
                    {
                        text = HelloString,
                        MessageType = MessageType.Ack,
                        PeerId = peerId
                    };

                    var ackMesBytes = serializer.Serialize(acknowledgeMessage);

                    _ = await udpListener.SendAsync(ackMesBytes, ackMesBytes.Length, new IPEndPoint(result.RemoteEndPoint.Address, udpPort));

                }

            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

