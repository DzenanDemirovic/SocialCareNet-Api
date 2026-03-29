using Microsoft.AspNetCore.Identity;

namespace Domain.Entities
{
    public class Account : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? ChildsFirstName { get; set; } 
        public string? ChildsLastName { get; set; } 
        public string? Profession { get; set; }
        public string? Biography { get; set; } 
        public string? Diagnosis { get; set; } 
        public DateTime? DateOfBirth { get; set; }
        public string? Country { get; set; }
        public string? City { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber {  get; set; }   
        public string? EmailConfirmationToken { get; set; }
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime RefreshTokenExpiryTime { get; set; }
        public string? PasswordResetToken { get; set; }

        public Guid? OrganisationId { get; set; }
        public Organisation? Organisation { get; set; }

        public virtual ICollection<AccountIdentityUserRole> Roles { get; } = [];

    }
}
