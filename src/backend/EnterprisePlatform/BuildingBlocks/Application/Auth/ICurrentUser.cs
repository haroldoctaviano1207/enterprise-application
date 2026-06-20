using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP.BuildingBlocks.Application.Auth
{
    public interface ICurrentUser
    {
        string UserId { get; }
        string Username { get; }
        string Email { get; }
        IReadOnlyList<string> Roles { get; }
        bool IsInRole(string role);
    }
}
