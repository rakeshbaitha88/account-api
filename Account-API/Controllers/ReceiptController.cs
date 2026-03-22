using Account_Data.Model;
using Account_Service.Extensions;
using Account_Service.Interface;
using Account_Service.Models.Dtos;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Account_API.Controllers
{
    public class ReceiptController : BaseDataController
    {
        private readonly IReceiptService _service;

        public ReceiptController(IReceiptService service)
        {
            _service = service;
        }

        // ============================
        // CREATE Expense
        // ============================
        [HttpPost("single-entry")]
        public async Task<IActionResult> CreateReceiptSingleEntry([FromBody] ReceiptSingleEntryRequestDto request)
        {
            var result = await _service.CreateSingleEntryAsync(request, HttpContext.User.GetTokenInfo());
            return Ok(result);
        }

        // ============================
        // UPDATE Expense
        // ============================
        [HttpPut("single-entry/{id}")]
        public async Task<IActionResult> UpdateReceiptSingleEntry(int id, [FromBody] ReceiptSingleEntryRequestDto request)
        {
            var result = await _service.UpdateSingleEntryAsync(request, id, HttpContext.User.GetTokenInfo());

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        // ============================
        // GET BY ID
        // ============================
        [HttpGet("single-entry/{id}")]
        public async Task<IActionResult> GetReceiptSingleEntry(int id)
        {
            var token = HttpContext.User.GetTokenInfo();

            var result = await _service.GetByIdSingleEntryAsync(token.CompanyId, id);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        // ============================
        // GET ALL
        // ============================
        [HttpPost("single-entry/list")]
        public async Task<IActionResult> GetAllReceiptSingleEntry([FromBody] Filter filter)
        {
            var token = HttpContext.User.GetTokenInfo();

            var result = await _service.GetListSingleEntryAsync(token.CompanyId, token.BranchId, filter);

            return Ok(result);
        }

        // ============================
        // CREATE Expense
        // ============================
        [HttpPost("double-entry")]
        public async Task<IActionResult> CreateDoubleReceiptEntry([FromBody] ReceiptDoubleEntryRequestDto request)
        {
            var result = await _service.CreateDoubleEntryAsync(request, HttpContext.User.GetTokenInfo());
            return Ok(result);
        }

        // ============================
        // UPDATE Expense
        // ============================
        [HttpPut("double-entry/{id}")]
        public async Task<IActionResult> UpdateDoubleReceiptEntry(int id, [FromBody] ReceiptDoubleEntryRequestDto request)
        {
            var result = await _service.UpdateDoubleEntryAsync(request, id, HttpContext.User.GetTokenInfo());

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        // ============================
        // GET BY ID
        // ============================
        [HttpGet("double-entry/{id}")]
        public async Task<IActionResult> GetDoubleReceiptEntry(int id)
        {
            var token = HttpContext.User.GetTokenInfo();

            var result = await _service.GetByIdDoubleEntryAsync(token.CompanyId, id);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        // ============================
        // GET ALL
        // ============================
        [HttpPost("double-entry/list")]
        public async Task<IActionResult> GetAllDoubleReceiptEntry([FromBody] Filter filter)
        {
            var token = HttpContext.User.GetTokenInfo();

            var result = await _service.GetListDoubleEntryAsync(token.CompanyId, token.BranchId, filter);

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
