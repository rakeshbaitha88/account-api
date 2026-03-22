using Account_Data.Entities;
using Account_Data.Model;
using Account_Repository.Interface;
using Account_Service.CognitoAuth;
using Account_Service.Extensions;
using Account_Service.Helper;
using Account_Service.Interface;
using Account_Service.Models;
using Account_Service.Models.Dtos;
using Microsoft.AspNetCore.Http;
using System.Net.Mail;

namespace Account_Service.Implementation
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;
        private readonly ICompanyRepository _companyRepository;
        private readonly IUserReferralCodeRepository _repositoryUserReferral;
        private readonly IRoleRepository _roleRepository;

        public UserService(IUserRepository repository, IUserReferralCodeRepository repositoryUserReferral,
            IRoleRepository roleRepository, ICompanyRepository companyRepository)
        {
            _repository = repository;
            _repositoryUserReferral = repositoryUserReferral;
            _roleRepository = roleRepository;
            _companyRepository = companyRepository;
        }

        public async Task<ICommonResponse<object>> Register(RegisterDto register, int createdBy,
            int companyId, int? branchId, bool isTrial = false, string? referralCode = null)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var user = await _repository.UserByEmailAsync(register.Email);
                if (user != null)
                {
                    response.Message = "Email already exists!";
                    response.Status = "Failure";
                    response.Model = new { user.Id, user.Email };
                    return response;
                }

                UserReferralCode? validReferral = null;
                if (!string.IsNullOrWhiteSpace(referralCode))
                {
                    validReferral = await _repositoryUserReferral.ValidateReferralCodeAsync(referralCode, companyId);

                    if (validReferral == null)
                    {
                        response.Status = "Failure";
                        response.Message = "Invalid or already used referral code.";
                        return response;
                    }
                }

                var userReq = new User
                {
                    FirstName = register.FirstName,
                    LastName = register.LastName,
                    Email = register.Email,
                    PhoneNo = register.PhoneNo,
                    Password = SecurityService.HashPassword(register.Password),
                    CompanyId = companyId,
                    BranchId = branchId,
                    IsVerified = isTrial ? false : true,
                    IsTrial = isTrial,
                    ReferralCode = referralCode,
                    VerificationCode = isTrial ? CommonHelper.GenerateVerificationCode(6) : null,
                    TrialPeriods = isTrial ? 15 : 0,
                    IsActive = true,
                    CreatedBy = createdBy,
                    CreatedOn = DateTime.UtcNow,
                    RoleId = isTrial ? 1 : register.RoleId
                };

                var id = await _repository.RegisterAsync(userReq, createdBy);

                if (id > 0)
                {
                    response.Message = "Registered successfully";
                    response.Status = "Success";
                    response.Model = new { Id = id };
                    response.TotalCount = 1;

                    if (isTrial)
                    {
                        var subject = "Your Verification Code";
                        var body = $"Your verification code is: {userReq.VerificationCode}";
                        await CommonHelper.SendVerificationEmailAsync(userReq.Email, body, subject);
                    }


                    if (validReferral != null)
                    {
                        await _repositoryUserReferral.MarkReferralCodeAsUsedAsync(validReferral.Id, id);
                    }
                }
                else
                {
                    response.Message = "Registration failed";
                    response.Status = "Failure";
                }
            }
            catch
            {
                response.Message = "Unable to process";
                response.Status = "Failure";
            }

            return response;
        }

        public async Task<ICommonResponse<object>> NewRegister(NewRegisterDto register)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();
            string? email = null;
            string? phoneNo = null;
            try
            {
                if (IsEmail(register.PhoneOrEmail))
                {
                    var user = await _repository.UserByEmailAsync(register.PhoneOrEmail);
                    if (user != null)
                    {                        
                        response.Message = "Email already exists!";
                        response.Status = "Failure";
                        response.Model = new { Email = register.PhoneOrEmail };
                        return response;
                    }
                    email = register.PhoneOrEmail;
                }
                else
                {
                    var user = await _repository.UserByPhoneAsync(register.PhoneOrEmail);
                    if (user != null)
                    {                        
                        response.Message = "Phone already exists!";
                        response.Status = "Failure";
                        response.Model = new { Phone = register.PhoneOrEmail };
                        return response;
                    }
                    phoneNo = register.PhoneOrEmail;
                }

                var entity = new Company { IsActive = true };
                var companyId = await _companyRepository.CreateAsync(entity, 0);

                if (companyId == 0)
                {
                    response.Message = "Unable to create company";
                    response.Status = "Failure";
                    return response;
                }


                UserReferralCode? validReferral = null;
                if (!string.IsNullOrWhiteSpace(register.ReferralCode))
                {
                    validReferral = await _repositoryUserReferral.ValidateReferralCodeAsync(register.ReferralCode, companyId);

                    if (validReferral == null)
                    {
                        response.Status = "Failure";
                        response.Message = "Invalid or already used referral code.";
                        return response;
                    }
                }

                    var userReq = new User
                    {
                        Email = email,
                        PhoneNo = phoneNo,
                        Password = null,
                        CompanyId = companyId,
                        BranchId = 0,
                        IsVerified = false,
                        IsTrial = true,
                        ReferralCode = register.ReferralCode,
                        VerificationCode = CommonHelper.GenerateVerificationCode(6),
                        TrialPeriods = 15,
                        IsActive = true,
                        CreatedOn = DateTime.UtcNow,
                        RoleId = 99,
                        LoginId = register.PhoneOrEmail
                    };

                    var id = await _repository.RegisterAsync(userReq, 0);

                if (id > 0)
                {
                    response.Message = "Registered successfully";
                    response.Status = "Success";
                    response.Model = new { Id = id };
                    response.TotalCount = 1;

                    if (email != null)
                    {
                        var subject = "Your Verification Code";
                        var body = $"Your verification code is: {userReq.VerificationCode}";
                        await CommonHelper.SendVerificationEmailAsync(userReq.Email, body, subject);
                    }
                    else
                    {
                        var subject = "Your Verification Code";
                        var body = $"Your verification code is: {userReq.VerificationCode}";
                        await CommonHelper.SendVerificationEmailAsync(userReq.Email, body, subject);
                    }

                    if (validReferral != null)
                    {
                        await _repositoryUserReferral.MarkReferralCodeAsUsedAsync(validReferral.Id, id);
                    }
                }
                else
                {
                    response.Message = "Registration failed";
                    response.Status = "Failure";
                }
            }
            catch
            {
                response.Message = "Unable to process";
                response.Status = "Failure";
            }

            return response;
        }

        public async Task<ICommonResponse<object>> AddUser(RegisterDto register, TokenInfo tokenInfo)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var user = await _repository.UserByEmailAsync(register.Email);
                if (user != null)
                {
                    response.Message = "Email already exists!";
                    response.Status = "Failure";
                    response.Model = new { user.Id, user.Email };
                    return response;
                }

                var userReq = new User
                {
                    FirstName = register.FirstName,
                    LastName = register.LastName,
                    Email = register.Email,
                    PhoneNo = register.PhoneNo,
                    Password = SecurityService.HashPassword(register.Password),
                    CompanyId = tokenInfo.CompanyId,
                    BranchId = tokenInfo.BranchId,
                    IsVerified = true,
                    IsTrial = false,
                    TrialPeriods = 0,
                    IsActive = true,
                    CreatedBy = tokenInfo.UserId,
                    CreatedOn = DateTime.UtcNow,
                    RoleId = register.RoleId
                };

                var id = await _repository.RegisterAsync(userReq, tokenInfo.UserId);

                if (id > 0)
                {
                    response.Message = "Registered successfully";
                    response.Status = "Success";
                    response.Model = new { Id = id };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Message = "Registration failed";
                    response.Status = "Failure";
                }
            }
            catch
            {
                response.Message = "Unable to process";
                response.Status = "Failure";
            }

            return response;
        }

        public async Task<ICommonResponse<object>> Verify(string verificationCode, string phoneOrEmail)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var user = await _repository.VerifyAsync(verificationCode, phoneOrEmail);
                if (user == null)
                {
                    response.Message = "Invalid verification code";
                    response.Status = "Failure";
                    return response;

                }

                user.IsVerified = true;
                var password = PasswordGenerator.GeneratePassword();
                user.Password = SecurityService.HashPassword(password);
                await _repository.UpdateUserAsync(user);

                var subject = "Your Temporary Password for Account Access";
                var body = $"Dear User,\r\n\r\nWe have generated a temporary password for your account to help you access the system.\r\n\r\nTemporary Password:\r\n"+ password + "\r\n\r\nFor security reasons, please log in using this temporary password and change it immediately after your first login.\r\n\r\nIf you did not request this password or need any assistance, please contact our support team right away.\r\n\r\nThank you for choosing our services.\r\n\r\nBest regards,\r\nSupport Team";
                if (user.Email == null)
                {

                }
                else
                {
                    await CommonHelper.SendVerificationEmailAsync(user.Email, body, subject);
                }

                response.Message = "Accont verified successfully";
                response.Status = "Success";
                response.Model = new { user.Id, user.Email };
                response.TotalCount = 1;
                return response;
            }
            catch
            {
                response.Message = "Unable to process";
                response.Status = "Failure";
            }

            return response;
        }

        public async Task<ICommonResponse<object>> GetVerifyEmail(string email)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var user = await _repository.UserByEmailAsync(email);

                if (user != null)
                {
                    response.Message = "Email exists";
                    response.Status = "Success";
                    response.Model = new { user.Id, user.Email };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Message = "Email not found";
                    response.Status = "Failure";
                }
            }
            catch
            {
                response.Message = "Unable to process";
                response.Status = "Failure";
            }

            return response;
        }

        public async Task<ICommonResponse<AuthenticatedUserDto>> Authenticate(AuthenticateDto auth)
        {
            using ICommonResponse<AuthenticatedUserDto> response = new CommonResponse<AuthenticatedUserDto>();

            try
            {
                var user = await _repository.GetUserHashAsync(auth.Email);
                var company = await _companyRepository.GetCompanyAsync(user.CompanyId);
                var role = await _roleRepository.GetRoleAsync(user.CompanyId, user.RoleId);
                if (company?.IsActive == false)
                {
                    response.Message = "Company is deactivated!";
                    response.Status = "Failure";
                    return response;
                }

                if (user.IsTrial == true && !user.IsVerified)
                {
                    response.Message = "User not verified!";
                    response.Status = "Failure";
                    return response;
                }
                if (user.IsTrial == true && user.TrialPeriods > 0)
                {
                    DateTime trialEndDate = user.CreatedOn.AddDays((double)user.TrialPeriods);
                    if (DateTime.Now > trialEndDate)
                    {
                        response.Message = "Trial period has already expired!";
                        response.Status = "Failure";
                        return response;
                    }
                }
                string hashpassword = SecurityService.HashPassword(auth.Password);
                if (user.Password == hashpassword && user.IsVerified)
                {
                    (string refreshToken, DateTime expiryTime) = AuthService.GenerateRefreshToken();

                    response.Message = "Login successful";
                    response.Status = "Success";
                    response.Model = new AuthenticatedUserDto
                    {
                        Id = user.Id,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        Email = user.Email,
                        PhoneNo = user.PhoneNo,
                        ProfilePic = user.ProfilePic,
                        RoleId = user.RoleId,
                        RoleName = role?.Name,
                        Token = AuthService.GetToken(user),
                        RefreshToken = refreshToken,
                        CompanyId = user.CompanyId
                    };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Message = "Invalid email/password";
                    response.Status = "Failure";
                }
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Status = "Failure";
            }

            return response;
        }

        public async Task<ICommonResponse<object>> ForgotPassword(string email)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var user = await _repository.UserByEmailAsync(email);

                if (user == null)
                {
                    response.Message = "Email not found";
                    response.Status = "Failure";
                    return response;
                }

                response.Message = "Password reset link sent";
                response.Status = "Success";
                response.Model = new { user.Id, user.Email };
                response.TotalCount = 1;
            }
            catch
            {
                response.Message = "Unable to process";
                response.Status = "Failure";
            }

            return response;
        }

        public async Task<ICommonResponse<object>> ChangePassword(int userId, string password)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var affected = await _repository.ChangePasswordAsync(userId, password);

                if (affected > 0)
                {
                    response.Message = "Password changed successfully";
                    response.Status = "Success";
                    response.Model = new { userId };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Message = "Failed to change password";
                    response.Status = "Failure";
                }
            }
            catch
            {
                response.Message = "Unable to process";
                response.Status = "Failure";
            }

            return response;
        }

        public async Task<ICommonResponse<AuthenticatedUserDto>> RefreshToken(string token)
        {
            using ICommonResponse<AuthenticatedUserDto> response = new CommonResponse<AuthenticatedUserDto>();

            try
            {
                // Replace with your actual refresh token logic

                response.Message = "Token refreshed";
                response.Status = "Success";
                response.Model = new AuthenticatedUserDto
                {
                    Token = token,
                    RefreshToken = "new-refresh-token"
                };
                response.TotalCount = 1;
            }
            catch
            {
                response.Message = "Unable to process";
                response.Status = "Failure";
            }

            return response;
        }

        public async Task<ICommonResponse<AuthenticatedUserDto>> Logout(string token)
        {
            using ICommonResponse<AuthenticatedUserDto> response = new CommonResponse<AuthenticatedUserDto>();

            try
            {
                response.Message = "Logged out successfully";
                response.Status = "Success";
                response.TotalCount = 1;
            }
            catch
            {
                response.Message = "Unable to process";
                response.Status = "Failure";
            }

            return response;
        }

        public async Task<ICommonResponse<object>> UserProfileUpdate(int userId, UserUpdateDto request)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var affected = await _repository.UserProfileUpdateAsync(
                    userId,
                    request.FirstName,
                    request.LastName,
                    request.PhoneNo
                );

                if (affected > 0)
                {
                    response.Message = "Profile updated successfully";
                    response.Status = "Success";
                    response.Model = new { userId };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Message = "Failed to update profile";
                    response.Status = "Failure";
                }
            }
            catch
            {
                response.Message = "Unable to process";
                response.Status = "Failure";
            }

            return response;
        }

        public async Task<ICommonResponse<object>> UserProfilePicUpdate(int userId, IFormFile image)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var url = "sample-image-url"; // replace with blob upload logic

                var affected = await _repository.UserProfilePicUpdateAsync(userId, url);

                if (affected > 0)
                {
                    response.Message = "Profile picture updated successfully";
                    response.Status = "Success";
                    response.Model = new { userId, url };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Message = "Failed to update profile picture";
                    response.Status = "Failure";
                }
            }
            catch
            {
                response.Message = "Unable to process";
                response.Status = "Failure";
            }

            return response;
        }

        public async Task<ICommonResponse<object>> UpdateUserStatus(int companyId, int userId, int currentUserId)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var affected = await _repository.UpdateUserStatusAsync(companyId, userId, true);

                if (affected > 0)
                {
                    response.Message = "User status updated";
                    response.Status = "Success";
                    response.Model = new { userId };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Message = "Unable to update user status";
                    response.Status = "Failure";
                }
            }
            catch
            {
                response.Message = "Unable to process";
                response.Status = "Failure";
            }

            return response;
        }

        public async Task<ICommonResponse<object>> GetUserStatus(int userId)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var status = await _repository.GetUserStatusAsync(userId);

                response.Message = "Successfully retrieved";
                response.Status = "Success";
                response.Model = new { IsActive = status };
                response.TotalCount = 1;
            }
            catch
            {
                response.Message = "Unable to process";
                response.Status = "Failure";
            }

            return response;
        }

        public async Task<ICommonResponse<UserDto>> GetUser(int companyId, int userId)
        {
            using ICommonResponse<UserDto> response = new CommonResponse<UserDto>();

            try
            {
                var user = await _repository.GetUserAsync(userId);
                var role = await _roleRepository.GetRoleAsync(companyId, user.RoleId);
                int remainingDays = 0;
                if (user.TrialPeriods > 0)
                {
                    DateTime trialEndDate = user.CreatedOn.AddDays((double)user.TrialPeriods);
                    remainingDays = (trialEndDate - DateTime.Now).Days;
                }

                var result = new UserDto
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                    PhoneNo = user.PhoneNo,
                    ProfilePic = user.ProfilePic,
                    RoleId = user.RoleId,
                    RoleName = role?.Name,
                    IsTrial = user.IsTrial,
                    TrialPeriodsReminderInDays = remainingDays
                };

                if (user != null)
                {
                    response.Message = "Successfully retrieved";
                    response.Status = "Success";
                    response.Model = result;
                    response.TotalCount = 1;
                }
                else
                {
                    response.Message = "User not found";
                    response.Status = "Failure";
                }
            }
            catch
            {
                response.Message = "Unable to process";
                response.Status = "Failure";
            }

            return response;
        }

        public async Task<ICommonResponse<List<UserDto>>> GetUserList(int companyId, int? branchId, Filter filter)
        {
            using ICommonResponse<List<UserDto>> response = new CommonResponse<List<UserDto>>();

            try
            {
                var userList = await _repository.GetUserListAsync(companyId, branchId, filter);

                if (userList == null || !userList.Any())
                {
                    response.Message = "No users found";
                    response.Status = "Success";
                    response.Model = new List<UserDto>();
                    response.TotalCount = 0;
                    return response;
                }

                var result = new List<UserDto>();

                foreach (var user in userList)
                {
                    // Get role for each user
                    var role = await _roleRepository.GetRoleAsync(companyId, user.RoleId);

                    // Calculate remaining trial days
                    int remainingDays = 0;
                    if (user.IsTrial == true && user.TrialPeriods > 0)
                    {
                        DateTime trialEndDate = user.CreatedOn.AddDays((double)user.TrialPeriods);
                        remainingDays = (trialEndDate - DateTime.Now).Days;
                    }

                    result.Add(new UserDto
                    {
                        Id = user.Id,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        Email = user.Email,
                        PhoneNo = user.PhoneNo,
                        ProfilePic = user.ProfilePic,
                        RoleId = user.RoleId,
                        RoleName = role?.Name,
                        IsTrial = user.IsTrial,
                        TrialPeriodsReminderInDays = remainingDays
                    });
                }

                response.Message = "Successfully retrieved";
                response.Status = "Success";
                response.Model = result;
                response.TotalCount = result.Count;
            }
            catch
            {
                response.Message = "Unable to process";
                response.Status = "Failure";
            }

            return response;
        }


        public async Task<ICommonResponse<object>> GenerateReferralCode(int companyId, int userId, string Email)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var referralCode = CommonHelper.GenerateVerificationCode(10);
                var request = new UserReferralCode
                {
                    CreatedBy = userId,
                    Email = Email,
                    ReferralCode = referralCode,
                    IsUsed = false,
                    CreatedOn = DateTime.UtcNow,
                    CompanyId = companyId,
                    IsActive = true,
                    Points = 200
                };
                var id = await _repositoryUserReferral.CreateAsync(request);
                if (id > 0)
                {
                    var subject = "Your Referral Code";
                    var body = $"Hello,\n\nThank you for your interest! Your referral code is: {referralCode}\n\nUse this code to complete your registration.\n\nBest regards,\nTeam";
                    await CommonHelper.SendVerificationEmailAsync(Email, body, subject);

                    response.Message = "Referral Code sent successfully";
                    response.Status = "Success";
                    response.TotalCount = 1;
                    return response;
                }
                else
                {
                    response.Message = "Unable to Process!";
                    response.Status = "Failure";
                }
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Status = "Failure";
            }

            return response;
        }

        public async Task<ICommonResponse<object>> ResendVerifyCode(string phoneOrEmail)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var user = await _repository.UserByLoginIdAsync(phoneOrEmail);
                if (user == null)
                {
                    response.Message = "User not found!";
                    response.Status = "Failure";
                    return response;

                }
                if (user.IsVerified)
                {
                    response.Message = "User already verified!";
                    response.Status = "Failure";
                    return response;

                }
                var subject = "Your Verification Code";
                var body = $"Your verification code is: {user.VerificationCode}";
                await CommonHelper.SendVerificationEmailAsync(user.Email, body, subject);

                response.Message = "verification code sent successfully";
                response.Status = "Success";
                response.TotalCount = 1;
                return response;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Status = "Failure";
            }

            return response;
        }

        public static bool IsEmail(string value)
        {
            try
            {
                var mail = new MailAddress(value);
                return true;
            }
            catch
            {
                return false;
            }
        }

    }
}
