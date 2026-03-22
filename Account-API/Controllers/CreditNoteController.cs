using Account_Data.Model;
using Account_Service.Extensions;
using Account_Service.Interface;
using Account_Service.Models.Dtos;
using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Account_API.Controllers
{
    public class CreditNoteController : BaseDataController
    {
        private readonly ICreditNoteService _service;

        public CreditNoteController(ICreditNoteService service)
        {
            _service = service;
        }

        // ============================
        // CREATE CREDIT NOTE
        // ============================
        [HttpPost]
        public async Task<IActionResult> CreateCreditNote([FromBody] CreditNoteRequestDto request)
        {
            var result = await _service.CreateAsync(request, HttpContext.User.GetTokenInfo());
            return Ok(result);
        }

        // ============================
        // GET BY ID
        // ============================
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _service.GetByIdAsync(HttpContext.User.GetTokenInfo().CompanyId, id);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        // ============================
        // GET ALL
        // ============================
        [HttpPost("list")]
        public async Task<IActionResult> GetAll([FromBody] Filter filter)
        {
            var result = await _service.GetAllAsync(HttpContext.User.GetTokenInfo().CompanyId, HttpContext.User.GetTokenInfo().BranchId, filter);
            return Ok(result);
        }

        // ============================
        // UPDATE CREDIT NOTE
        // ============================
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreditNoteRequestDto request)
        {
            var result = await _service.UpdateAsync(request, id, HttpContext.User.GetTokenInfo());
            if (result == null)
                return NotFound();

            return Ok(result);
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
