using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contract
{
    public class AccountCreationDto
    {
        public string? Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? ChildsFirstName { get; set; }
        public string? ChildsLastName { get; set; }
        public string? Profession { get; set; }
        public string? Biography { get; set; }
        public string? Diagnosis { get; set; } 
        public DateTime? DateOfBirth { get; set; } = DateTime.Now;
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Country { get; set; }
        public string? City { get; set; }
        public string? Address { get; set; }
        public Guid? OrganisationId { get; set; }
        public string? Role { get; set; }
        public IEnumerable<string>? Roles { get; set; }
    }
}
