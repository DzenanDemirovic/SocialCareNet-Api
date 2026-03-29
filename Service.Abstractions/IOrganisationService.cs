using Contract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Abstractions
{
    public interface IOrganisationService
    {
        Task<IEnumerable<OrganisationDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<OrganisationDto> GetByIdOrganisation(Guid organisationId, CancellationToken cancellationToken = default);
        Task<GeneralResponseDto> CreateOrganisationAsync(OrganisationForCreateOrUpdateDto organisation, CancellationToken cancellationToken = default);
        Task<GeneralResponseDto> UpdateOrganisationAsync(Guid organisationId, OrganisationForCreateOrUpdateDto organisation, CancellationToken cancellationToken = default);
        Task<GeneralResponseDto> DeleteOrganisationAsync(Guid organisationId, CancellationToken cancellationToken = default);
    }
}
