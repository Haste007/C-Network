using MessagePack;

namespace UdpBroadcast;

[MessagePackObject(AllowPrivate = true)]
public struct Message
{
    [Key(0)]
    public string text { get; set; }

    [Key(1)]
    public MessageType MessageType { get; set; }

    [Key(2)]
    public Guid PeerId { get; set; }

}

public enum MessageType
{
    Announcement,
    Ack,
    Message
}