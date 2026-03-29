using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contract
{
    public class AccountRolesDto
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public string? RoleId { get; set; }

        public override string ToString() => Name!;
    }
}
