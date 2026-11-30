namespace FabricPlatform.API.IAM.Domain.Model.Aggregates;

public class User
{
    public int Id { get; private set; }
    public string Username { get; private set; }
    public string PasswordHash { get; private set; }
    public string Role { get; private set; }

    private User()
    {
        Username = string.Empty;
        PasswordHash = string.Empty;
        Role = "Operator";
    }

    public User(string username, string passwordHash, string role = "Operator")
    {
        Username = username;
        PasswordHash = passwordHash;
        Role = string.IsNullOrWhiteSpace(role) ? "Operator" : role;
    }

    public void UpdateUsername(string username) => Username = username;
    public void UpdatePasswordHash(string passwordHash) => PasswordHash = passwordHash;
    public void UpdateRole(string role) => Role = role;
}