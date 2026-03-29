using Contract;
using Domain.Entities;
using Domain.Repositories;
using Mapster;
using Service.Abstractions;

namespace Services
{
    public class ApplicationService(IRepositoryManager _repositoryManager) : IApplicationService
    {

        public Task<IEnumerable<ApplicationDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<ApplicationDto>> GetApplicationByAccountIdAsync(string accountId, CancellationToken cancellationToken = default)
        {
            var res = await _repositoryManager.ApplicationRepository.GetApplicationByAccountIdAsync(accountId, cancellationToken);
            return res.Adapt<IEnumerable<ApplicationDto>>();
        }

        public async Task<IEnumerable<ApplicationDto>> GetApplicationByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var res = await _repositoryManager.ApplicationRepository.GetApplicationByIdAsync(id, cancellationToken);
            return res.Adapt<IEnumerable<ApplicationDto>>();
        }

        public async Task<IEnumerable<ApplicationDto>> GetBySocialCarePostIdAsync(Guid socialCareId, CancellationToken cancellationToken = default)
        {
            var res = await _repositoryManager.ApplicationRepository.GetBySocialCarePostIdAsync(socialCareId, cancellationToken);
            return res.Adapt<IEnumerable<ApplicationDto>>();
        }

        public async Task<IEnumerable<ApplicationDto>> GetByStatusAsync(string status, CancellationToken cancellationToken = default)
        {
            var res = await _repositoryManager.ApplicationRepository.GetByStatusAsync(status, cancellationToken);
            return res.Adapt<IEnumerable<ApplicationDto>>();
        }

        public async Task<GeneralResponseDto> CreateApplication(ApplicationCreateOrUpdateDto createApplicationDto, CancellationToken cancellationToken = default)
        {
            try
            {

                createApplicationDto.Status = "Pending";
                var application = createApplicationDto.Adapt<Application>();
                _repositoryManager.ApplicationRepository.CreateApplication(application);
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

        public Task<GeneralResponseDto> UpdateApplication(Guid applicationId, ApplicationCreateOrUpdateDto updateApplicationDto, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<GeneralResponseDto> DeleteApplication(Guid applicationId, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<ApplicationDto> UpdateApplicationStatus(Guid id, string status, CancellationToken cancellationToken = default)
        {
            var application = await _repositoryManager.ApplicationRepository.GetApplicationByIdAsync(id);
            if (application != null)
            {
                application.Status = status;
                _repositoryManager.ApplicationRepository.UpdateApplication(application);
            }
           
            await _repositoryManager.UnitOfWork.SaveChangesAsync(cancellationToken);

            return application.Adapt<ApplicationDto>();
        }
    }
}
