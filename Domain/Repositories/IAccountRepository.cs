using Domain.Entities;

namespace Domain.Repositories
{

    public interface IAccountRepository : IRepositoryBase<Account>
    {

        Task<IEnumerable<Account>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<IEnumerable<Account>> GetAllAccountsByType(string type, CancellationToken cancellationToken = default); //ne treba mi
        Task<IEnumerable<Account>> GetByRole(string role, CancellationToken cancellationToken = default);
        Task<Account> GetByIdAsync(string accountId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Account>> GetByOrganisationIdAsync(Guid organisationId, CancellationToken cancellationToken = default);
        
    }
}
