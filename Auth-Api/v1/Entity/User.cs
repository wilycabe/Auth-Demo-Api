using Microsoft.AspNetCore.Identity;

namespace Auth_Api.v1.Entity
{
    public class User : IdentityUser
    {
        public string? FullName { get; set; }

        public RefreshToken? RefreshToken { get; set; }
    }
}
