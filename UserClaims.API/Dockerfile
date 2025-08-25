FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["UserClaims.API/UserClaims.API.csproj", "UserClaims.API/"]
COPY ["UserClaims.Infrastructure/UserClaims.Infrastructure.csproj", "UserClaims.Infrastructure/"]
COPY ["UserClaims.Domain/UserClaims.Domain.csproj", "UserClaims.Domain/"]
COPY ["UserClaims.Application/UserClaims.Application.csproj", "UserClaims.Application/"]
RUN dotnet restore "UserClaims.API/UserClaims.API.csproj"
COPY . .
WORKDIR "/src/UserClaims.API"
RUN dotnet build "UserClaims.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "UserClaims.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "UserClaims.API.dll"]
