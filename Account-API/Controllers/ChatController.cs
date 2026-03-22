using Account_Data.Model;
using Account_Service.Extensions;
using Account_Service.Interface;
using Account_Service.Models.Dtos;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace Account_API.Controllers
{
    public class ChatController : BaseDataController
    {
        private readonly IChatService _service;
        public ChatController(IChatService service)
        {
            _service = service;
        }

        [HttpPost]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> Create([FromBody] ChatRequestDto req)
        {
            var response = await _service.Create(req, HttpContext.User.GetTokenInfo());
            return Ok(response.Status.ToResult(response.Message));
        }

        [HttpGet]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> Get([FromRoute, Required] int userId, [FromBody] Filter filter)
        {
            var response = await _service.GetList(userId, HttpContext.User.GetTokenInfo(), filter);
            return Ok(response.Model.ToResult(response.Status, response.TotalCount, response.Message));
        }
    }
}
