using Contract;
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
    [Route("api/socialCarePosts")]
    public class SocialCarePostController(IServiceManager serviceManager) : ControllerBase
    {

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var socialCarePosts = await serviceManager.SocialCarePostService.GetAllAsync( cancellationToken);
            return Ok(socialCarePosts);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetAllSocialCarePostsById(Guid id, CancellationToken cancellationToken)
        {
            var socialCarePosts = await serviceManager.SocialCarePostService.GetSocialCarePostByIdAsync(id, cancellationToken);
            return Ok(socialCarePosts);
        }
        
        [HttpGet("byOrganizationId/{organisationId}")]
        public async Task<IActionResult> GetSocialCarePostsByOrganisationId(Guid organisationId, CancellationToken cancellationToken)
        {
            var socialCarePosts = await serviceManager.SocialCarePostService.GetSocialCarePostsByOrganisationId(organisationId, cancellationToken);
            return Ok(socialCarePosts);
        }


        //[Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateSocialCarePost([FromBody] SocialCarePostCreateOrUpdateDto createSocialCarePostDto,
          CancellationToken cancellationToken)
        {
            var res = await serviceManager.SocialCarePostService.CreateSocialCarePostAsync(createSocialCarePostDto, cancellationToken);
            return Ok(res);
        }


        [HttpPut("{socialCarePostId}")]
        public async Task<IActionResult> UpdateSocialCarePost(Guid socialCarePostId, [FromBody] SocialCarePostCreateOrUpdateDto updateSocialCarePostDto,
           CancellationToken cancellationToken)
        {
            var res = await serviceManager.SocialCarePostService.UpdateSocialCarePostAsync(socialCarePostId, updateSocialCarePostDto, cancellationToken);
            return Ok(res);
        }


        [HttpDelete("{socialCarePostId}")]
        public async Task<IActionResult> DeleteSocialCarePost(Guid socialCarePostId, CancellationToken cancellationToken)
        {
            var res = await serviceManager.SocialCarePostService.DeleteSocialCarePostAsync(socialCarePostId, cancellationToken);
            return Ok(res);
        }
    }
}
