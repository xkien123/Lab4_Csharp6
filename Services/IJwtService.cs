using Lab4.Models;

namespace Lab4.Services;

public interface IJwtService
{
    string GenerateToken(UserInfo user);
}
