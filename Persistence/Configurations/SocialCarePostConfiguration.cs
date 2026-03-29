using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
    public class SocialCarePostConfiguration : IEntityTypeConfiguration<SocialCarePost>
    {
        public void Configure(EntityTypeBuilder<SocialCarePost> builder)
        {
            var socialCarePost1 = new SocialCarePost
            {
                Id = new Guid("7c9f46c5-9b14-45d5-8460-62903988d1ef"),
                Title = "Test 1",
                DateCreated = DateTime.Now,
                OrganisationId = new Guid("05b39859-63da-4e2d-9d8f-102c3464fd50")
            };

            builder.HasData(
                socialCarePost1
                );
        }
    }
}
