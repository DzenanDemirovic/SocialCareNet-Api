using Contract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Abstractions;

namespace Presentation.Controllers
{

    [ApiController]
    [Route("api/account")]
   
    public class AccountController(IServiceManager serviceManager) : ControllerBase
    {
       
      //  [Authorize(Roles = "Superadmin")]
        [HttpGet]
        public async Task<IActionResult> GetAllAccounts(CancellationToken cancellationToken)
        {
            var res = await serviceManager.AccountService.GetAllAsync(cancellationToken);
            return Ok(res);
        }

       // [Authorize]
        [HttpGet("details/{accountId}")]
        public async Task<IActionResult> GetAccountById(string accountId, CancellationToken cancellationToken)
        {
            var res = await serviceManager.AccountService.GetByIdAsync(accountId, cancellationToken);
            return Ok(res);
        }


      //  [Authorize(Roles = "Superadmin, Organisation, Candidate")]
        [HttpGet("roles")]
        public async Task<IActionResult> GetRoles(CancellationToken cancellationToken)
        {
            var res = await serviceManager.AccountService.GetAllRolesAsync(cancellationToken);
            return Ok(res);
        }

      //  [Authorize]
        [HttpGet("byRole/{role}")]
        public async Task<IActionResult> GetAccountsByRole(string role, CancellationToken cancellationToken)
        {
            var res = await serviceManager.AccountService.GetAllByRoleAsync(role, cancellationToken);
            return Ok(res);
        }

       

      //  [Authorize(Roles = "Superadmin, Organisation, Candidate")]
        [HttpPost("create")]
        public async Task<IActionResult> CreateAccount([FromBody] AccountCreationDto accountDto, CancellationToken cancellationToken)
        {
            var res = await serviceManager.AccountService.CreateAsync(accountDto, cancellationToken);
            return Ok(res);
        }

      //  [Authorize]
        [HttpPut("{accountId}")]
        public async Task<IActionResult> UpdateAccount(string accountId, [FromBody] AccountCreationDto accountDto, CancellationToken cancellationToken)
        {
            var res = await serviceManager.AccountService.UpdateAsync(accountId, accountDto, cancellationToken);
            return Ok(res);
        }


       // [Authorize(Roles = "Superadmin")] //vrati se ako treba da se promeni
        [HttpDelete("{accountId}")]
        public async Task<IActionResult> DeleteAccount(string accountId, CancellationToken cancellationToken)
        {
            await serviceManager.AccountService.DeleteAsync(accountId, cancellationToken);
            return NoContent();
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto, CancellationToken cancellationToken)
        {
            var res = await serviceManager.AccountService.Login(loginDto, cancellationToken);
            return Ok(res);
        }

        [HttpPost("registration")]
        public async Task<IActionResult> Register([FromBody] RegistrationDto registrationDto, CancellationToken cancellationToken)
        {
           
            var res = await serviceManager.AccountService.RegisterAsync(registrationDto, cancellationToken);
            return Ok(res);
        }


        [HttpPost("confirmEmail")]
        public async Task<IActionResult> ConfirmEmail([FromBody] ConfirmEmailDto confirmEmailDto, CancellationToken cancellationToken)
        {
            var res = await serviceManager.AccountService.ConfirmEmail(confirmEmailDto, cancellationToken);
            if (!res.IsSuccess)
            {
                return NoContent();
            }

            return Ok(res);
        }
        [HttpPost("forgotPassword")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto forgotPasswordDto, CancellationToken cancellationToken)
        {

            var res = await serviceManager.AccountService.ForgotPasword(forgotPasswordDto, cancellationToken);
            if (!res)
            {
                return NotFound();
            }

            return Ok(new
            {
                Message = "Email Send",
            });
        }

        [HttpPost("resetPassword")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto resetPasswordDto, CancellationToken cancellationToken)
        {
            var res = await serviceManager.AccountService.ResetPassword(resetPasswordDto, cancellationToken);
            return Ok(res);
        }
        [HttpPut("change/password/{id}")]
        public async Task<IActionResult> ChangePassword(string id, [FromBody] ChangePasswordDto changePassword)
        {
            if (changePassword == null || string.IsNullOrEmpty(id))
                return BadRequest();
            return Ok(await serviceManager.AccountService.ChangePassword(id, changePassword));
        }

    }
}
