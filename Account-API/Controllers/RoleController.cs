using Account_Service.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using Account_Service.Models.Dtos;
using Account_Service.Extensions;
using Account_Data.Model;

namespace Account_API.Controllers
{
    public class RoleController : BaseDataController
    {
        private readonly IRoleService _service;
        public RoleController(IRoleService service)
        {
            _service = service;
        }

        [HttpPost]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> Create([FromBody] CreateRoleDto roleDto)
        {
            var response = await _service.Create(roleDto, HttpContext.User.GetTokenInfo());
            return Ok(response.Status.ToResult(response.Message));
        }
        [HttpPut("{roleId}")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> Update([FromRoute] int roleId, [FromBody] CreateRoleDto roleDto)
        {
            var response = await _service.Update(roleDto, roleId, HttpContext.User.GetTokenInfo());
            return Ok(response.Status.ToResult(response.Message));
        }

        [HttpGet("{roleId}")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetRole([FromRoute] int roleId)
        {
            var response = await _service.GetRole(HttpContext.User.GetTokenInfo().CompanyId, roleId);
            return Ok(response.Model.ToResult(response.Status, response.TotalCount, response.Message));
        }

        [HttpPost("list")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetRoleList([FromBody] Filter filter)
        {
            var response = await _service.GetRoleList(HttpContext.User.GetTokenInfo().CompanyId, filter);
            return Ok(response.Model.ToResult(response.Status, response.TotalCount, response.Message));
        }


        [HttpPost("module-list")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetModuleList([FromBody] Filter filter)
        {
            var response = await _service.GetModuleList(HttpContext.User.GetTokenInfo().CompanyId, filter);
            return Ok(response.Model.ToResult(response.Status, response.TotalCount, response.Message));
        }

        [HttpPost("role-permission")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> RolePermission([FromBody] RoleModulePermissionDto request)
        {
            var response = await _service.RolePermission(request, HttpContext.User.GetTokenInfo());
            return Ok(response.Model.ToResult(response.Status, response.TotalCount, response.Message));
        }

        [HttpDelete("role-permission/{rolePermissionId}")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> DeleteRolePermission([FromRoute] int rolePermissionId)
        {
            var response = await _service.DeleteRolePermission(rolePermissionId, HttpContext.User.GetTokenInfo());
            return Ok(response.Model.ToResult(response.Status, response.TotalCount, response.Message));
        }

        [HttpPost("role-permission/list")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetRolePermission([FromBody] Filter filter)
        {
            var response = await _service.GetRolePermissionList(HttpContext.User.GetTokenInfo().CompanyId, filter);
            return Ok(response.Model.ToResult(response.Status, response.TotalCount, response.Message));
        }

        [HttpDelete("{id}")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var response = await _service.Delete(id, HttpContext.User.GetTokenInfo());
            return Ok(response.Model.ToResult(response.Status, response.TotalCount, response.Message));
        }
    }
}
