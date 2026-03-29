using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contract
{
    public class ApplicationCreateOrUpdateDto
    {
        public Guid Id { get; set; }
        public Guid ApplierId { get; set; }
        public Guid SocialCarePostId { get; set; }
        public string? Status {  get; set; }
        
    }
}
