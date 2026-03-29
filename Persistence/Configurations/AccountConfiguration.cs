using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
    public class AccountConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            var admin = new Account
            {
                Id = "5707077f-42c3-443b-9e10-35d47891bfee",
                FirstName = "admin",
                LastName = "admin",
                Email = "admin@gmail.com",
                UserName = "admin@gmail.com",
                NormalizedUserName = "ADMIN@GMAIL.COM",
                NormalizedEmail = "ADMIN@GMAIL.COM",
                OrganisationId = new Guid("05b39859-63da-4e2d-9d8f-102c3464fd50")
            };

            var superAdmin = new Account
            {
                Id = "44422613-d4a0-41ed-afb1-f56160db4e64",
                FirstName = "Super Admin",
                LastName = "Super Admin",
                Email = "superadmin@gmail.com",
                UserName = "superadmin@gmail.com",
                NormalizedUserName = "SUPERADMIN@GMAIL.COM",
                NormalizedEmail = "SUPERADMIN@GMAIL.COM",
                OrganisationId = new Guid("05b39859-63da-4e2d-9d8f-102c3464fd50")
            };


            var organisationUser = new Account
            {
                Id = "69fbc193-9237-48a1-b68a-3ae19b1a88b0",
                FirstName = "organisation",
                LastName = "organisation",
                Email = "organisation@gmail.com",
                UserName = "organisation@gmail.com",
                NormalizedUserName = "ORGANISATION@GMAIL.COM",
                NormalizedEmail = "ORGANISATION@GMAIL.COM",

            };

            var specialistUser = new Account
            {
                Id = "9d4ddc83-63b4-4b5f-9a5b-fbf450855e89",
                FirstName = "specialist",
                LastName = "specialist",
                Email = "specialist@gmail.com",
                UserName = "specialist@gmail.com",
                NormalizedUserName = "SPECIALIST@GMAIL.COM",
                NormalizedEmail = "SPECIALIST@GMAIL.COM",
                OrganisationId = new Guid("05b39859-63da-4e2d-9d8f-102c3464fd50")

            };


            var parentUser = new Account
            {
                Id = "b66780de-9f6d-479c-8153-0c84081e1cae",
                FirstName = "parent",
                LastName = "parent",
                Email = "parent@gmail.com",
                UserName = "parent@gmail.com",
                NormalizedUserName = "PARENT@GMAIL.COM",
                NormalizedEmail = "PARENT@GMAIL.COM"

            };

            builder.HasData(
                admin,
                superAdmin,
                organisationUser,
                specialistUser,
                parentUser
                );
        }
    }
}
