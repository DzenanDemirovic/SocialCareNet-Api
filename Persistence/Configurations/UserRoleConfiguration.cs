using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
    public class UserRoleConfiguration : IEntityTypeConfiguration<AccountIdentityUserRole>
    {
        public void Configure(EntityTypeBuilder<AccountIdentityUserRole> builder)
        {
            builder.HasData(
                new AccountIdentityUserRole
                {
                    RoleId = "b243fd46-5d36-4950-a8aa-b29311c94050", //admin
                    UserId = "5707077f-42c3-443b-9e10-35d47891bfee" //admin@gmail.com
                },

                new AccountIdentityUserRole
                {
                    RoleId = "7a21b54c-6405-4d74-b837-ab0ea5938a27", //superadmin
                    UserId = "44422613-d4a0-41ed-afb1-f56160db4e64" //superadmin@gmail.com
                },

                //new AccountIdentityUserRole
                //{
                //    RoleId = "a11e2479-2c70-4614-90de-dd41e5a29012", //organisation
                //    UserId = "69fbc193-9237-48a1-b68a-3ae19b1a88b0" //organisation@gmail.com
                //},

                new AccountIdentityUserRole
                {
                    RoleId = "ce5bd5b6-fbdf-4da1-8a81-21e4fb83b583", //parent
                    UserId = "b66780de-9f6d-479c-8153-0c84081e1cae" // parent@gmail.com
                },
                 new AccountIdentityUserRole
                 {
                     RoleId = "f71446e0-da6f-45b1-81cf-716f45fc83b5", //specialist
                     UserId = "9d4ddc83-63b4-4b5f-9a5b-fbf450855e89" // specialist@gmail.com
                 }
            );
        }
    }
}
