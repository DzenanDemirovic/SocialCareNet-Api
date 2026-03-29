using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contract
{
    public class ConfirmEmailDto
    {
        public string Email { get; set; }
        public string EmailConfirmationToken { get; set; }
    }
}
