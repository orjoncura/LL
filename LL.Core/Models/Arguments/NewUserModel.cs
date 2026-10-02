namespace LL.Core.Models.Arguments;

public class NewUserModel
{
    public string Email { get; set; } = string.Empty;
    public string ConfirmEmail { get; set; } = string.Empty;
}
