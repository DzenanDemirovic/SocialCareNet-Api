using Contract;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repositories
{
    public interface ISocialCarePostRepository:IRepositoryBase<SocialCarePost>
    {
        Task<IEnumerable<SocialCarePost>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<IEnumerable<SocialCarePost>> GetSocialCarePostsByOrganisationId(Guid organisationId, CancellationToken cancellationToken = default);
        Task<SocialCarePost> GetSocialCarePostByIdAsync(Guid id, CancellationToken cancellationToken = default);

       void CreateSocialCarePost(SocialCarePost socialCarePost);
       void UpdateSocialCarePost(SocialCarePost socialCarePost);
       void DeleteSocialCarePost(SocialCarePost socialCarePost);
       Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default);

    }
}
