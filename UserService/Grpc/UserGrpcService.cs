using Grpc.Core;
using UserService.Grpc;
using UserService.Models.Entity;
using UserService.Repositories;

public class UserGrpcService : UserGrpc.UserGrpcBase
{
    private readonly UserRepository _repo;

    public UserGrpcService(UserRepository repo)
    {
        _repo = repo;
    }

    public override async Task<CreateUserResponse> CheckAndCreateUser(
        CreateUserRequest request,
        ServerCallContext context
    )
    {
        var existed = await _repo.GetByPhoneAsync(request.Phone);
        if (existed != null)
        {
            return new CreateUserResponse { Success = false, Error = "PHONE_EXISTS" };
        }

        var user = new User
        {
            name = request.Name,
            email = request.Phone, // Temporary: set email = phone until user completes profile
            phone = request.Phone,
            password_hash = request.PasswordHash,
        };

        var userId = await _repo.CreateAsync(user);

        return new CreateUserResponse { Success = true, UserId = userId.ToString() };
    }
}
