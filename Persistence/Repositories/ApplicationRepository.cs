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
    public class ApplicationRepository(DataContext dbContext) : RepositoryBase<Application>(dbContext), IApplicationRepository
    {

        public Task<IEnumerable<Application>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Application>> GetApplicationByAccountIdAsync(string accountId, CancellationToken cancellationToken = default)
        {
            return await FindByCondition(x => x.ApplierId.Equals(accountId)).Include(x=> x.Applier).Include(x=>x.SocialCarePost).ThenInclude(x=>x.Organisation).ToListAsync(cancellationToken);
        }

        //proveri jel tacno 
        public async Task<Application> GetApplicationByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var res = await FindByCondition(x => x.Id.Equals(id)).FirstOrDefaultAsync(cancellationToken);
            return res;
        }

        public async Task<IEnumerable<Application>> GetBySocialCarePostIdAsync(Guid socialCareId, CancellationToken cancellationToken = default)
        {
            return await FindByCondition(x => x.SocialCarePostId.Equals(socialCareId)).Include(x => x.Applier).ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Application>> GetByStatusAsync(string status, CancellationToken cancellationToken = default)
        {
            return await FindByCondition(x => x.Status.Equals(status)).ToListAsync(cancellationToken);
        }

        public void CreateApplication(Application application)
        {
          
            Create(application);
        }

        public void UpdateApplication(Application application)
        {
            Update(application);
        }

        public void DeleteApplication(Application application)
        {
            Delete(application);    
        }

        public async Task<Application> UpdateApplicationStatus(Guid id, string status, CancellationToken cancellationToken = default)
        {
            var application = await FindByCondition(x => x.Id.Equals(id)).FirstOrDefaultAsync(cancellationToken);

            if (application == null)
                throw new Exception("Application not found");

            application.Status = status;

            return application;
        }
        public async Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var entity = await dbContext.Applications.FindAsync(id);
            if (entity != null)
            {
                dbContext.Applications.Remove(entity);
            }
        }
    }
}
