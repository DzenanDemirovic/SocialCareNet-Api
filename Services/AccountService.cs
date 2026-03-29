using Contract;

using Domain.Entities;
using Domain.Repositories;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Service.Abstractions;
using System.IdentityModel.Tokens.Jwt;

namespace Services
{
    public class AccountService(
        IRepositoryManager repositoryManager,
        UserManager<Account> userManager,
        RoleManager<AccountRole> roleManager,
        ITokenService tokenService,
        IMailService mailService) : IAccountService
    {

        private string _frontendClient = ClientConfiguration.FrontendUrl;

        public async Task<AccountDto> GetByIdAsync(string accountId, CancellationToken cancellationToken = default)
        {
            var users = await repositoryManager.AccountRepository.GetByIdAsync(accountId, cancellationToken);
            return users.Adapt<AccountDto>();
        }

        public async Task<IEnumerable<AccountDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var users = await repositoryManager.AccountRepository.GetAllAsync(cancellationToken);
            return users.Adapt<IEnumerable<AccountDto>>();
        }


        public async Task<IEnumerable<AccountDto>> GetAllByRoleAsync(string role, CancellationToken cancellationToken = default)
        {
            var users = await repositoryManager.AccountRepository.GetByRole(role, cancellationToken);
            return users.Adapt<IEnumerable<AccountDto>>();
        }

        public async Task<IEnumerable<AccountRolesDto>> GetAllRolesAsync(CancellationToken cancellationToken = default)
        {
            var roles = await roleManager.Roles.AsNoTracking().ToListAsync(cancellationToken: cancellationToken);
            return roles.Adapt<IEnumerable<AccountRolesDto>>();
        }

        public async Task<AuthenticationDto> Login(LoginDto loginDto, CancellationToken cancellationToken = default)
        {
            var user = await userManager.FindByNameAsync(loginDto.Email);
            //if (user == null || !await userManager.CheckPasswordAsync(user, loginDto.Password))
            //    return (new AuthenticationDto { ErrorMessage = "Invalid Authentication" });
            if (user == null)
                return (new AuthenticationDto { ErrorMessage = "Invalid Authentication" });
            var signingCredentials = tokenService.GetSigningCredentials();
            var claims = await tokenService.GetClaims(user);
            var tokenOptions = tokenService.GenerateTokenOptions(signingCredentials, claims);
            var token = new JwtSecurityTokenHandler().WriteToken(tokenOptions);
            user.RefreshToken = tokenService.GenerateRefreshToken();
            user.RefreshTokenExpiryTime = DateTime.Now.AddDays(1);
            await userManager.UpdateAsync(user);
            return new AuthenticationDto
            {
                IsSuccessful = true,
                AccessToken = token, //moze da traje npr 5min
                RefreshToken = user.RefreshToken, //ako budem htela da imam sesiju
                AccountFirstName = user.FirstName,
                AccountId = user.Id,
                OrganisationId=user.OrganisationId
            };
        }
        public async Task<GeneralResponseDto> ChangePassword(string id, ChangePasswordDto changePassword)
        {
            var findUser = await userManager.FindByEmailAsync(changePassword.Email);
            if (findUser == null)
                return new GeneralResponseDto { IsSuccess = false, Message = "User not found" };

            var checkPass = await userManager.CheckPasswordAsync(findUser, changePassword.OldPassword);
            if (!checkPass)
                return new GeneralResponseDto { IsSuccess = false, Message = "Password does not match" };

            var hashPassword = await userManager.ChangePasswordAsync(findUser, changePassword.OldPassword, changePassword.NewPassword);

            return hashPassword.Succeeded
                ? new GeneralResponseDto { IsSuccess = true, Message = "The password was successfully changed." }
                : new GeneralResponseDto { IsSuccess = false, Message = "An error ocurred." };
        }

