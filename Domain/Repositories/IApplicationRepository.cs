using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repositories
{
    public interface IApplicationRepository
    {
        Task<IEnumerable<Application>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Application> GetApplicationByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IEnumerable<Application>> GetBySocialCarePostIdAsync(Guid socialCareId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Application>> GetApplicationByAccountIdAsync(string accountId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Application>> GetByStatusAsync(string status, CancellationToken cancellationToken = default);
        Task<Application> UpdateApplicationStatus(Guid id, string status, CancellationToken cancellationToken = default);

        void CreateApplication(Application application);
        void DeleteApplication(Application application);
        void UpdateApplication(Application application); 
        Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
