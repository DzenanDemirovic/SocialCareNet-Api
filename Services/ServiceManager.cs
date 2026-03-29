using Domain.Entities;
using Domain.Repositories;
using Microsoft.AspNetCore.Identity;
using Service.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class ServiceManager(IRepositoryManager repositoryManager,
        UserManager<Account> userManager,
        RoleManager<AccountRole> roleManager,
        ITokenService tokenService,
        IMailService mailService) : IServiceManager
    {
        private readonly Lazy<IAccountService> _lazyAccountService = new(() => new AccountService(repositoryManager, userManager, roleManager, tokenService, mailService));
        private readonly Lazy<IOrganisationService> _lazyOrganisationService = new(() => new OrganisationService(repositoryManager,userManager));
        private readonly Lazy<ISocialCarePostService> _lazySocialCarePostService = new(() => new SocialCarePostService(repositoryManager));
        private readonly Lazy<IApplicationService> _lazyApplicationService = new(() => new ApplicationService(repositoryManager));

        public IAccountService AccountService => _lazyAccountService.Value;
        public IOrganisationService OrganisationService => _lazyOrganisationService.Value;
        public ISocialCarePostService SocialCarePostService => _lazySocialCarePostService.Value;
        public IApplicationService ApplicationService => _lazyApplicationService.Value;

       
    }
}
