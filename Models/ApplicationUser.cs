using Microsoft.AspNetCore.Identity;

namespace SDAConstructionManagementSystem.Models;

public class ApplicationUser : IdentityUser
{
    public string? DisplayName { get; set; }
}
