using Account_Data.Model;
using Account_Service.Extensions;
using Account_Service.Interface;
using Account_Service.Models.Dtos;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Account_API.Controllers
{
    public class DeliveryChallanController : BaseDataController
    {
        private readonly IDeliveryChallanService _service;

        public DeliveryChallanController(IDeliveryChallanService service)
        {
            _service = service;
        }

        // ============================
        // CREATE DELIVERY CHALLAN
        // ============================
        [HttpPost]
        public async Task<IActionResult> CreateDeliveryChallan([FromBody] DeliveryChallanRequestDto request)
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
            var token = HttpContext.User.GetTokenInfo();

            var result = await _service.GetByIdAsync(token.CompanyId, id);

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
            var token = HttpContext.User.GetTokenInfo();

            var result = await _service.GetListAsync(token.CompanyId, token.BranchId, filter);

            return Ok(result);
        }

        // ============================
        // UPDATE DELIVERY CHALLAN
        // ============================
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] DeliveryChallanRequestDto request)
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
