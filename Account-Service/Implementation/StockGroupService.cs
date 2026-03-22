using Account_Repository.Interface;
using Account_Service.Interface;
using Account_Service.Models.Dtos;
using Account_Service.Models;
using Account_Data.Entities;
using Account_Data.Model;

namespace Account_Service.Implementation
{
    public class StockGroupService : IStockGroupService
    {
        private readonly IStockGroupRepository _repository;

        public StockGroupService(IStockGroupRepository repository)
        {
            _repository = repository;
        }

        public async Task<ICommonResponse<object>> Create(StockGroupRequest requestDto, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var entity = new StockGroup
                {
                    Name = requestDto.Name,
                    Under = requestDto.Under,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    CreatedBy = token.UserId,
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true
                };

                var id = await _repository.CreateAsync(entity);

                if (id > 0)
                {
                    response.Message = "Stock group created successfully";
                    response.Status = "Success";
                    response.Model = new { Id = id };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Message = "Failed to create stock group";
                    response.Status = "Failure";
                }
            }
            catch
            {
                response.Message = "Unable to process";
                response.Status = "Failure";
            }

            return response;
        }

        public async Task<ICommonResponse<object>> Update(int id, StockGroupRequest requestDto, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var entity = new StockGroup
                {
                    Id = id,
                    Name = requestDto.Name,
                    Under = requestDto.Under,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    ModifiedBy = token.UserId,
                    ModifiedOn = DateTime.UtcNow,
                    IsActive = true
                };

                var affected = await _repository.UpdateAsync(entity);

                if (affected > 0)
                {
                    response.Message = "Stock group updated successfully";
                    response.Status = "Success";
                    response.Model = new { Id = id };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Message = "Failed to update stock group";
                    response.Status = "Failure";
                }
            }
            catch
            {
                response.Message = "Unable to process";
                response.Status = "Failure";
            }

            return response;
        }

        public async Task<ICommonResponse<StockGroupDto>> Get(int id, int companyId)
        {
            using ICommonResponse<StockGroupDto> response = new CommonResponse<StockGroupDto>();
            response.TotalCount = 0;

            try
            {
                var entities = await _repository.GetAsync(id, companyId, null, new Filter());

                var entity = entities?.FirstOrDefault();

                if (entity != null)
                {
                    response.Message = "Successfully retrieved";
                    response.Status = "Success";

                    response.Model = new StockGroupDto
                    {
                        Id = entity.Id,
                        Name = entity.Name,
                        Under = entity.Under
                    };

                    response.TotalCount = 1;
                }
                else
                {
                    response.Message = "Record not found";
                    response.Status = "Failure";
                }
            }
            catch
            {
                response.Message = "Unable to process";
                response.Status = "Failure";
            }

            return response;
        }

        public async Task<ICommonResponse<IEnumerable<StockGroupDto>>> GetList(int companyId, int? branchId, Filter filter)
        {
            using ICommonResponse<IEnumerable<StockGroupDto>> response = new CommonResponse<IEnumerable<StockGroupDto>>();
            response.TotalCount = 0;

            try
            {
                var entities = await _repository.GetAsync(null, companyId, branchId, filter);

                if (entities != null && entities.Any())
                {
                    response.Message = "Successfully retrieved";
                    response.Status = "Success";

                    response.Model = entities.Select(x => new StockGroupDto
                    {
                        Id = x.Id,
                        Name = x.Name,
                        Under = x.Under
                    });

                    response.TotalCount = entities.Count();
                }
                else
                {
                    response.Message = "No records found";
                    response.Status = "Failure";
                }
            }
            catch
            {
                response.Message = "Unable to process";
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
