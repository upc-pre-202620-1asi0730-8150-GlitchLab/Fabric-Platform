using FabricPlatform.API.IAM.Domain.Model.Commands;
using FabricPlatform.API.IAM.Interfaces.Rest.Resources;

namespace FabricPlatform.API.IAM.Interfaces.Rest.Transform;

public static class SignUpCommandFromResourceAssembler
{
    public static SignUpCommand ToCommandFromResource(SignUpResource resource) =>
        new(resource.Username, resource.Password, resource.Role ?? "Operator");
}