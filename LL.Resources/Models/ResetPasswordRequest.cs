namespace LL.Resources.Models;

public class ResetPasswordRequest
{
    public int Id { get; set; }
    
    public int UserId { get; set; }
    public virtual User? User { get; set; }
    
    public string IP { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }     
}
