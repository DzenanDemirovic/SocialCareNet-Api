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
    public class ApplicationConfiguration : IEntityTypeConfiguration<Application>
    {
        public void Configure(EntityTypeBuilder<Application> builder)
        {
            var application1 = new Application
            {
                Id = new Guid("7c9f46c5-9b14-45d5-8460-62903988d1ef"),
                ApplierId = "b66780de-9f6d-479c-8153-0c84081e1cae",
                SocialCarePostId = new Guid("7c9f46c5-9b14-45d5-8460-62903988d1ef"),
                AppliedAt = DateTime.Now,
            };

            builder.HasData(
                application1
                );
        }
    }
}
