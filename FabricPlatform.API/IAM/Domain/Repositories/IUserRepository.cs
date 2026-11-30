using FabricPlatform.API.IAM.Domain.Model.Aggregates;
using FabricPlatform.API.Shared.Domain.Repositories;

namespace FabricPlatform.API.IAM.Domain.Repositories;

public interface IUserRepository : IBaseRepository<User>
{
    Task<User?> FindByUsernameAsync(string username);
    bool ExistsByUsername(string username);
}