using Account_Data.Model;
using Account_Service.Extensions;
using Account_Service.Interface;
using Account_Service.Models.Dtos;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Account_API.Controllers
{
    public class LookupController : BaseDataController
    {
        private readonly ILookupService _service;

        public LookupController(ILookupService service)
        {
            _service = service;
        }

        [HttpPost("stock-type")]
        public async Task<IActionResult> CreateStockType([FromBody] StockTypeDto request)
        {
            var result = await _service.CreateStockTypeAsync(request, HttpContext.User.GetTokenInfo());
            return Ok(result);
        }

        [HttpPut("stock-type/{id}")]
        public async Task<IActionResult> UpdateStockType(int id, [FromBody] StockTypeDto request)
        {
            var result = await _service.UpdateStockTypeAsync(request, id, HttpContext.User.GetTokenInfo());

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet("stock-type/{id}")]
        public async Task<IActionResult> GetStockType(int id)
        {
            var token = HttpContext.User.GetTokenInfo();

            var result = await _service.GetByIdStockTypeAsync(token.CompanyId, id);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpPost("stock-type/list")]
        public async Task<IActionResult> GetAllStockType([FromBody] Filter filter)
        {
            var token = HttpContext.User.GetTokenInfo();

            var result = await _service.GetListStockTypeAsync(token.CompanyId, token.BranchId, filter);

            return Ok(result);
        }

        [HttpDelete("stock-type/{id}")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> DeleteStockType([FromRoute] int id)
        {
            var response = await _service.DeleteStockType(id, HttpContext.User.GetTokenInfo());
            return Ok(response.Model.ToResult(response.Status, response.TotalCount, response.Message));
        }



        [HttpPost("purchase-type")]
        public async Task<IActionResult> CreatePurchaseType([FromBody] PurchaseTypeDto request)
        {
            var result = await _service.CreatePurchaseTypeAsync(request, HttpContext.User.GetTokenInfo());
            return Ok(result);
        }

        [HttpPut("purchase-type/{id}")]
        public async Task<IActionResult> UpdatePurchaseType(int id, [FromBody] PurchaseTypeDto request)
        {
            var result = await _service.UpdatePurchaseTypeAsync(request, id, HttpContext.User.GetTokenInfo());

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet("purchase-type/{id}")]
        public async Task<IActionResult> GetPurchaseType(int id)
        {
            var token = HttpContext.User.GetTokenInfo();

            var result = await _service.GetByIdPurchaseTypeAsync(token.CompanyId, id);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpPost("purchase-type/list")]
        public async Task<IActionResult> GetAllPurchaseType([FromBody] Filter filter)
        {
            var token = HttpContext.User.GetTokenInfo();

            var result = await _service.GetListPurchaseTypeAsync(token.CompanyId, token.BranchId, filter);

            return Ok(result);
        }

        [HttpDelete("purchase-type/{id}")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> DeletePurchaseType([FromRoute] int id)
        {
            var response = await _service.DeletePurchaseType(id, HttpContext.User.GetTokenInfo());
            return Ok(response.Model.ToResult(response.Status, response.TotalCount, response.Message));
        }

        [HttpGet("product-type")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetProductType()
        {
            var response = await _service.GetListProductTypeAsync();
            return Ok(response.Model.ToResult(response.Status, response.TotalCount, response.Message));
        }

        [HttpGet("category-type")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetCategoryType()
        {
            var response = await _service.GetListCategoryTypeAsync();
            return Ok(response.Model.ToResult(response.Status, response.TotalCount, response.Message));
        }



        [HttpPost("category")]
        public async Task<IActionResult> CreateCategory([FromBody] CategoryDto request)
        {
            var result = await _service.CreateCategoryAsync(request, HttpContext.User.GetTokenInfo());
            return Ok(result);
        }

        [HttpPut("category/{id}")]
        public async Task<IActionResult> UpdateCategoryType(int id, [FromBody] CategoryDto request)
        {
            var result = await _service.UpdateCategoryAsync(request, id, HttpContext.User.GetTokenInfo());

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet("category/{id}")]
        public async Task<IActionResult> GetCategory(int id)
        {
            var token = HttpContext.User.GetTokenInfo();

            var result = await _service.GetByIdCategoryAsync(token.CompanyId, id);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpPost("category/list")]
        public async Task<IActionResult> GetAllCategory([FromBody] Filter filter)
        {
            var token = HttpContext.User.GetTokenInfo();

            var result = await _service.GetListCategoryAsync(token.CompanyId, token.BranchId, filter);

            return Ok(result);
        }

        [HttpDelete("category/{id}")]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> DeleteCategory([FromRoute] int id)
        {
            var response = await _service.DeleteCategory(id, HttpContext.User.GetTokenInfo());
            return Ok(response.Model.ToResult(response.Status, response.TotalCount, response.Message));
        }
    }
}
