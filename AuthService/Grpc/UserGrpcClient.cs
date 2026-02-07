using Grpc.Net.Client;
using UserService.Grpc;

public class UserGrpcClient
{
    private readonly UserGrpc.UserGrpcClient _client;

    public UserGrpcClient(IConfiguration config)
    {
        var channel = GrpcChannel.ForAddress(config["Grpc:UserService"]);

        _client = new UserGrpc.UserGrpcClient(channel);
    }

    public UserGrpc.UserGrpcClient Client => _client;
}
