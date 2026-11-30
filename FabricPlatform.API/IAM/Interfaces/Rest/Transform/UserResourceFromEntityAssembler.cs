using FabricPlatform.API.IAM.Domain.Model.Aggregates;
using FabricPlatform.API.IAM.Interfaces.Rest.Resources;

namespace FabricPlatform.API.IAM.Interfaces.Rest.Transform;

public static class UserResourceFromEntityAssembler
{
    public static UserResource ToResourceFromEntity(User user) =>
        new(user.Id, user.Username, user.Role);
}