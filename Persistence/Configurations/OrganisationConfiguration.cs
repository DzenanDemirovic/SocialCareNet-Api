using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Persistence.Configurations
{
    public class OrganisationConfiguration:IEntityTypeConfiguration<Organisation>
    {
        public void Configure(EntityTypeBuilder<Organisation> builder)
        {

            builder.HasData(
            new Organisation
            {
                Id = new Guid("05b39859-63da-4e2d-9d8f-102c3464fd50"),
                Name = "Udruzenje za socijalne usluge"
            });
        }
    }
}
