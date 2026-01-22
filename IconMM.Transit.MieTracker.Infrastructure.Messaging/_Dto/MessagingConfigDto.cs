using IconMM.Transit.MieTracker.Infrastructure.Messaging._Enums;

namespace IconMM.Transit.MieTracker.Infrastructure.Messaging._Dto;

public class MessagingConfigDto
{
    public string Receiver { get; set; } = "";
    public string Sender { get; set; } = "";

    public int[] Events { get; set; } = [];
    public MieObjectDto[] Objects { get; set; } = [];
    public string[] Uris { get; set; } = [];

    public string Host { get; set; } = string.Empty;
    public int Port { get; set; }
    public string Vhost { get; set; } = string.Empty;
    public string Exchange { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string TopicToPublish { get; set; } = string.Empty;
    public string TopicToSubscribe { get; set; } = string.Empty;
    public string ExchangeType { get; set; } = "fanout";
    public bool ExchangeDurable { get; set; } = false;
    public MessageTypeFormatEnum MessageTypeFormat { get; set; } = MessageTypeFormatEnum.String;
}