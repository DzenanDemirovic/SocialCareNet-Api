using Contract;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Abstractions
{
    public interface IAccountService
    {
        
        Task<IEnumerable<AccountDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<AccountDto> GetByIdAsync(string accountId, CancellationToken cancellationToken = default);
        Task<IEnumerable<AccountDto>> GetAllByRoleAsync(string role, CancellationToken cancellationToken = default);
        Task<IEnumerable<AccountRolesDto>> GetAllRolesAsync(CancellationToken cancellationToken = default);  
        Task<GeneralResponseDto> CreateAsync(AccountCreationDto accountDto, CancellationToken cancellationToken = default);
        Task<GeneralResponseDto> UpdateAsync(string accountId, AccountCreationDto accountDto, CancellationToken cancellationToken= default);
        Task DeleteAsync(string accountId, CancellationToken cancellationToken = default);
        Task<AuthenticationDto> Login(LoginDto loginDto, CancellationToken cancellationToken = default);
        Task<GeneralResponseDto> ChangePassword(string id, ChangePasswordDto changePassword);
        Task<CreateAccountResponseDto> RegisterAsync(RegistrationDto registrationDto, CancellationToken cancellationToken = default);
        Task<bool> ForgotPasword(ForgotPasswordDto forgotPasswordDto, CancellationToken cancellationToken = default);
        Task<GeneralResponseDto> ResetPassword(ResetPasswordDto resetPasswordDto, CancellationToken cancellationToken = default);
        Task<GeneralResponseDto> ConfirmEmail(ConfirmEmailDto confirmEmailDto, CancellationToken cancellationToken = default);

    }


}
