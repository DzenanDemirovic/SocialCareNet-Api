using Contract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Abstractions
{
    public interface IApplicationService
    {
        Task<IEnumerable<ApplicationDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<IEnumerable<ApplicationDto>> GetApplicationByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IEnumerable<ApplicationDto>> GetBySocialCarePostIdAsync(Guid socialCareId, CancellationToken cancellationToken = default);
        Task<IEnumerable<ApplicationDto>> GetApplicationByAccountIdAsync(string accountId, CancellationToken cancellationToken = default);
        Task<IEnumerable<ApplicationDto>> GetByStatusAsync(string status, CancellationToken cancellationToken = default);
        Task<ApplicationDto> UpdateApplicationStatus(Guid id, string status, CancellationToken cancellationToken = default);

        Task<GeneralResponseDto> CreateApplication(ApplicationCreateOrUpdateDto createApplicationDto, CancellationToken cancellationToken = default);
        Task<GeneralResponseDto> UpdateApplication(Guid applicationId, ApplicationCreateOrUpdateDto updateApplicationDto, CancellationToken cancellationToken = default);
        Task<GeneralResponseDto> DeleteApplication(Guid applicationId, CancellationToken cancellationToken = default);
    }
}
