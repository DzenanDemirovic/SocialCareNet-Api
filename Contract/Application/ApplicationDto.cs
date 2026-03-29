using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contract
{
    public class ApplicationDto
    {
        public Guid Id { get; set; }
        public AccountDto? Applier { get; set; }
        public Guid ApplierId { get; set; }
        public Guid SocialCarePostId { get; set; }
        public SocialCarePostDto? SocialCarePost { get; set; }
        public string? Status { get; set; }
        public DateTime? AppliedAt { get; set; }
    }
}
