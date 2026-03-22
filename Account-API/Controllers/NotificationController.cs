using Account_Service.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using Account_Service.Models.Dtos;
using Account_Service.Extensions;
using Account_Data.Model;

namespace Account_API.Controllers
{
    public class NotificationController : BaseDataController
    {
        private readonly INotificationService _service;

        public NotificationController(INotificationService ervice)
        {
            _service = ervice;
        }

        [HttpPost]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> Create([FromBody] NotificationRequest req)
        {
            var response = await _service.Create(req, HttpContext.User.GetTokenInfo());
            return Ok(response.Status.ToResult(response.Message));
        }

        [HttpPut("{id}")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] NotificationRequest req)
        {
            var response = await _service.Update(id, req, HttpContext.User.GetTokenInfo());
            return Ok(response.Status.ToResult(response.Message));
        }

        [HttpGet("{id}")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> Get([FromRoute] int id)
        {
            var response = await _service.Get(id, HttpContext.User.GetTokenInfo().CompanyId);
            return Ok(response.Model.ToResult(response.Status, response.TotalCount, response.Message));
        }

        [HttpPost("list")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetList([FromBody] Filter filter)
        {
            var user = HttpContext.User.GetTokenInfo();
            var response = await _service.GetList(user.CompanyId, user.BranchId, filter);
            return Ok(response.Model.ToResult(response.Status, response.TotalCount, response.Message));
        }

        [HttpPost("notification-type/list")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetNotificationTypeList([FromBody] Filter filter)
        {
            var user = HttpContext.User.GetTokenInfo();
            var response = await _service.GetNotificationTypeList(user.CompanyId, user.BranchId, filter);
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
