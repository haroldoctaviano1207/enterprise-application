using EP.BuildingBlocks.Application.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace EP.BuildingBlocks.Infrastructure.Auth
{
    public static class AuthServiceExtensions
    {
        public static IServiceCollection AddKeycloakAuth(
            this IServiceCollection services,
            Action<KeycloakSettings> configure)
        {
            var settings = new KeycloakSettings();
            configure(settings);

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.Authority = settings.Authority;
                    options.Audience = settings.Audience;
                    options.RequireHttpsMetadata = false;

                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = false,
                        ValidateAudience = true,
                        ValidAudience = settings.Audience,
                        ValidateLifetime = true,
                        RoleClaimType = "realm_access"
                    };

                    options.Events = new JwtBearerEvents
                    {
                        OnAuthenticationFailed = context =>
                        {
                            Console.WriteLine($"Auth failed: {context.Exception.Message}");
                            return Task.CompletedTask;
                        }
                    };
                });

            services.AddAuthorization(options =>
            {
                options.AddPolicy("Applicant", policy =>
                    policy.RequireAssertion(context =>
                        context.User.HasClaim(c => c.Type == "realm_access" && c.Value.Contains("Applicant")) ||
                        context.User.HasClaim(c => c.Type == "realm_access" && c.Value.Contains("Admin"))));

                options.AddPolicy("Reviewer", policy =>
                    policy.RequireAssertion(context =>
                        context.User.HasClaim(c => c.Type == "realm_access" && c.Value.Contains("Reviewer")) ||
                        context.User.HasClaim(c => c.Type == "realm_access" && c.Value.Contains("Admin"))));

                options.AddPolicy("Admin", policy =>
                    policy.RequireAssertion(context =>
                        context.User.HasClaim(c => c.Type == "realm_access" && c.Value.Contains("Admin"))));
            });

            services.AddHttpContextAccessor();
            services.AddScoped<ICurrentUser, CurrentUser>();

            return services;
        }
    }
}
