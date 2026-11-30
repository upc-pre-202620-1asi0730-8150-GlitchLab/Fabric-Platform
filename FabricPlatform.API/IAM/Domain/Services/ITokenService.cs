using FabricPlatform.API.IAM.Domain.Model.Aggregates;

namespace FabricPlatform.API.IAM.Domain.Services;

public interface ITokenService
{
    string GenerateToken(User user);
    Task<int?> ValidateToken(string token);
}