        public async Task<CreateAccountResponseDto> RegisterAsync(RegistrationDto registrationDto, CancellationToken cancellationToken = default)
        {
            try
            {
                var account = new Account
                {
                    UserName = registrationDto.Email,
                    Email = registrationDto.Email,
                    FirstName = registrationDto.FirstName,
                    LastName = registrationDto.LastName,
                    ChildsFirstName = registrationDto.ChildsFirstName,
                    ChildsLastName = registrationDto.ChildsLastName,
                    Diagnosis = registrationDto.Diagnosis,
                    DateOfBirth = registrationDto.DateOfBirth,
                    PhoneNumber = registrationDto.PhoneNumber,
                    Country = registrationDto.Country,
                    City = registrationDto.City,
                    Address = registrationDto.Address,
                    
                };

                account.Id = Guid.NewGuid().ToString();

                //check If Email Exist 
                var userExist = await userManager.FindByEmailAsync(registrationDto.Email);

                if (userExist != null)
                {
                    return new CreateAccountResponseDto
                    {
                        IsSuccess = false,
                        Message = "Ein Benutzer mit dieser E-Mail existiert bereits",
                        Exist = true,
                        Account = userExist.Adapt<AccountDto>()
                    }!;
                }

                var res = await userManager.CreateAsync(account, registrationDto.ConfirmPassword);

                if (!res.Succeeded)
                {
                    return new CreateAccountResponseDto
                    {
                        IsSuccess = false,
                        Message = res.Errors.ToString(),

                    }!;
                }
                var createdUser = await userManager.FindByEmailAsync(account.Email);

                await userManager.AddToRoleAsync(createdUser, "Parent");

                var code = account.EmailConfirmationToken = await userManager.GenerateEmailConfirmationTokenAsync(account);
                await repositoryManager.UnitOfWork.SaveChangesAsync(cancellationToken);
                
                //await mailService.SendEmailAsync(new MailDto
                //{
                //    ToEmail = account.Email!,

                //    Subject = "Email Verification:",
                //    Body = $"<h3>Dear {account.FirstName} {account.LastName}, </h3> " +
                //    $"<p>Your account on the SocialCareNet portal has been successfully created.</p>" +
                //    "To complete the registration process, please click on the following link:" +
                //    $"<a href={_frontendClient}/confirm?email={registrationDto.Email}&token={code}>Confirm your email address</a>" +
                //  // $"{ClientConfiguration.RegistrationIssueInformationInMail}" +
                //    "<br><br>" +
                //    "<p>Thank you,</p>" ,
                // //  $"<p>Your {ClientConfiguration.Team}</p>" +
                //  // $"{ClientConfiguration.Footer}",

                //    IsBodyHtml = true,

                //});

                return new CreateAccountResponseDto
                {
                    IsSuccess = true,
                    Message = "Erfolgreich",
                    Account = createdUser.Adapt<AccountDto>()
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return new CreateAccountResponseDto
                {
                    IsSuccess = false,
                    Message = ex.Message.ToString(),

                }!;
            }
        }



        public async Task<bool> ForgotPasword(ForgotPasswordDto forgotPasswordDto, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await userManager.FindByEmailAsync(forgotPasswordDto.Email);
                if (user == null)
                {
                    return false;
                }

                var resetToken = await userManager.GeneratePasswordResetTokenAsync(user);
                user.PasswordResetToken = resetToken;
                await repositoryManager.UnitOfWork.SaveChangesAsync();
                await mailService.SendEmailAsync(new MailDto
                {
                    ToEmail = forgotPasswordDto.Email,
                    Subject = "Passwortcode zurücksetzen",
                    Body = $"<h3>Hello {user.FirstName} {user.LastName}, </h3> "
                        + "<p>Using the following button, you can set a new password.</p>"
                        + $"<a href=/reset-password?token={resetToken}&email={user.Email}>Reset Password</a>"
                        + "<br><p>Note for password creation: Choose at least 8 characters. " +
                        "Do not use a password from another website and avoid easily guessable passwords, such as your pet's name." +
                        "<br><p>If you have any questions or need assistance, our team is happy to help.</p>" +
                        $"<p>Your team at </p>",

                    IsBodyHtml = true
                });

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public async Task<GeneralResponseDto> ResetPassword(ResetPasswordDto resetPasswordDto, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await userManager.FindByEmailAsync(resetPasswordDto.Email);
                if (user == null)
                    return new GeneralResponseDto { IsSuccess = false, Message = "User with this email does not exist" };

                var token = user.PasswordResetToken;
                if (resetPasswordDto.ResetPasswordToken.Trim().Replace(" ", "+") != token)
                {
                    return new GeneralResponseDto { IsSuccess = false, Message = "Token doesn't match" };
                }
                var hashPassword = userManager.PasswordHasher.HashPassword(user, resetPasswordDto.NewPassword);
                user.PasswordHash = hashPassword;

                await userManager.UpdateAsync(user);
                return new GeneralResponseDto { IsSuccess = true, Message = "New password succesfully set!" };
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return new GeneralResponseDto { IsSuccess = false, Message = ex.Message };
            }
        }

        public async Task<GeneralResponseDto> ConfirmEmail(ConfirmEmailDto confirmEmailDto, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await userManager.FindByEmailAsync(confirmEmailDto.Email);
                if (user == null)
                    return new GeneralResponseDto { IsSuccess = false, Message = "User with this email doesn't exist!" };

                var token = user.EmailConfirmationToken;
                if (confirmEmailDto.EmailConfirmationToken.Trim().Replace(" ", "+") == token)
                {
                    user.EmailConfirmed = true;

                    await userManager.UpdateAsync(user);
                    return new GeneralResponseDto { IsSuccess = true, Message = "New password succesfully set!" };
                }
                else
                {
                    return new GeneralResponseDto { IsSuccess = false, Message = "Token doesn't match" };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return new GeneralResponseDto { IsSuccess = false, Message = ex.Message };
            }
        }

        public async Task<GeneralResponseDto> CreateAsync(AccountCreationDto accountDto, CancellationToken cancellationToken = default)
        {
            //vrati se

            try
            {
                var account = accountDto.Adapt<Account>();
                account.UserName = accountDto.Email; //zato sto identitu ne da bez username
                var randomPassword = GeneratePassword(7, 1, 1);
                account.Id = Guid.NewGuid().ToString();

                var userExist = await userManager.FindByEmailAsync(account.Email);
                if (userExist != null)
                {
                    return new GeneralResponseDto
                    {
                        IsSuccess = false,
                        Message = "User with this email already exists"
                    }!;

                }
                var res = await userManager.CreateAsync(account, randomPassword);
                if (!res.Succeeded)
                {
                    return new GeneralResponseDto()
                    {
                        IsSuccess = false,
                        Message = res.Errors.ToString(),
                    };
                }
                var createdUser = await userManager.FindByEmailAsync(account.Email);

                await userManager.AddToRoleAsync(createdUser, accountDto.Role);
                var code = account.EmailConfirmationToken = await userManager.GenerateEmailConfirmationTokenAsync(account);
                account.EmailConfirmed = true;

                var isSaved = await repositoryManager.UnitOfWork.SaveChangesAsync(cancellationToken);


                if (isSaved > 0)
                {
                    await mailService.SendEmailAsync(new MailDto
                    {
                        ToEmail = accountDto.Email,
                        Subject = "Email Code Verification",
                        Body = $"<h3>Hello {account.FirstName} {account.LastName}, </h3> "
                            + "<p>Using the following button, you can set a new password.</p>"
                            + $"<a href=/reset-password?token={code}&email={account.Email}>Reset Password</a>"
                            + "<br><p>Note for password creation: Choose at least 8 characters. " +
                            "Do not use a password from another website and avoid easily guessable passwords, such as your pet's name." +
                            "<br><p>If you have any questions or need assistance, our team is happy to help.</p>" +
                            $"<p>Your team at </p>",
                        IsBodyHtml = true

                    });
                }

                //poslati email da se kreira lozinku/tj salje ga na reset page, generise se token
                return new GeneralResponseDto()
                {
                    Data = account.Adapt<AccountDto>(),
                    IsSuccess = true
                };
            }
            catch (Exception ex)
            {
                return new GeneralResponseDto()
                {
                    IsSuccess = false,
                    Message = ex.Message
                };
            }
        }

        public async Task<GeneralResponseDto> UpdateAsync(string accountId, AccountCreationDto accountDto, CancellationToken cancellationToken = default)
        {
            //vrati se 

            try
            {
                var acc = await userManager.FindByIdAsync(accountId); //mozda i ne treba
                var emailExist = await userManager.FindByEmailAsync(accountDto.Email);
                if (emailExist != null && acc.Email != accountDto.Email)
                {
                    return new GeneralResponseDto
                    {
                        IsSuccess = false,
                        Message = "User with this email already exists.",
                    };
                }

                accountDto.Adapt(acc);
                acc.UserName = acc.Email;
                // acc.Company = null;

                var res = await userManager.UpdateAsync(acc);

                var acce = await userManager.FindByIdAsync(accountId);
                if (res.Succeeded)
                {
                    return new GeneralResponseDto
                    {
                        IsSuccess = true,
                        Message = "Successfull",
                    };
                }

                return new GeneralResponseDto
                {
                    IsSuccess = false,
                    Message = "Error"
                };
            }
            catch (Exception ex)
            {
                return new GeneralResponseDto()
                {
                    IsSuccess = false,
                    Message = ex.Message
                };
            }
        }


        public async Task DeleteAsync(string accountId, CancellationToken cancellationToken = default)
        {
            var account = await userManager.FindByIdAsync(accountId);
            await userManager.DeleteAsync(account);
        }


        public static string GeneratePassword(int lowercase, int uppercase, int numerics)
        {
            string lowers = "abcdefghijklmnopqrstuvwxyz";
            string uppers = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string number = "0123456789";

            Random random = new Random();

            string generated = "!";
            for (int i = 1; i <= lowercase; i++)
                generated = generated.Insert(
                    random.Next(generated.Length),
                    lowers[random.Next(lowers.Length - 1)].ToString()
                );

            for (int i = 1; i <= uppercase; i++)
                generated = generated.Insert(
                    random.Next(generated.Length),
                    uppers[random.Next(uppers.Length - 1)].ToString()
                );

            for (int i = 1; i <= numerics; i++)
                generated = generated.Insert(
                    random.Next(generated.Length),
                    number[random.Next(number.Length - 1)].ToString()
                );

            return generated;
        }


    }
}
