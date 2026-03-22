using Account_Data.Model;
using Account_Service.Extensions;
using Account_Service.Interface;
using Account_Service.Models.Dtos;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Account_API.Controllers
{
    public class SupportTicketController : BaseDataController
    {
        private readonly ISupportTicketService _service;
        public SupportTicketController(ISupportTicketService service)
        {
            _service = service;
        }

        [HttpPost]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> Create([FromBody] SupportTicketRequestDto req)
        {
            var response = await _service.Create(req, HttpContext.User.GetTokenInfo());
            return Ok(response.Status.ToResult(response.Message));
        }

        [HttpPut("{id}")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] SupportTicketRequestDto req)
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

        [HttpPost("comment")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> CreateComment([FromBody] SupportTicketCommentRequestDto req)
        {
            var response = await _service.CreateCommentAsync(req, HttpContext.User.GetTokenInfo());
            return Ok(response.Status.ToResult(response.Message));
        }

        [HttpPost("attachment")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> CreateAttachment([FromBody] SupportTicketAttachmentRequestDto req)
        {
            var response = await _service.CreateAttachmentAsync(req, HttpContext.User.GetTokenInfo());
            return Ok(response.Status.ToResult(response.Message));
        }

        [HttpDelete("comment/{id}")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> DeleteComment([FromRoute] int id)
        {
            var response = await _service.DeleteCommentAsync(id, HttpContext.User.GetTokenInfo());
            return Ok(response.Status.ToResult(response.Message));
        }

        [HttpDelete("attachment/{id}")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> DeleteAttachment([FromRoute] int id)
        {
            var response = await _service.DeleteAttachmentAsync(id, HttpContext.User.GetTokenInfo());
            return Ok(response.Status.ToResult(response.Message));
        }
    }
}
