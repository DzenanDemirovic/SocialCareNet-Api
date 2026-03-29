using Domain.Repositories;

namespace Persistence.Repositories
{
    public class RepositoryManager(DataContext dbContext) : IRepositoryManager
    {
       
        private readonly Lazy<IAccountRepository> _lazyAccountRepository = new(() => new AccountRepository(dbContext));
        private readonly Lazy<IOrganisationRepository> _lazyOrganisationRepository = new(() => new OrganisationRepository(dbContext));
        private readonly Lazy<IUnitOfWork> _lazyUnitOfWork = new(() => new UnitOfWork(dbContext));
        private readonly Lazy<ISocialCarePostRepository> _lazySocialCarePostRepository = new(() => new SocialCarePostRepository(dbContext));
        private readonly Lazy<IApplicationRepository> _lazyApplicationRepository = new(() => new ApplicationRepository(dbContext));


        public IAccountRepository AccountRepository => _lazyAccountRepository.Value;
        public IOrganisationRepository OrganisationRepository => _lazyOrganisationRepository.Value;
        public IUnitOfWork UnitOfWork => _lazyUnitOfWork.Value;
        public ISocialCarePostRepository SocialCarePostRepository => _lazySocialCarePostRepository.Value;
        public IApplicationRepository ApplicationRepository => _lazyApplicationRepository.Value;

       
    }
}
