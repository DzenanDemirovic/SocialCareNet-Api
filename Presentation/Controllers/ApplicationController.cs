using Contract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{

    [ApiController]
    [Route("api/application")]
    public class ApplicationController(IServiceManager serviceManager) : ControllerBase
    {
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAllApplicationsById(Guid id, CancellationToken cancellationToken)
        {
            var applications = await serviceManager.ApplicationService.GetApplicationByIdAsync(id, cancellationToken);
            return Ok(applications);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAllAsync(CancellationToken cancellationToken)
        {
            var applications = await serviceManager.ApplicationService.GetAllAsync(cancellationToken);
            return Ok(applications);
        }

        //ovo ce da korisit Kandidat da vidi svoje prijave
        [HttpGet("getApplicationsByAccountId/{accountId}")]
        public async Task<IActionResult> GetApplicationsByAccountId(string accountId, CancellationToken cancellationToken)
        {
            var applications = await serviceManager.ApplicationService.GetApplicationByAccountIdAsync(accountId, cancellationToken);
            return Ok(applications);
        }
        //ovo ce da korisit Kandidat da vidi svoje prijave
        [HttpGet("getApplicationsBySocialCarePostId/{socialCarePostId}")]
        public async Task<IActionResult> GetApplicationsByAccountId(Guid socialCarePostId, CancellationToken cancellationToken)
        {
            var applications = await serviceManager.ApplicationService.GetBySocialCarePostIdAsync(socialCarePostId, cancellationToken);
            return Ok(applications);
        }

        //roditelj
       // [Authorize]
        [HttpPost("create")]
        public async Task<IActionResult> CreateApplication([FromBody] ApplicationCreateOrUpdateDto createApplicationDto,
          CancellationToken cancellationToken)
        {
            var res = await serviceManager.ApplicationService.CreateApplication(createApplicationDto);
            return Ok(res);
        }

        //firma kad menja status
        [Authorize]
        [HttpPut("{applicationId}")]
        public async Task<IActionResult> UpdateApplication(Guid applicationId, [FromBody] ApplicationCreateOrUpdateDto updateApplicationDto,
           CancellationToken cancellationToken)
        {
            var res = await serviceManager.ApplicationService.UpdateApplication(applicationId, updateApplicationDto);
            return Ok(res);
        }


        [HttpPut("{applicationId}/status/{status}")]
        public async Task<IActionResult> UpdateApplicationStatus(Guid applicationId, string status, CancellationToken cancellationToken)
        {
            var res = await serviceManager.ApplicationService.UpdateApplicationStatus(applicationId, status, cancellationToken);
            return Ok(res);
        }


        [Authorize]
        [HttpDelete("{applicationId}")]
        public async Task<IActionResult> DeleteApplication(Guid applicationId, CancellationToken cancellationToken)
        {
            var res = await serviceManager.ApplicationService.DeleteApplication(applicationId);
            return Ok(res);
        }
    }
}
