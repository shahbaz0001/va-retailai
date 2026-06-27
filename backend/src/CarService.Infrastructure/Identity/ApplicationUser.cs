using Microsoft.AspNetCore.Identity;

namespace CarService.Infrastructure.Identity;

public class ApplicationUser : IdentityUser<Guid>
{
    public string? DisplayName { get; set; }
}

