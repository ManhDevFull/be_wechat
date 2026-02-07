FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ApiGateway/ApiGateway.csproj ApiGateway/
COPY UserService/UserService.csproj UserService/
COPY AuthService/AuthService.csproj AuthService/

RUN dotnet restore ApiGateway/ApiGateway.csproj
RUN dotnet restore UserService/UserService.csproj
RUN dotnet restore AuthService/AuthService.csproj

COPY . .
RUN dotnet publish ApiGateway/ApiGateway.csproj -c Release -o /app/gateway
RUN dotnet publish UserService/UserService.csproj -c Release -o /app/userservice
RUN dotnet publish AuthService/AuthService.csproj -c Release -o /app/authservice

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS userservice
WORKDIR /app
COPY --from=build /app/userservice ./
EXPOSE 5002
ENTRYPOINT ["dotnet", "UserService.dll"]

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS authservice
WORKDIR /app
COPY --from=build /app/authservice ./
EXPOSE 5001
ENTRYPOINT ["dotnet", "AuthService.dll"]

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS apigateway
WORKDIR /app
COPY --from=build /app/gateway ./
EXPOSE 8080
ENTRYPOINT ["dotnet", "ApiGateway.dll"]