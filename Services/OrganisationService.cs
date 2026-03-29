using Contract;
using Domain.Entities;
using Domain.Repositories;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Service.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Services
{
    public class OrganisationService(IRepositoryManager _repositoryManager, UserManager<Account> userManager) : IOrganisationService
    {

        public async Task<IEnumerable<OrganisationDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var companies = await _repositoryManager.OrganisationRepository.GetAllAsync(cancellationToken);
            return companies.Adapt<IEnumerable<OrganisationDto>>();
        }

        public async Task<OrganisationDto> GetByIdOrganisation(Guid organisationId, CancellationToken cancellationToken = default)
        {
            var organisation = await _repositoryManager.OrganisationRepository.GetByIdAsync(organisationId);
            var organisationDto = organisation.Adapt<OrganisationDto>();
            var acc = organisation.Accounts.Where(x => x.Roles.Where(x => x.Role.Name.Equals("Fachadmin")).FirstOrDefault() != null).FirstOrDefault();
           // organisationDto.Account = acc!.Adapt<AccountDto>();
            return organisationDto;
        }

        public async Task<GeneralResponseDto> CreateOrganisationAsync(OrganisationForCreateOrUpdateDto organisationDto, CancellationToken cancellationToken = default)
        {
            try
            {
                var organisation = organisationDto.Adapt<Organisation>();

                _repositoryManager.OrganisationRepository.CreateOrganisation(organisation);
                await _repositoryManager.UnitOfWork.SaveChangesAsync(cancellationToken);

                return new GeneralResponseDto
                {
                    IsSuccess = true,
                    Message = "Organisation successfully created."
                };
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

        public async Task<GeneralResponseDto> UpdateOrganisationAsync(Guid organisationId, OrganisationForCreateOrUpdateDto organisationDto, CancellationToken cancellationToken = default)
        {
            try
            {

                var organisation = await _repositoryManager.OrganisationRepository.GetByIdAsync(organisationId, cancellationToken);
                if (organisation == null) return new GeneralResponseDto { IsSuccess = false };

                organisation.Name = organisationDto.Name;
                organisation.Country = organisationDto.Country;
                organisation.City = organisationDto.City;
                organisation.Address = organisationDto.Address;
                organisation.PhoneNumber = organisationDto.PhoneNumber;
                organisation.Email = organisationDto.Email;

                _repositoryManager.OrganisationRepository.UpdateOrganisation(organisation, cancellationToken);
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

        public async Task<GeneralResponseDto> DeleteOrganisationAsync(Guid organisationId, CancellationToken cancellationToken = default)
        {
            
            var posts = await _repositoryManager.SocialCarePostRepository.GetSocialCarePostsByOrganisationId(organisationId);
            if (posts != null)
            {
                foreach (var post in posts)
                {
                    var applications = await _repositoryManager.ApplicationRepository.GetBySocialCarePostIdAsync(post.Id);
                    if(applications != null)
                    {
                        foreach(var application in applications)
                        {
                            _repositoryManager.ApplicationRepository.DeleteByIdAsync(application.Id);
                            await _repositoryManager.UnitOfWork.SaveChangesAsync(cancellationToken);
                        }
                    }
                    _repositoryManager.SocialCarePostRepository.DeleteByIdAsync(post.Id);
                    await _repositoryManager.UnitOfWork.SaveChangesAsync();
                }
            }
            //napravi metodu getByOrgId u repository da bi mogla da izvuces usere koji pripadaju toj organizaciji
            //var users= await _repositoryManager.AccountRepository.getby
            var users = await _repositoryManager.AccountRepository.GetByOrganisationIdAsync(organisationId);
            if (users != null)
            {
                foreach(var user in users)
                {
                    await userManager.DeleteAsync(user);
                }
            }
            var organisation = await _repositoryManager.OrganisationRepository.GetByIdAsync(organisationId, cancellationToken);
            if (organisation == null)
            {
                new GeneralResponseDto { IsSuccess = false, Message = "Not found" };
            }

            await _repositoryManager.OrganisationRepository.DeleteByIdAsync(organisation.Id);

            var res = await _repositoryManager.UnitOfWork.SaveChangesAsync();
            if (res > 0)
            {
                return new GeneralResponseDto { IsSuccess = false, Message = "Successfully deleted" };

            }
            return new GeneralResponseDto { IsSuccess = false, Message = "Error" };
        }

    }
}
