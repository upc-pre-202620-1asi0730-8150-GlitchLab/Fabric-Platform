using FabricPlatform.API.IAM.Domain.Model.Aggregates;
using FabricPlatform.API.IAM.Domain.Model.Queries;
using FabricPlatform.API.IAM.Domain.Repositories;

namespace FabricPlatform.API.IAM.Application.Internal.QueryServices;

public class UserQueryService(IUserRepository userRepository)
{
    public async Task<IEnumerable<User>> Handle(GetAllUsersQuery query) =>
        await userRepository.ListAsync();

    public async Task<User?> Handle(GetUserByIdQuery query) =>
        await userRepository.FindByIdAsync(query.Id);
}