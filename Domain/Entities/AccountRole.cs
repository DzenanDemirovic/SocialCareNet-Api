using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class AccountRole:IdentityRole
    {
        public string? Type { get; set; }
        public virtual ICollection<AccountIdentityUserRole> Roles { get; } = [];

    }
}
