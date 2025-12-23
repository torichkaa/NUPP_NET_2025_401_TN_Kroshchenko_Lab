using Microsoft.AspNetCore.Identity;

namespace Cinema.Infrastructure.Models;

public class AppUser : IdentityUser
{
    // Додаткові властивості, якщо потрібні
    public string FullName { get; set; } = string.Empty;
}
