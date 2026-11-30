using FabricPlatform.API.IAM.Domain.Model.Aggregates;
using FabricPlatform.API.IAM.Domain.Repositories;
using FabricPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using FabricPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;

namespace FabricPlatform.API.IAM.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class UserRepository(AppDbContext context)
    : BaseRepository<User>(context), IUserRepository
{
    public async Task<User?> FindByUsernameAsync(string username) =>
        await Context.Set<User>().FirstOrDefaultAsync(u => u.Username == username);

    public bool ExistsByUsername(string username) =>
        Context.Set<User>().Any(u => u.Username == username);
}