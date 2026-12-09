using Microsoft.AspNetCore.Identity;

namespace SpoolSandbox.Data
{
    // Add profile data for application users by adding properties to the ApplicationUser class
    public class ApplicationUser : IdentityUser
    {
        public ApplicationUser()
        {
            Spools = [];
        }

        public List<Spool> Spools { get; set; }
    }

}
