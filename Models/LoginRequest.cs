namespace Lab4.Models;

/// <summary>
/// Request model for user login
/// </summary>
public class LoginRequest
{
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
