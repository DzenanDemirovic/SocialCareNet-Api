using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repositories
{
    public interface IOrganisationRepository
    {
 
        Task<IEnumerable<Organisation>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Organisation> GetByIdAsync(Guid organisationId, CancellationToken cancellationToken = default);
        void CreateOrganisation(Organisation organisation, CancellationToken cancellationToken = default);
        void UpdateOrganisation(Organisation organisation, CancellationToken cancellationToken = default);
        void DeleteOrganisationAsync(Organisation organisation, CancellationToken cancellationToken = default);
        Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default);

    }
}
