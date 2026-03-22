using Account_Service.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using Account_Service.Models.Dtos;
using Account_Service.Extensions;
using Account_Data.Model;

namespace Account_API.Controllers
{
    public class CompanyController : BaseDataController
    {
        private readonly ICompanyService _service;
        public CompanyController(ICompanyService service)
        {
            _service = service;
        }
        [HttpPost]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> Create([FromBody] CreateCompanyDto companyDto)
        {
            (var response, int id) = await _service.Create(companyDto, HttpContext.User.GetTokenInfo().UserId);
            return Ok(response.Status.ToResult(response.Message));
        }

        [HttpPut("{companyId}")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> Update([FromRoute] int companyId, [FromBody] CreateCompanyDto companyDto)
        {
            var response = await _service.Update(companyDto, companyId, HttpContext.User.GetTokenInfo());
            return Ok(response.Status.ToResult(response.Message));
        }

        [HttpGet("{companyId}")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetCompany([FromRoute] int companyId)
        {
            var response = await _service.GetCompany(companyId);
            return Ok(response.Model.ToResult(response.Status, response.TotalCount, response.Message));
        }

        [HttpPost("list")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetCompanyList([FromBody] Filter filter)
        {
            var response = await _service.GetCompanyList(filter);
            return Ok(response.Model.ToResult(response.Status, response.TotalCount, response.Message));
        }

    }
}
