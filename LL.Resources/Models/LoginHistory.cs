namespace LL.Resources.Models;

public class LoginHistory 
{
    public int Id { get; set; }

    public string IP  { get; set; } = string.Empty;
    public int CreatedById { get; set; }
    public virtual User? CreatedBy { get; set; }
    public DateTime CreatedDate { get; set; }
}
