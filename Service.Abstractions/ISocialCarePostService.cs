using Contract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Abstractions
{
    public interface ISocialCarePostService
    {

        Task<IEnumerable<SocialCarePostDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<IEnumerable<SocialCarePostDto>> GetSocialCarePostsByOrganisationId(Guid organisationId, CancellationToken cancellationToken = default);
        Task<SocialCarePostDto> GetSocialCarePostByIdAsync(Guid id, CancellationToken cancellationToken = default);

        Task<GeneralResponseDto> CreateSocialCarePostAsync(SocialCarePostCreateOrUpdateDto socialCarePostCreateDto, CancellationToken cancellationToken = default);
        Task<GeneralResponseDto> UpdateSocialCarePostAsync(Guid socialCarePostId, SocialCarePostCreateOrUpdateDto socialCarePostUpdateDto, CancellationToken cancellationToken = default);
        Task<GeneralResponseDto> DeleteSocialCarePostAsync(Guid socialCarePostId, CancellationToken cancellationToken = default);
    }
}
