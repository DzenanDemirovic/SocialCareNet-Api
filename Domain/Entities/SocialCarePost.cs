using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class SocialCarePost
    {
        public Guid Id { get; set; }
        public Guid? OrganisationId { get; set; }
        public Organisation? Organisation { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime? DateCreated { get; set; }
        public int? Capacity { get; set; }
    }
}
