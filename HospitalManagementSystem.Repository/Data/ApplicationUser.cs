using Microsoft.AspNetCore.Identity;

namespace HospitalManagementSystem.Repository.Data
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty; 
    }
}