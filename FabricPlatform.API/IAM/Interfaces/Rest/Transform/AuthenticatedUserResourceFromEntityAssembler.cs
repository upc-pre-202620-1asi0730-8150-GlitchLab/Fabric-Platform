using FabricPlatform.API.IAM.Domain.Model.Aggregates;
using FabricPlatform.API.IAM.Interfaces.Rest.Resources;

namespace FabricPlatform.API.IAM.Interfaces.Rest.Transform;

public static class AuthenticatedUserResourceFromEntityAssembler
{
    public static AuthenticatedUserResource ToResourceFromEntity(User user, string token) =>
        new(user.Id, user.Username, user.Role, token);
}