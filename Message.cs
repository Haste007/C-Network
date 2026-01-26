using PolyType;

namespace UdpBroadcast;


[GenerateShape]
public partial record struct Message(string text, MessageType MessageType, Guid PeerId);

public record Peer(Guid Id,string? Name,long Address);

public enum MessageType
{
    Announcement,
    Ack,
    Message
}