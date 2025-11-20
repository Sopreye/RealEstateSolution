using Microsoft.AspNetCore.Identity;

namespace RealEstate.Domain.Entities
{
    public class ApplicationUser : IdentityUser
    {
        // Extra fields (optional)
        public string FullName { get; set; } = string.Empty;
    }
}
