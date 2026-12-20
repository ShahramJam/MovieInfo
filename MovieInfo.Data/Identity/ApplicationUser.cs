using Microsoft.AspNetCore.Identity;

namespace MovieInfo.Data.Identity;

public sealed class ApplicationUser : IdentityUser
{
    public string? DisplayName { get; set; }
}
