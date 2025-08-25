using System.Reflection;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Swashbuckle.AspNetCore.SwaggerGen;
using UserClaims.Application;
using UserClaims.Domain.DTOs;
using UserClaims.Infrastructure;
using UserClaims.Infrastructure.Persistance;

namespace UserClaims.API
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            
            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
                });
            builder.Services.AddEndpointsApiExplorer();
            
            builder.Configuration
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddEnvironmentVariables();
            
            builder.Services.AddInfrastructure(builder.Configuration);
            builder.Services.AddApplication();
            
            builder.Services.AddIdentityCore<IdentityUser>()
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddApiEndpoints();  

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = builder.Configuration["Jwt:Issuer"],
                        ValidAudience = builder.Configuration["Jwt:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
                    };
                });

            builder.Services.AddAuthorization();
            
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll",
                    policy => policy.AllowAnyOrigin()
                        .AllowAnyHeader()
                        .AllowAnyMethod());
            });
            
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "Ustagram", Version = "v1" });
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "JWT Authorization header using the Bearer scheme",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer"
                });
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });
                c.OperationFilter<FileUploadOperationFilter>();
                
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                if (File.Exists(xmlPath))
                    c.IncludeXmlComments(xmlPath);
                
                c.OperationFilter<FileUploadOperationFilter>();
            });
            builder.Services.AddHttpContextAccessor();

            var app = builder.Build();
            
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
    
            app.UseCors("AllowAll");
            app.UseStaticFiles();
            app.UseHttpsRedirection();
            app.MapControllers();
            app.Run();
        }
    }
}


public class FileUploadOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var formParameters = context.ApiDescription.ActionDescriptor.Parameters
            .Where(param => param.ParameterType.IsAssignableFrom(typeof(IFormFile)))
            .ToList();

        if (formParameters.Any())
        {
            operation.RequestBody = new OpenApiRequestBody
            {
                Content =
                {
                    ["multipart/form-data"] = new OpenApiMediaType
                    {
                        Schema = new OpenApiSchema
                        {
                            Type = "object",
                            Properties = new Dictionary<string, OpenApiSchema>(),
                            Required = new HashSet<string>()
                        }
                    }
                }
            };

            // Add properties for your DTO
            foreach (var parameter in context.ApiDescription.ActionDescriptor.Parameters)
            {
                if (parameter.ParameterType == typeof(ProductDTO) || parameter.ParameterType == typeof(UserDTO))
                {
                    operation.RequestBody.Content["multipart/form-data"].Schema.Properties.Add("Name", new OpenApiSchema { Type = "string" });
                    operation.RequestBody.Content["multipart/form-data"].Schema.Properties.Add("Price", new OpenApiSchema { Type = "integer" });
                    operation.RequestBody.Content["multipart/form-data"].Schema.Properties.Add("Photo", new OpenApiSchema { Type = "string", Format = "binary" });
                    break;
                }
                else if (parameter.ParameterType == typeof(UserDTO))
                {
                    operation.RequestBody.Content["multipart/form-data"].Schema.Properties.Add("Fullname", new OpenApiSchema { Type = "string" });
                    operation.RequestBody.Content["multipart/form-data"].Schema.Properties.Add("Email", new OpenApiSchema { Type = "string" });
                    operation.RequestBody.Content["multipart/form-data"].Schema.Properties.Add("Password", new OpenApiSchema { Type = "string" });
                    operation.RequestBody.Content["multipart/form-data"].Schema.Properties.Add("Photo", new OpenApiSchema { Type = "string", Format = "binary" });
                    break;
                }
            }
        }
    }
}