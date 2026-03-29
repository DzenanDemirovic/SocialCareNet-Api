using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contract
{
    public class AccountReviewDto
    {
        public AccountDto Reviewer { get; set; }
        public AccountDto Reviewed { get; set; }
        public int Mark {  get; set; }
        public string Note { get; set; }
    }
}
