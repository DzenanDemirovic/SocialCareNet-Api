using Contract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Abstractions;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/organisation")]
    public class OrganisationController(IServiceManager _serviceManager) : ControllerBase
    {
       //[Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAllOrganisation(CancellationToken cancellationToken)
        {
            var res = await _serviceManager.OrganisationService.GetAllAsync(cancellationToken);
            return Ok(res);
        }

        [HttpGet("byId/{id}")]
        public async Task<IActionResult> GetByIdOrganisation(Guid id, CancellationToken cancellationToken)
        {
            var res = await _serviceManager.OrganisationService.GetByIdOrganisation(id, cancellationToken);
            return Ok(res);
        }

      //  [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateOrganisation([FromBody] OrganisationForCreateOrUpdateDto organisationDto, CancellationToken cancellationToken)
        {
            var res = await _serviceManager.OrganisationService.CreateOrganisationAsync(organisationDto, cancellationToken);
            return Ok(res);
        }

       // [Authorize(Roles = "Admin")]
        [HttpPut("{Id}")]
        public async Task<IActionResult> UpdateOrganisation(Guid Id, [FromBody] OrganisationForCreateOrUpdateDto organisationDto)
        {
            var res = await _serviceManager.OrganisationService.UpdateOrganisationAsync(Id, organisationDto, cancellationToken: default);
            return Ok(res);
        }

      //  [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrganisation(Guid id, CancellationToken cancellationToken)
        {
            
            var res = await _serviceManager.OrganisationService.DeleteOrganisationAsync(id, cancellationToken);
            return Ok(res);
        }
    }
}
