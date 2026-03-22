using Account_Data.Entities;
using Account_Service.Interface;
using Account_Service.Models.Dtos;
using Account_Service.Models;
using Account_Repository.Interface;
using Account_Data.Model;

namespace Account_Service.Implementation
{
    public class LookupService : ILookupService
    {
        private readonly ILookupRepository _repository;

        public LookupService(
            ILookupRepository repository)
        {
            _repository = repository;
        }

        // ========================================================
        // CREATE
        // ========================================================
        public async Task<ICommonResponse<object>> CreateStockTypeAsync(StockTypeDto req, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var requestEntity = new StockType
                {
                    Name = req.Name,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    CreatedBy = token.UserId,
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true
                };

                int id = await _repository.CreateStockTypeAsync(requestEntity);

                if (id > 0)
                {
                    response.Status = "Success";
                    response.Message = "Stock Type created successfully";
                    response.Model = new { Id = id };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Status = "Failure";
                    response.Message = "Failed to create expense";
                }
            }
            catch (Exception ex)
            {
                response.Status = "Failure";
                response.Message = ex.Message;
            }

            return response;
        }

        // ========================================================
        // UPDATE
        // ========================================================
        public async Task<ICommonResponse<object>> UpdateStockTypeAsync(StockTypeDto req, int id, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var requestEntity = new StockType
                {
                    Id = id,
                    Name = req.Name,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    ModifiedBy = token.UserId,
                    ModifiedOn = DateTime.UtcNow
                };

                int result = await _repository.UpdateStockTypeAsync(requestEntity);

                if (result > 0)
                {
                    response.Status = "Success";
                    response.Message = "Stock Type updated successfully";
                    response.Model = new { Id = id };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Status = "Failure";
                    response.Message = "Failed to update expense";
                }
            }
            catch (Exception ex)
            {
                response.Status = "Failure";
                response.Message = ex.Message;
            }

