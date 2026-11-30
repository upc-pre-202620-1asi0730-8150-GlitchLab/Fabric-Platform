using FabricPlatform.API.IAM.Domain.Services;
using BCryptNet = BCrypt.Net.BCrypt;

namespace FabricPlatform.API.IAM.Application.Internal.OutboundServices;

public class HashingService : IHashingService
{
    public string HashPassword(string password) => BCryptNet.HashPassword(password);

    public bool VerifyPassword(string password, string passwordHash) =>
        BCryptNet.Verify(password, passwordHash);
}