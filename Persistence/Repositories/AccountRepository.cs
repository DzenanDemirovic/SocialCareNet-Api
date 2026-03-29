using Domain.Entities;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Repositories
{
    internal class AccountRepository(DataContext dbContext) : RepositoryBase<Account>(dbContext), IAccountRepository
    {
        public Task<IEnumerable<Account>> GetAllAccountsByType(string type, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Account>> GetAllAsync(CancellationToken cancellationToken = default) =>
         await FindAll().ToListAsync(cancellationToken: cancellationToken);

        public async Task<Account> GetByIdAsync(string accountId, CancellationToken cancellationToken = default) =>
          await FindByCondition(x => x.Id == accountId)
                .Include(r => r.Roles)
                    .ThenInclude(x => x.Role)
                .FirstOrDefaultAsync(cancellationToken: cancellationToken);

        public async Task<IEnumerable<Account>> GetByOrganisationIdAsync(Guid organisationId, CancellationToken cancellationToken = default)
        {
            return await FindByCondition(x => x.OrganisationId == organisationId).ToListAsync();
        }

        public async Task<IEnumerable<Account>> GetByRole(string role, CancellationToken cancellationToken = default)
        {
           return await FindByCondition(x => x.Roles.Any(r => r.Role.Name.Equals(role)))
                .Include(role => role.Roles)
                .ThenInclude(r => r.Role)
                .AsSplitQuery()
                .ToListAsync(cancellationToken: cancellationToken);
        }
    }
}
