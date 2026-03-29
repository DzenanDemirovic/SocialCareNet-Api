using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contract
{
    public class RegistrationDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? ChildsFirstName { get; set; } 
        public string? ChildsLastName { get; set; }
        public string? Country { get; set; }    
        public string? City { get; set; }
        public string? Address { get; set; } 
        public string? Diagnosis { get; set; }   
        public string? Email { get; set; }
        public Guid? OrganisationId { get; set; }   

        [Required(ErrorMessage = "Required field")]
        [RegularExpression(@"(?=.*\d)(?=.*[a-z])(?=.*[A-Z]).*",
            ErrorMessage =
                "The password must be at least 7 characters long and must contain at least one uppercase letter and one number!")]
        [StringLength(16, MinimumLength = 7, ErrorMessage = "At least 7 characters")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "Required field")]
        [Compare(nameof(Password), ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; } = null!;
        public DateTime? DateOfBirth { get; set; }
        public string? PhoneNumber { get; set; } = null!;
        public string? Role { get; set; }
        

    }
}
