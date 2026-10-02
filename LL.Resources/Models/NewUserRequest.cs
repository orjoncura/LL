namespace LL.Resources.Models;

public class NewUserRequest
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string IP { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    
    public int CreatedById { get; set; }
    public virtual User? CreatedBy { get; set; }
    public DateTime CreatedDate { get; set; }  
}
