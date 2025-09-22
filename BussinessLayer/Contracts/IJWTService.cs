using Shared.Enums;

namespace BussinessLayer.Contracts;

public interface IJWTService
{
    string GenerateToken(int userId, string username, UserRole role);
}