            return response;
        }

        // ========================================================
        // GET BY ID
        // ========================================================
        public async Task<ICommonResponse<StockTypeDto>> GetByIdStockTypeAsync(int companyId, int id)
        {
            using ICommonResponse<StockTypeDto> response =
                new CommonResponse<StockTypeDto>();

            response.TotalCount = 0;

            try
            {
                var entity = await _repository.GetByIdStockTypeAsync(companyId, id);

                if (entity == null)
                {
                    response.Status = "Failure";
                    response.Message = "Record not found";
                    return response;
                }

                response.Model = new StockTypeDto
                {
                    Id = entity.Id,
                    Name = entity.Name
                };

                response.Status = "Success";
                response.Message = "Successfully retrieved";
                response.TotalCount = 1;
            }
            catch
            {
                response.Status = "Failure";
                response.Message = "Unable to process";
            }

            return response;
        }

        // ========================================================
        // GET LIST
        // ========================================================
        public async Task<ICommonResponse<IEnumerable<StockTypeDto>>> GetListStockTypeAsync(int companyId, int? branchId, Filter filter)
        {
            using ICommonResponse<IEnumerable<StockTypeDto>> response =
                new CommonResponse<IEnumerable<StockTypeDto>>();

            response.TotalCount = 0;

            try
            {
                var list = await _repository.GetListStockTypeAsync(companyId, branchId, filter);

                if (!list.Any())
                {
                    response.Status = "Failure";
                    response.Message = "No records found";
                    return response;
                }

                var dtoList = list.Select(x => new StockTypeDto
                {
                    Id = x.Id,
                    Name = x.Name
                }).ToList();

                response.Model = dtoList;
                response.TotalCount = dtoList.Count;
                response.Status = "Success";
                response.Message = "Successfully retrieved";
            }
            catch
            {
                response.Status = "Failure";
                response.Message = "Unable to process";
            }

            return response;
        }

        public async Task<ICommonResponse<int>> DeleteStockType(int id, TokenInfo token)
        {
            using ICommonResponse<int> response = new CommonResponse<int>();
            response.TotalCount = 0;

            try
            {
                await _repository.DeleteStockType(id, token.CompanyId, token.UserId);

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



        // ========================================================
        // CREATE
        // ========================================================
        public async Task<ICommonResponse<object>> CreatePurchaseTypeAsync(PurchaseTypeDto req, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var requestEntity = new PurchaseType
                {
                    Name = req.Name,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    CreatedBy = token.UserId,
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true
                };

                int id = await _repository.CreatePurchaseTypeAsync(requestEntity);

                if (id > 0)
                {
                    response.Status = "Success";
                    response.Message = "Purchase Type created successfully";
                    response.Model = new { Id = id };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Status = "Failure";
                    response.Message = "Failed to create expense";
                }
            }
            catch (Exception ex)
            {
                response.Status = "Failure";
                response.Message = ex.Message;
            }

            return response;
        }

        // ========================================================
        // UPDATE
        // ========================================================
        public async Task<ICommonResponse<object>> UpdatePurchaseTypeAsync(PurchaseTypeDto req, int id, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var requestEntity = new PurchaseType
                {
                    Id = id,
                    Name = req.Name,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    ModifiedBy = token.UserId,
                    ModifiedOn = DateTime.UtcNow
                };

                int result = await _repository.UpdatePurchaseTypeAsync(requestEntity);

                if (result > 0)
                {
                    response.Status = "Success";
                    response.Message = "Purchase Type updated successfully";
                    response.Model = new { Id = id };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Status = "Failure";
                    response.Message = "Failed to update expense";
                }
            }
            catch (Exception ex)
            {
                response.Status = "Failure";
                response.Message = ex.Message;
            }

            return response;
        }

        // ========================================================
        // GET BY ID
        // ========================================================
        public async Task<ICommonResponse<PurchaseTypeDto>> GetByIdPurchaseTypeAsync(int companyId, int id)
        {
            using ICommonResponse<PurchaseTypeDto> response =
                new CommonResponse<PurchaseTypeDto>();

            response.TotalCount = 0;

            try
            {
                var entity = await _repository.GetByIdPurchaseTypeAsync(companyId, id);

                if (entity == null)
                {
                    response.Status = "Failure";
                    response.Message = "Record not found";
                    return response;
                }

                response.Model = new PurchaseTypeDto
                {
                    Id = entity.Id,
                    Name = entity.Name
                };

                response.Status = "Success";
                response.Message = "Successfully retrieved";
                response.TotalCount = 1;
            }
            catch
            {
                response.Status = "Failure";
                response.Message = "Unable to process";
            }

            return response;
        }

        // ========================================================
        // GET LIST
        // ========================================================
        public async Task<ICommonResponse<IEnumerable<PurchaseTypeDto>>> GetListPurchaseTypeAsync(int companyId, int? branchId, Filter filter)
        {
            using ICommonResponse<IEnumerable<PurchaseTypeDto>> response =
                new CommonResponse<IEnumerable<PurchaseTypeDto>>();

            response.TotalCount = 0;

            try
            {
                var list = await _repository.GetListPurchaseTypeAsync(companyId, branchId, filter);

                if (!list.Any())
                {
                    response.Status = "Failure";
                    response.Message = "No records found";
                    return response;
                }

                var dtoList = list.Select(x => new PurchaseTypeDto
                {
                    Id = x.Id,
                    Name = x.Name
                }).ToList();

                response.Model = dtoList;
                response.TotalCount = dtoList.Count;
                response.Status = "Success";
                response.Message = "Successfully retrieved";
            }
            catch
            {
                response.Status = "Failure";
                response.Message = "Unable to process";
            }

            return response;
        }

        public async Task<ICommonResponse<int>> DeletePurchaseType(int id, TokenInfo token)
        {
            using ICommonResponse<int> response = new CommonResponse<int>();
            response.TotalCount = 0;

            try
            {
                await _repository.DeletePurchaseType(id, token.CompanyId, token.UserId);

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

        public async Task<ICommonResponse<IEnumerable<ProductTypeDto>>> GetListProductTypeAsync()
        {
            using ICommonResponse<IEnumerable<ProductTypeDto>> response =
                new CommonResponse<IEnumerable<ProductTypeDto>>();

            response.TotalCount = 0;

            try
            {
                var list = new List<ProductTypeDto>() {
                new ProductTypeDto { Id = 1, Name = "Product" },
                new ProductTypeDto { Id = 2, Name = "Service" } };

                response.Model = list;
                response.TotalCount = list.Count;
                response.Status = "Success";
                response.Message = "Successfully retrieved";
            }
            catch
            {
                response.Status = "Failure";
                response.Message = "Unable to process";
            }

            return response;
        }

        public async Task<ICommonResponse<IEnumerable<CategoryTypeDto>>> GetListCategoryTypeAsync()
        {
            using ICommonResponse<IEnumerable<CategoryTypeDto>> response =
                new CommonResponse<IEnumerable<CategoryTypeDto>>();

            response.TotalCount = 0;

            try
            {
                var list = new List<CategoryTypeDto>()
                {
                    new CategoryTypeDto { Id = 1, Name = "Stock" },
                    new CategoryTypeDto { Id = 2, Name = "Stock Group" },
                    new CategoryTypeDto { Id = 3, Name = "Product" }
                };

                response.Model = list;
                response.TotalCount = list.Count;
                response.Status = "Success";
                response.Message = "Successfully retrieved";
            }
            catch
            {
                response.Status = "Failure";
                response.Message = "Unable to process";
            }

            return response;
        }



        // ========================================================
        // CREATE
        // ========================================================
        public async Task<ICommonResponse<object>> CreateCategoryAsync(CategoryDto req, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var requestEntity = new Category
                {
                    Name = req.Name,
                     CategoryType = req.CategoryType,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    CreatedBy = token.UserId,
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true
                };

                int id = await _repository.CreateCategoryAsync(requestEntity);

                if (id > 0)
                {
                    response.Status = "Success";
                    response.Message = "Category created successfully";
                    response.Model = new { Id = id };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Status = "Failure";
                    response.Message = "Failed to create expense";
                }
            }
            catch (Exception ex)
            {
                response.Status = "Failure";
                response.Message = ex.Message;
            }

            return response;
        }

        // ========================================================
        // UPDATE
        // ========================================================
        public async Task<ICommonResponse<object>> UpdateCategoryAsync(CategoryDto req, int id, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var requestEntity = new Category
                {
                    Id = id,
                    Name = req.Name,
                    CategoryType= req.CategoryType,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    ModifiedBy = token.UserId,
                    ModifiedOn = DateTime.UtcNow
                };

                int result = await _repository.UpdateCategoryAsync(requestEntity);

                if (result > 0)
                {
                    response.Status = "Success";
                    response.Message = "Category updated successfully";
                    response.Model = new { Id = id };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Status = "Failure";
                    response.Message = "Failed to update expense";
                }
            }
            catch (Exception ex)
            {
                response.Status = "Failure";
                response.Message = ex.Message;
            }

            return response;
        }

        // ========================================================
        // GET BY ID
        // ========================================================
        public async Task<ICommonResponse<CategoryDto>> GetByIdCategoryAsync(int companyId, int id)
        {
            using ICommonResponse<CategoryDto> response =
                new CommonResponse<CategoryDto>();

            response.TotalCount = 0;

            try
            {
                var entity = await _repository.GetByIdCategoryAsync(companyId, id);

                if (entity == null)
                {
                    response.Status = "Failure";
                    response.Message = "Record not found";
                    return response;
                }

                response.Model = new CategoryDto
                {
                    Id = entity.Id,
                    Name = entity.Name,
                    CategoryType = entity.CategoryType,
                };

                response.Status = "Success";
                response.Message = "Successfully retrieved";
                response.TotalCount = 1;
            }
            catch
            {
                response.Status = "Failure";
                response.Message = "Unable to process";
            }

            return response;
        }

        // ========================================================
        // GET LIST
        // ========================================================
        public async Task<ICommonResponse<IEnumerable<CategoryDto>>> GetListCategoryAsync(int companyId, int? branchId, Filter filter)
        {
            using ICommonResponse<IEnumerable<CategoryDto>> response =
                new CommonResponse<IEnumerable<CategoryDto>>();

            response.TotalCount = 0;

            try
            {
                var list = await _repository.GetListCategoryAsync(companyId, branchId, filter);

                if (!list.Any())
                {
                    response.Status = "Failure";
                    response.Message = "No records found";
                    return response;
                }

                var dtoList = list.Select(x => new CategoryDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    CategoryType = x.CategoryType
                }).ToList();

                response.Model = dtoList;
                response.TotalCount = dtoList.Count;
                response.Status = "Success";
                response.Message = "Successfully retrieved";
            }
            catch
            {
                response.Status = "Failure";
                response.Message = "Unable to process";
            }

            return response;
        }

        public async Task<ICommonResponse<int>> DeleteCategory(int id, TokenInfo token)
        {
            using ICommonResponse<int> response = new CommonResponse<int>();
            response.TotalCount = 0;

            try
            {
                await _repository.DeleteCategory(id, token.CompanyId, token.UserId);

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
