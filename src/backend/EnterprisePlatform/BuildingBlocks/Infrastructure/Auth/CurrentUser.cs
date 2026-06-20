using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using EP.BuildingBlocks.Application.Auth;

namespace EP.BuildingBlocks.Infrastructure.Auth
{
    public sealed class CurrentUser : ICurrentUser
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUser(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

        public string UserId => User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? User?.FindFirst("sub")?.Value
            ?? "anonymous";

        public string Username => User?.FindFirst("preferred_username")?.Value
            ?? User?.FindFirst(ClaimTypes.Name)?.Value
            ?? "anonymous";

        public string Email => User?.FindFirst(ClaimTypes.Email)?.Value
            ?? User?.FindFirst("email")?.Value
            ?? "";

        public IReadOnlyList<string> Roles
        {
            get
            {
                var realmAccess = User?.FindFirst("realm_access")?.Value;
                if (realmAccess is null) return [];

                try
                {
                    var parsed = JsonSerializer.Deserialize<JsonElement>(realmAccess);
                    if (parsed.TryGetProperty("roles", out var roles))
                    {
                        return roles.EnumerateArray()
                            .Select(r => r.GetString()!)
                            .Where(r => r is not null)
                            .ToList();
                    }
                }
                catch { }

                return [];
            }
        }

        public bool IsInRole(string role) => Roles.Contains(role);
    }
}
