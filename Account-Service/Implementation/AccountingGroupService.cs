using Account_Repository.Interface;
using Account_Service.Interface;
using Account_Service.Models.Dtos;
using Account_Service.Models;
using Azure.Core;
using Account_Data.Entities;
using Newtonsoft.Json.Linq;
using Account_Data.Model;

namespace Account_Service.Implementation
{
    public class AccountingGroupService : IAccountingGroupService
    {
        private readonly IAccountingGroupRepository _accountingGroupRepository;

        public AccountingGroupService(IAccountingGroupRepository accountingGroupRepository)
        {
            _accountingGroupRepository = accountingGroupRepository;
        }

        public async Task<ICommonResponse<int>> Create(AccountingGroupRequest requestDto, TokenInfo token)
        {
            using ICommonResponse<int> response = new CommonResponse<int>();
            response.TotalCount = 0;

            try
            {
                var entity = new AccountingGroup
                {
                    Name = requestDto.Name,
                    Account = requestDto.Account,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = token.UserId,
                    IsActive = true,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId
                };

                var result = await _accountingGroupRepository.Create(entity);

                if (result > 0)
                {
                    response.Message = "Successfully Created";
                    response.Status = "Success";
                    response.Model = result;
                }
                else
                {
                    response.Message = "Unable to process";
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

        public async Task<ICommonResponse<int>> Update(int id, AccountingGroupRequest requestDto, TokenInfo token)
        {
            using ICommonResponse<int> response = new CommonResponse<int>();
            response.TotalCount = 0;

            try
            {
                var entity = new AccountingGroup
                {
                    Id = id,
                    Name = requestDto.Name,
                    Account = requestDto.Account,
                    ModifiedOn = DateTime.UtcNow,
                    ModifiedBy = token.UserId,
                    IsActive = true,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId
                };

                var result = await _accountingGroupRepository.Update(entity);

                if (result > 0)
                {
                    response.Message = "Successfully Updated";
                    response.Status = "Success";
                    response.Model = result;
                }
                else
                {
                    response.Message = "Unable to process";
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

        public async Task<ICommonResponse<AccountingGroupDto>> Get(int id, TokenInfo token)
        {
            using ICommonResponse<AccountingGroupDto> response = new CommonResponse<AccountingGroupDto>();
            response.TotalCount = 0;

            try
            {
                var entity = await _accountingGroupRepository.Get(id, token.CompanyId, token.BranchId, new Filter());

                if (entity != null)
                {
                    response.Message = "Successfully retrieved";
                    response.Status = "Success";
                    response.Model = new AccountingGroupDto
                    {
                        Id = entity.FirstOrDefault()!.Id,
                        Name = entity.FirstOrDefault()!.Name,
                        Account = entity.FirstOrDefault()!.Account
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

        public async Task<ICommonResponse<IEnumerable<AccountingGroupDto>>> GetList(int companyId, int? branchId, Filter filter)
        {
            using ICommonResponse<IEnumerable<AccountingGroupDto>> response = new CommonResponse<IEnumerable<AccountingGroupDto>>();
            response.TotalCount = 0;

            try
            {
                var entities = await _accountingGroupRepository.Get(null, companyId, branchId, filter);

                if (entities != null && entities.Any())
                {
                    response.Message = "Successfully retrieved";
                    response.Status = "Success";
                    response.Model = entities.Select(x => new AccountingGroupDto
                    {
                        Id = x.Id,
                        Name = x.Name,
                        Account = x.Account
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
                await _accountingGroupRepository.Deleted(id, token.CompanyId, token.UserId);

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
