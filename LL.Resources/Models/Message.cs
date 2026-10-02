namespace LL.Resources.Models;

public class Message
{
    public int Id { get; set; }
    
    public int? RecipientId { get; set; }
    public virtual User? Recipient { get; set; }
    
    public string RecipientAddress { get; set; } = string.Empty;
    
    public string Subject { get; set; } = string.Empty;
    public int StatusId { get; set; }
    public MessageStatus? Status { get; set; }
    
    public int MessageContentId { get; set; }
    public virtual MessageContent? MessageContent { get; set; }
    
    public DateTime? DateSend { get; set; }
}
