using Microsoft.AspNetCore.Server.Kestrel.Core;
using Npgsql;
using UserService.Db;
using UserService.Repositories;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<NpgsqlDataSource>(sp =>
{
    var connStr = builder.Configuration.GetConnectionString("DefaultConnection");
    return NpgsqlDataSource.Create(connStr);
});
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(5002, o => o.Protocols = HttpProtocols.Http2);
});

// Register DapperContext and UserRepository for dependency injection
builder.Services.AddScoped<DapperContext>();
builder.Services.AddScoped<UserRepository>();

builder.Services.AddGrpc();

builder.Services.AddControllers();
var app = builder.Build();
app.MapGrpcService<UserGrpcService>();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.Urls.Add("http://localhost:5002");

app.MapControllers();
app.Run();
