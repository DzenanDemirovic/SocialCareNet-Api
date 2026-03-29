using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class AccountIdentityUserRole:IdentityUserRole<string>
    {
        public virtual Account User { get; set; }
        public virtual AccountRole Role { get; set; }

        public override string ToString()
        {
            return Role?.Name;
        }
    }
}
