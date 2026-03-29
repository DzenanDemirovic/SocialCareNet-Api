using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Abstractions
{
    public interface IServiceManager
    {
        IAccountService AccountService { get; }
        IOrganisationService OrganisationService { get; }
        ISocialCarePostService SocialCarePostService { get; }
        IApplicationService ApplicationService { get; } 
    }
}
