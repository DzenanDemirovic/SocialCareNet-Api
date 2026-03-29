namespace Contract
{
    public class AccountDto
    {
        public string? Id { get; set; }
        public string? FirstName { get; set; } = string.Empty;
        public string? LastName { get; set; } = string.Empty;
        public string? ChildsFirstName { get; set; } = string.Empty;
        public string? ChildsLastName { get; set; } = string.Empty;
        public string? Profession {  get; set; } = string.Empty;
        public string? Biography {  get; set; } = string.Empty;
        public string? Diagnosis {  get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; } = DateTime.Now;
        public string? Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; } = string.Empty;
        public string? Country { get; set; } = string.Empty;
        public string? City { get; set; } = string.Empty;
        public string? Address { get; set; } = string.Empty;
        
        public IEnumerable<string>? Roles { get; set; }
        public override string ToString() => $"{FirstName} {LastName}";
    }
}
