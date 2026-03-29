using Contract;
using Domain.Entities;
using Domain.Repositories;
using Mapster;
using Service.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class SocialCarePostService(IRepositoryManager _repositoryManager) : ISocialCarePostService
    {


        public async Task<IEnumerable<SocialCarePostDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var res = await _repositoryManager.SocialCarePostRepository.GetAllAsync(cancellationToken);
            return res.Adapt<IEnumerable<SocialCarePostDto>>();
        }

        public async Task<IEnumerable<SocialCarePostDto>> GetSocialCarePostsByOrganisationId(Guid organisationId, CancellationToken cancellationToken = default)
        {
            var res = await _repositoryManager.SocialCarePostRepository.GetSocialCarePostsByOrganisationId(organisationId, cancellationToken);
            return res.Adapt<IEnumerable<SocialCarePostDto>>();
        }

        public async Task<SocialCarePostDto> GetSocialCarePostByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var jobPost = await _repositoryManager.SocialCarePostRepository.GetSocialCarePostByIdAsync(id, cancellationToken);
            return jobPost.Adapt<SocialCarePostDto>();
        }


        public async Task<GeneralResponseDto> CreateSocialCarePostAsync(SocialCarePostCreateOrUpdateDto socialCarePostCreateDto, CancellationToken cancellationToken = default)
        {
            try
            {
                socialCarePostCreateDto.DateCreated = DateTime.Now;
                var socialCarePost = socialCarePostCreateDto.Adapt<SocialCarePost>();
                socialCarePost.Id = new Guid();
                _repositoryManager.SocialCarePostRepository.CreateSocialCarePost(socialCarePost);
                var res = await _repositoryManager.UnitOfWork.SaveChangesAsync(cancellationToken);
                return new GeneralResponseDto { IsSuccess = true };

            }
            catch (Exception ex)
            {
                return new GeneralResponseDto
                {
                    IsSuccess = false,
                    Message = ex.Message
                };
            }
        }

        public async Task<GeneralResponseDto> UpdateSocialCarePostAsync(Guid socialCarePostId, SocialCarePostCreateOrUpdateDto socialCarePostUpdateDto, CancellationToken cancellationToken = default)
        {
            try
            {
                var socialCarePost = await _repositoryManager.SocialCarePostRepository.GetSocialCarePostByIdAsync(socialCarePostId, cancellationToken);
                if (socialCarePost == null)
                    return new GeneralResponseDto { IsSuccess = false };

                socialCarePost.Title = socialCarePostUpdateDto.Title;
                
                socialCarePost.DateCreated = socialCarePostUpdateDto.DateCreated;
                
                _repositoryManager.SocialCarePostRepository.UpdateSocialCarePost(socialCarePost);
                var res = await _repositoryManager.UnitOfWork.SaveChangesAsync(cancellationToken);
                if (res != 1)
                    return new GeneralResponseDto { IsSuccess = false };

                return new GeneralResponseDto { IsSuccess = true };
            }
            catch (Exception ex)
            {

                return new GeneralResponseDto
                {
                    IsSuccess = false,
                    Message = ex.Message
                };
            }
        }

        public async Task<GeneralResponseDto> DeleteSocialCarePostAsync(Guid socialCarePostId, CancellationToken cancellationToken = default)
        {
            var socialCarePost = await _repositoryManager.SocialCarePostRepository.GetSocialCarePostByIdAsync(socialCarePostId, cancellationToken);
            if (socialCarePost == null)
            {
                new GeneralResponseDto { IsSuccess = false, Message = "Not found" };
            }

            _repositoryManager.SocialCarePostRepository.DeleteSocialCarePost(socialCarePost);

            var res = await _repositoryManager.UnitOfWork.SaveChangesAsync();
            if (res > 0)
            {
                return new GeneralResponseDto { IsSuccess = false, Message = "Successfully deleted" };

            }
            return new GeneralResponseDto { IsSuccess = false, Message = "Error" };
        }
    }
}
