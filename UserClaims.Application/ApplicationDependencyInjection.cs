using Microsoft.Extensions.DependencyInjection;
using UserClaims.Application.Abstraction;
using UserClaims.Application.Services;

namespace UserClaims.Application;

public static class ApplicationDependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection service)
    {
        service.AddScoped<IUserService, UserService>();
        service.AddScoped<IProductService, ProductService>();
        service.AddSingleton<JwtService>();

        return service;
    }
}