namespace Voltix.Data.Entities;

/// <summary>
/// One message a visitor sends from the Contact us page. The admin reads these
/// in the dashboard, so the shop has the message even when the mail box does not.
/// </summary>
public class ContactMessage
{
    public int ContactMessageId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
