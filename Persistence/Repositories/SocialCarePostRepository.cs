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
    public class SocialCarePostRepository(DataContext dbContext) : RepositoryBase<SocialCarePost>(dbContext), ISocialCarePostRepository
    {

        public async Task<IEnumerable<SocialCarePost>> GetAllAsync(CancellationToken cancellationToken = default)

            => await FindAll().Include(x => x.Organisation).ToListAsync(cancellationToken);

        public async Task<IEnumerable<SocialCarePost>> GetSocialCarePostsByOrganisationId(Guid organisationId, CancellationToken cancellationToken = default)
        {
            return await FindByCondition(x => x.OrganisationId.Equals(organisationId)).Include(x=>x.Organisation).ToListAsync(cancellationToken);
        }

        public async Task<SocialCarePost> GetSocialCarePostByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var res = await FindByCondition(x => x.Id.Equals(id)).FirstOrDefaultAsync(cancellationToken);
            return res;
        }

        public void CreateSocialCarePost(SocialCarePost socialCarePost)
        {
            Create(socialCarePost);
        }

        public void UpdateSocialCarePost(SocialCarePost socialCarePost)
        {
            Update(socialCarePost);
        }
        public void DeleteSocialCarePost(SocialCarePost socialCarePost)
        {
            Delete(socialCarePost); 
        }
        public async Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var entity = await dbContext.SocialCarePosts.FindAsync(id);
            if (entity != null)
            {
                dbContext.SocialCarePosts.Remove(entity);
            }
        }
    }
}
