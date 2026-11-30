namespace FabricPlatform.API.IAM.Interfaces.Rest.Resources;

public record SignUpResource(string Username, string Password, string? Role = "Operator");