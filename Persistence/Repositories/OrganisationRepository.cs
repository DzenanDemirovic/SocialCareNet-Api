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
    public class OrganisationRepository(DataContext dbContext) : RepositoryBase<Organisation>(dbContext), IOrganisationRepository
    {
 
        public async Task<IEnumerable<Organisation>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await FindAll().ToListAsync();
        }

        public async Task<Organisation> GetByIdAsync(Guid organisationId, CancellationToken cancellationToken = default)
        {
            var res = await FindByCondition(x => x.Id.Equals(organisationId)).Include(c => c.Accounts).ThenInclude(x => x.Roles).ThenInclude(c => c.Role).FirstOrDefaultAsync();
            return res!;
        }

        public void CreateOrganisation(Organisation organisation, CancellationToken cancellationToken = default)
        {
            Create(organisation);
        }

        public void UpdateOrganisation(Organisation organisation, CancellationToken cancellationToken = default)
        {
            Update(organisation);
        }

        public void DeleteOrganisationAsync(Organisation organisation, CancellationToken cancellationToken = default)
        {
            Delete(organisation);
        }
        public async Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var entity = await dbContext.Organisations.FindAsync(id);
            if (entity != null)
            {
                dbContext.Organisations.Remove(entity);
            }
        }

    }
}
