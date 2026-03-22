using Account_Service.Extensions;
using Account_Service.Interface;
using Account_Service.Models.Dtos;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Account_API.Controllers
{
    public class AddressController : BaseDataController
    {
        private readonly IAddressService _service;
        public AddressController(IAddressService service)
        {
            _service = service;
        }
        [HttpPost]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> Create([FromBody] CreateAddressDto request)
        {
            var response = await _service.Create(request, HttpContext.User.GetTokenInfo());
            return Ok(response.Status.ToResult(response.Message));
        }

        [HttpPut("{id}")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] CreateAddressDto request)
        {
            var response = await _service.Update(request, id, HttpContext.User.GetTokenInfo());
            return Ok(response.Status.ToResult(response.Message));
        }

        [HttpGet("{id}")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAddress([FromRoute] int id)
        {
            var response = await _service.GetAddress(id, HttpContext.User.GetTokenInfo().CompanyId);
            return Ok(response.Model.ToResult(response.Status, response.TotalCount, response.Message));
        }

        [HttpGet("list")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAddressList()
        {
            var response = await _service.GetAddressList(HttpContext.User.GetTokenInfo().CompanyId);
            return Ok(response.Model.ToResult(response.Status, response.TotalCount, response.Message));
        }
    }
}
