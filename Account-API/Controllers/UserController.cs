using Account_Service.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using Account_Service.Models.Dtos;
using Account_Service.Extensions;
using System.ComponentModel.DataAnnotations;
using Account_Data.Model;

namespace Account_API.Controllers
{
    public class UserController : BaseDataController
    {
        private readonly IUserService _service;
        private readonly ICompanyUserService _serviceCompanyUser;
        private readonly IUserPermissionService _serviceCompanyPermission;
        private readonly IActivityService _serviceActivity;
        private readonly ICompanyService _companyService;
        public UserController(IUserService service, 
            ICompanyUserService serviceCompanyUser,
            IUserPermissionService serviceCompanyPermission,
            IActivityService serviceActivity,
            ICompanyService companyService)
        {
            _service = service;
            _serviceCompanyUser = serviceCompanyUser;
            _serviceCompanyPermission = serviceCompanyPermission;
            _serviceActivity = serviceActivity;
            _companyService = companyService;
        }

        [AllowAnonymous]
        [HttpPost("register")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> Register([FromBody] NewRegisterDto register)
        {
            //(var company, int id) = await _companyService.Create(new CreateCompanyDto(), 0, true);
            var response = await _service.NewRegister(register);
            return Ok(response.Status.ToResult(response.Message));
        }

        [AllowAnonymous]
        [HttpPost("trial-register")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> TrialRegister([FromBody] RegisterDto register)
        {
            var response = await _service.Register(register, 0,1,0,true, register.ReferralCode);
            return Ok(response.Status.ToResult(response.Message));
        }

        [AllowAnonymous]
        [HttpPost("resend-verify-code")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> ResendVerifyCode([FromQuery] string phoneOrEmail)
        {
            var response = await _service.ResendVerifyCode(phoneOrEmail);
            return Ok(response.Status.ToResult(response.Message));
        }

        [AllowAnonymous]
        [HttpPost("login")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> Authenticate([FromBody] AuthenticateDto auth)
        {
            var response = await _service.Authenticate(auth);
            return Ok(response.Model.ToResult(response.Status, response.TotalCount, response.Message));
        }

        //[AllowAnonymous]
        //[HttpPost("forgotpassword")]
        //[ProducesResponseType((int)HttpStatusCode.Forbidden)]
        //[ProducesResponseType((int)HttpStatusCode.OK)]
        //public async Task<IActionResult> ForgotPassword([FromHeader] string email)
        //{
        //    using ICommonResponse<object> response = await _repo.ForgotPassword(email);
        //    return Ok(response.Status.ToResult(response.Message));
        //}
        //[HttpPost("changepassword")]
        //[ProducesResponseType((int)HttpStatusCode.Forbidden)]
        //[ProducesResponseType((int)HttpStatusCode.OK)]
        //public async Task<IActionResult> ChangePassword([FromHeader] string password)
        //{
        //    using ICommonResponse<object> response = await _repo.ChangePassword(HttpContext.User.GetTokenInfo().UserId, password);
        //    return Ok(response.Status.ToResult(response.Message));
        //}
        //[AllowAnonymous]
        //[HttpPost("refreshtoken")]
        //[ProducesResponseType((int)HttpStatusCode.Forbidden)]
        //[ProducesResponseType((int)HttpStatusCode.OK)]
        //public async Task<IActionResult> RefreshToken([FromHeader] string RefreshToken)
        //{
        //    using ICommonResponse<AuthenticatedUserDto> response = await _repo.RefreshToken(RefreshToken);
        //    return Ok(response.Model.ToResult(response.Status, response.TotalCount, response.Message));
        //}
        //[HttpPost("logout")]
        //[ProducesResponseType((int)HttpStatusCode.Forbidden)]
        //[ProducesResponseType((int)HttpStatusCode.OK)]
        //public async Task<IActionResult> Logout([FromHeader] string RefreshToken)
        //{
        //    using ICommonResponse<AuthenticatedUserDto> response = await _repo.Logout(RefreshToken);
        //    return Ok(response.Status.ToResult(response.Message));
        //}

        [HttpPost("add-user")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> NewUser([FromBody] RegisterDto register)
        {
            var response = await _service.AddUser(register, HttpContext.User.GetTokenInfo());
            return Ok(response.Status.ToResult(response.Message));
        }


        [HttpGet("{id}")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetUser([FromRoute] int id)
        {
            var response = await _service.GetUser(HttpContext.User.GetTokenInfo().CompanyId, id);
            return Ok(response.Model.ToResult(response.Status, response.TotalCount, response.Message));
        }

        [HttpPost("list")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetUserList([FromBody] Filter filter)
        {
            var response = await _service.GetUserList(HttpContext.User.GetTokenInfo().CompanyId, HttpContext.User.GetTokenInfo().BranchId, filter);
            return Ok(response.Model.ToResult(response.Status, response.TotalCount, response.Message));
        }

        [AllowAnonymous]
        [HttpPut("code-verify")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> UserCodeVerify([FromQuery, Required] string phoneOrEmail, [FromQuery, Required] string verificationCode)
        {
            using ICommonResponse<object> response = await _service.Verify(verificationCode, phoneOrEmail);
            return Ok(response.Status.ToResult(response.Message));
        }

        [HttpPost("generate-referral-code")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> GenerateReferralCode([FromQuery, Required] string email)
        {
            using ICommonResponse<object> response = await _service.GenerateReferralCode(HttpContext.User.GetTokenInfo().CompanyId, HttpContext.User.GetTokenInfo().UserId, email);
            return Ok(response.Status.ToResult(response.Message));
        }

        //[HttpPut]
        //[ProducesResponseType((int)HttpStatusCode.Forbidden)]
        //[ProducesResponseType((int)HttpStatusCode.OK)]
        //public async Task<IActionResult> Updateuserprofile([FromBody] UserUpdateDto request)
        //{
        //    using ICommonResponse<object> response = await _repo.UserProfileUpdate(HttpContext.User.GetTokenInfo().UserId, request);
        //    return Ok(response.Status.ToResult(response.Message));
        //}

        //[HttpPut("profilepic")]
        //[ProducesResponseType((int)HttpStatusCode.Forbidden)]
        //[ProducesResponseType((int)HttpStatusCode.OK)]
        //public async Task<IActionResult> PutProfilePic([FromForm] IFormFile image)
        //{
        //    using ICommonResponse<object> response = await _repo.UserProfilePicUpdate(HttpContext.User.GetTokenInfo().UserId, image);
        //    return Ok(response);
        //}

        //[HttpPatch("{id}/status")]
        //[ProducesResponseType((int)HttpStatusCode.Forbidden)]
        //[ProducesResponseType((int)HttpStatusCode.OK)]
        //public async Task<IActionResult> UpdateUserStatus([FromHeader] int companyId, [FromRoute] int id)
        //{
        //    TokenInfo tokenInfo = HttpContext.User.GetTokenInfo();
        //    using ICommonResponse<object> response = await _repo.UpdateUserStatus(companyId, id, tokenInfo.UserId);
        //    return Ok(response.Status.ToResult(response.Message)); 
        //}
    }
}
