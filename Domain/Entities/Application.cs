using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Application
    {
        public Guid Id { get; set; }
        public string? ApplierId { get; set; }
        public Account? Applier { get; set; }
        public SocialCarePost? SocialCarePost { get; set; }
        public Guid? SocialCarePostId { get; set; }   
        public string? Status { get; set; }
        public DateTime? AppliedAt { get; set; } = DateTime.Now;
        //Kad pocinje usluga i koliko traje
        //Liste 
       //Taskovi, Reports, Komentari

    }
}
