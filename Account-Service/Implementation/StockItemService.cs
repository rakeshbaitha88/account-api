using Account_Data.Entities;
using Account_Repository.Interface;
using Account_Service.Interface;
using Account_Service.Models.Dtos;
using Account_Service.Models;
using Account_Data.Model;

namespace Account_Service.Implementation
{
    public class StockItemService : IStockItemService
    {
        private readonly IStockItemRepository _repository;

        public StockItemService(IStockItemRepository repository)
        {
            _repository = repository;
        }

        // ============================
        // CREATE
        // ============================
        public async Task<ICommonResponse<object>> Create(StockItemRequestDto requestDto, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var entity = new StockItem
                {
                    StockType = requestDto.StockType,
                    Name = requestDto.Name,
                    Under = requestDto.Under,
                    Unit = requestDto.Unit,
                    SecondaryUnit = requestDto.SecondaryUnit,
                    ConversionRates = requestDto.ConversionRates,
                    HSNCode = requestDto.HSNCode,
                    Barcode = requestDto.Barcode,
                    SKUGoodsCode = requestDto.SKUGoodsCode,
                    OpeningStockQty = requestDto.OpeningStockQty,
                    OpeningStockValue = requestDto.OpeningStockValue,
                    MRP = requestDto.MRP,
                    PurchasePrice = requestDto.PurchasePrice,
                    SalesPrice = requestDto.SalesPrice,
                    GSTRate = requestDto.GSTRate,
                    Type = requestDto.Type,
                    Cess = requestDto.Cess,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    CreatedBy = token.UserId,
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true
                };

                var id = await _repository.CreateAsync(entity);

                if (id > 0)
                {
                    response.Message = "Created successfully";
                    response.Status = "Success";
                    response.Model = new { Id = id };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Message = "Failed to create";
                    response.Status = "Failure";
                }
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Status = "Failure";
            }

            return response;
        }

        // ============================
        // UPDATE
        // ============================
        public async Task<ICommonResponse<object>> Update(int id, StockItemRequestDto requestDto, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var entity = new StockItem
                {
                    Id = id,
                    StockType = requestDto.StockType,
                    Name = requestDto.Name,
                    Under = requestDto.Under,
                    Unit = requestDto.Unit,
                    SecondaryUnit = requestDto.SecondaryUnit,
                    ConversionRates = requestDto.ConversionRates,
                    HSNCode = requestDto.HSNCode,
                    Barcode = requestDto.Barcode,
                    SKUGoodsCode = requestDto.SKUGoodsCode,
                    OpeningStockQty = requestDto.OpeningStockQty,
                    OpeningStockValue = requestDto.OpeningStockValue,
                    MRP = requestDto.MRP,
                    PurchasePrice = requestDto.PurchasePrice,
                    SalesPrice = requestDto.SalesPrice,
                    GSTRate = requestDto.GSTRate,
                    Type = requestDto.Type,
                    Cess = requestDto.Cess,
                    ModifiedBy = token.UserId,
                    ModifiedOn = DateTime.UtcNow
                };

                var affected = await _repository.UpdateAsync(entity);

                if (affected > 0)
                {
                    response.Message = "Updated successfully";
                    response.Status = "Success";
                    response.Model = new { Id = id };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Message = "Failed to update";
                    response.Status = "Failure";
                }
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Status = "Failure";
            }

            return response;
        }

        // ============================
        // GET BY ID
        // ============================
        public async Task<ICommonResponse<StockItemDto>> Get(int id, int companyId)
        {
            using ICommonResponse<StockItemDto> response = new CommonResponse<StockItemDto>();
            response.TotalCount = 0;

            try
            {
                var entity = await _repository.GetByIdAsync(id);

                if (entity != null)
                {
                    response.Message = "Successfully retrieved";
                    response.Status = "Success";

                    response.Model = new StockItemDto
                    {
                        Id = entity.Id,
                        StockType = entity.StockType,
                        Name = entity.Name,
                        Under = entity.Under,
                        Unit = entity.Unit,
                        SecondaryUnit = entity.SecondaryUnit,
                        ConversionRates = entity.ConversionRates,
                        HSNCode = entity.HSNCode,
                        Barcode = entity.Barcode,
                        SKUGoodsCode = entity.SKUGoodsCode,
                        OpeningStockQty = entity.OpeningStockQty,
                        OpeningStockValue = entity.OpeningStockValue,
                        MRP = entity.MRP,
                        PurchasePrice = entity.PurchasePrice,
                        SalesPrice = entity.SalesPrice,
                        GSTRate = entity.GSTRate,
                        Type = entity.Type,
                        Cess = entity.Cess
                    };

                    response.TotalCount = 1;
                }
                else
                {
                    response.Message = "Record not found";
                    response.Status = "Failure";
                }
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Status = "Failure";
            }

            return response;
        }

        // ============================
        // GET LIST
        // ============================
        public async Task<ICommonResponse<IEnumerable<StockItemDto>>> GetList(int companyId, int? branchId, Filter filter)
        {
            using ICommonResponse<IEnumerable<StockItemDto>> response = new CommonResponse<IEnumerable<StockItemDto>>();
            response.TotalCount = 0;

            try
            {
                var entities = await _repository.GetAllAsync(companyId, branchId, filter);

                if (entities != null && entities.Any())
                {
                    response.Message = "Successfully retrieved";
                    response.Status = "Success";

                    response.Model = entities.Select(x => new StockItemDto
                    {
                        Id = x.Id,
                        StockType = x.StockType,
                        Name = x.Name,
                        Under = x.Under,
                        Unit = x.Unit,
                        SecondaryUnit = x.SecondaryUnit,
                        ConversionRates = x.ConversionRates,
                        HSNCode = x.HSNCode,
                        Barcode = x.Barcode,
                        SKUGoodsCode = x.SKUGoodsCode,
                        OpeningStockQty = x.OpeningStockQty,
                        OpeningStockValue = x.OpeningStockValue,
                        MRP = x.MRP,
                        PurchasePrice = x.PurchasePrice,
                        SalesPrice = x.SalesPrice,
                        GSTRate = x.GSTRate,
                        Type = x.Type,
                        Cess = x.Cess
                    });

                    response.TotalCount = entities.Count();
                }
                else
                {
                    response.Message = "No records found";
                    response.Status = "Failure";
                }
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Status = "Failure";
            }

            return response;
        }

        public async Task<ICommonResponse<int>> Delete(int id, TokenInfo token)
        {
            using ICommonResponse<int> response = new CommonResponse<int>();
            response.TotalCount = 0;

            try
            {
                await _repository.Delete(id, token.CompanyId, token.UserId);

                response.Message = "Successfully deleted";
                response.Status = "Success";
            }
            catch
            {
                response.Message = "Unable to process";
                response.Status = "Failure";
            }

            return response;
        }
    }
}
