using FabricPlatform.API.IAM.Domain.Model.Commands;
using FabricPlatform.API.IAM.Interfaces.Rest.Resources;

namespace FabricPlatform.API.IAM.Interfaces.Rest.Transform;

public static class SignInCommandFromResourceAssembler
{
    public static SignInCommand ToCommandFromResource(SignInResource resource) =>
        new(resource.Username, resource.Password);
}