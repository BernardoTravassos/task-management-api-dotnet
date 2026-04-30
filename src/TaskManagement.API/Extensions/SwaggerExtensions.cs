using System.Reflection;
using Microsoft.OpenApi.Models;

namespace TaskManagement.API.Extensions;

public static class SwaggerExtensions
{
    public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Task Management API",
                Version = "v1",
                Description = """
                    A production-ready RESTful API for task management built with Clean Architecture.

                    ## Features
                    - JWT Authentication (register & login)
                    - Full task CRUD with pagination and filtering
                    - Role-based access control per user

                    ## Getting Started
                    1. Register a new account via `POST /api/v1/auth/register`
                    2. Login via `POST /api/v1/auth/login` to get your JWT token
                    3. Click **Authorize** and enter: `Bearer {your-token}`
                    4. You can now access all task endpoints
                    """,
                Contact = new OpenApiContact
                {
                    Name = "Task Management API",
                    Email = "contact@taskmanagement.dev"
                },
                License = new OpenApiLicense
                {
                    Name = "MIT",
                    Url = new Uri("https://opensource.org/licenses/MIT")
                }
            });

            // JWT Bearer authentication in Swagger
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Enter your JWT token. Example: eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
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
                    []
                }
            });

            // Include XML comments
            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
                options.IncludeXmlComments(xmlPath);

            options.EnableAnnotations();
        });

        return services;
    }

    public static WebApplication UseSwaggerDocumentation(this WebApplication app)
    {
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "Task Management API v1");
            options.RoutePrefix = "swagger";
            options.DocumentTitle = "Task Management API";
            options.DisplayRequestDuration();
        });

        return app;
    }
}
