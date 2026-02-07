using Npgsql;
using UserService.Grpc;

AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddGrpcClient<UserGrpc.UserGrpcClient>(o =>
{
    var userServiceUrl = builder.Configuration["Grpc:UserService"] ?? "http://localhost:5002";
    o.Address = new Uri(userServiceUrl);
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<NpgsqlDataSource>(sp =>
{
    var connStr = builder.Configuration.GetConnectionString("DefaultConnection");
    return NpgsqlDataSource.Create(connStr);
});
builder.Services.AddGrpc();
builder.Services.AddControllers();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.Urls.Add("http://localhost:5001");

app.MapControllers();
app.Run();
