using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<AccountRole>
    {
        public void Configure(EntityTypeBuilder<AccountRole> builder)
        {
            builder.HasData(
               new AccountRole
               {
                   Id = "b243fd46-5d36-4950-a8aa-b29311c94050",
                   Name = "Admin",
                   NormalizedName = "ADMIN"
               },

               new AccountRole
               {
                   Id = "7a21b54c-6405-4d74-b837-ab0ea5938a27",
                   Name = "SuperAdmin",
                   NormalizedName = "SUPERADMIN"
               },

               //new AccountRole
               //{
               //    Id = "a11e2479-2c70-4614-90de-dd41e5a29012",
               //    Name = "Organisation",
               //    NormalizedName = "ORGANISATION",

               //},
               new AccountRole
               {
                   Id = "ce5bd5b6-fbdf-4da1-8a81-21e4fb83b583",
                   Name = "Parent",
                   NormalizedName = "PARENT"
               },
                new AccountRole
                {
                    Id = "f71446e0-da6f-45b1-81cf-716f45fc83b5",
                    Name = "Specialist",
                    NormalizedName = "SPECIALIST"
                }

             );
        }
    }
}
