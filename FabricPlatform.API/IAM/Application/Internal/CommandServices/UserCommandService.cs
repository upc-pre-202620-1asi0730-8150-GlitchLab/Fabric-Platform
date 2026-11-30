using FabricPlatform.API.IAM.Domain.Model.Aggregates;
using FabricPlatform.API.IAM.Domain.Model.Commands;
using FabricPlatform.API.IAM.Domain.Repositories;
using FabricPlatform.API.IAM.Domain.Services;
using FabricPlatform.API.Shared.Domain.Repositories;

namespace FabricPlatform.API.IAM.Application.Internal.CommandServices;

public class UserCommandService(
    IUserRepository userRepository,
    ITokenService tokenService,
    IHashingService hashingService,
    IUnitOfWork unitOfWork)
{
    public async Task Handle(SignUpCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.Username) || string.IsNullOrWhiteSpace(command.Password))
            throw new ArgumentException("Username and password are required.");

        if (userRepository.ExistsByUsername(command.Username))
            throw new InvalidOperationException($"Username '{command.Username}' is already taken.");

        var hashedPassword = hashingService.HashPassword(command.Password);
        var user = new User(command.Username, hashedPassword, command.Role);

        await userRepository.AddAsync(user);
        await unitOfWork.CompleteAsync();
    }

    public async Task<(User user, string token)> Handle(SignInCommand command)
    {
        var user = await userRepository.FindByUsernameAsync(command.Username);

        if (user is null || !hashingService.VerifyPassword(command.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid username or password.");

        var token = tokenService.GenerateToken(user);
        return (user, token);
    }
}