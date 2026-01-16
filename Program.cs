using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using MessagePack;
using UdpBroadcast;

int udpPort = 5001;
var peerId = Guid.NewGuid();
var HelloString = $"Hello from {peerId}";


Message broadcastMessage = new()
{
    text = HelloString,
    MessageType = MessageType.Announcement,
    PeerId = peerId
};


var MessageBytes = MessagePackSerializer.Serialize(broadcastMessage);

var udpListener = new UdpClient(new IPEndPoint(IPAddress.Any, udpPort));

Console.WriteLine($"{peerId}: Listening for broadcasts on UDP port {udpPort}...");

// Send Announcement
var udpClient = new UdpClient();
udpClient.EnableBroadcast = true;
await udpClient.SendAsync(MessageBytes,MessageBytes.Length,new IPEndPoint(IPAddress.Broadcast, udpPort));
udpClient.Dispose();

//Listner
while(true)
{
    try
    {
    var result = await udpListener.ReceiveAsync();

    Message recievedMessage = MessagePackSerializer.Deserialize<Message>(result.Buffer); 

    //Ignore broadcasts from yourself
    if(recievedMessage.PeerId == peerId) continue;

    System.Console.WriteLine($"Recieved from {result.RemoteEndPoint}: {recievedMessage.text}");

    if(recievedMessage.MessageType is MessageType.Announcement)
    {
        
        Message acknowledgeMessage = new()
        {
            text = HelloString,
            MessageType = MessageType.Ack,
            PeerId = peerId
        };

        var ackMesBytes = MessagePackSerializer.Serialize(acknowledgeMessage);

            _ = await udpListener.SendAsync(ackMesBytes, ackMesBytes.Length, new IPEndPoint(result.RemoteEndPoint.Address, udpPort));
    
    }

    }
    catch(Exception ex)
    {
        System.Console.WriteLine($"Error: {ex.Message}");
    }
}


