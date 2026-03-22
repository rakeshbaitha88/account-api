using Account_Data.Entities;
using Account_Repository.Interface;
using Account_Service.Interface;
using Account_Service.Models.Dtos;
using Account_Service.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Account_Data.Model;

namespace Account_Service.Implementation
{
    public class ReceiptService : IReceiptService
    {
        private readonly IReceiptRepository _repository;
        public ReceiptService(
            IReceiptRepository repository)
        {
            _repository = repository;
        }

        // ========================================================
        // CREATE
        // ========================================================
        public async Task<ICommonResponse<object>> CreateSingleEntryAsync(ReceiptSingleEntryRequestDto req, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var entity = new ReceiptSingleEntry
                {
                    AccountId = req.AccountId,
                    Narration = req.Narration,
                    ReceiptDate = req.ReceiptDate,
                    ReceiptNo = req.ReceiptNo,
                    TotalAmount = req.TotalAmount,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    CreatedBy = token.UserId,
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true
                };

                entity.Items = req.Items.Select(x => new ReceiptSingleEntryItem
                {
                    Amount = x.Amount,
                    CurrentBalance = x.CurrentBalance,
                    ParticularAccountId = x.ParticularAccountId,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = token.UserId,
                    IsActive = true
                }).ToList();

                int id = await _repository.CreateSingleEntryAsync(entity);

                if (id > 0)
                {
                    response.Status = "Success";
                    response.Message = "Receipt Single Entry created successfully";
                    response.Model = new { Id = id };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Status = "Failure";
                    response.Message = "Failed to create receipt single entry";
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
        public async Task<ICommonResponse<object>> UpdateSingleEntryAsync(ReceiptSingleEntryRequestDto req, int id, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var entity = new ReceiptSingleEntry
                {
                    Id = id,
                    AccountId = req.AccountId,
                    Narration = req.Narration,
                    ReceiptDate = req.ReceiptDate,
                    ReceiptNo = req.ReceiptNo,
                    TotalAmount = req.TotalAmount,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    ModifiedBy = token.UserId,
                    ModifiedOn = DateTime.UtcNow
                };

                entity.Items = req.Items.Select(x => new ReceiptSingleEntryItem
                {
                    Id = x.Id ?? 0,
                    Amount = x.Amount,
                    CurrentBalance = x.CurrentBalance,
                    ParticularAccountId = x.ParticularAccountId,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    ModifiedOn = DateTime.UtcNow,
                    ModifiedBy = token.UserId
                }).ToList();

                int result = await _repository.UpdateSingleEntryAsync(entity);

                if (result > 0)
                {
                    response.Status = "Success";
                    response.Message = "Receipt Single Entry updated successfully";
                    response.Model = new { Id = id };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Status = "Failure";
                    response.Message = "Failed to update receipt single entry";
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
        public async Task<ICommonResponse<ReceiptSingleEntryDto>> GetByIdSingleEntryAsync(int companyId, int id)
        {
            using ICommonResponse<ReceiptSingleEntryDto> response =
                new CommonResponse<ReceiptSingleEntryDto>();

            response.TotalCount = 0;

            try
            {
                var entity = await _repository.GetByIdSingleEntryAsync(companyId, id);

                if (entity == null)
                {
                    response.Status = "Failure";
                    response.Message = "Record not found";
                    return response;
                }

                response.Model = new ReceiptSingleEntryDto
                {
                    Id = entity.Id,
                    AccountId = entity.AccountId,
                    AccountName = "",
                    Narration = entity.Narration,
                    ReceiptDate = entity.ReceiptDate,
                    ReceiptNo = entity.ReceiptNo,
                    TotalAmount = entity.TotalAmount,
                    Items = entity.Items.Select(i => new ReceiptSingleEntryItemDto
                    {
                        Id = i.Id,
                        Amount = i.Amount,
                        ParticularAccountName = "",
                        CurrentBalance = i.CurrentBalance,
                        ParticularAccountId = i.ParticularAccountId,
                    }).ToList()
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
        public async Task<ICommonResponse<IEnumerable<ReceiptSingleEntryDto>>> GetListSingleEntryAsync(int companyId, int? branchId, Filter filter)
        {
            using ICommonResponse<IEnumerable<ReceiptSingleEntryDto>> response =
                new CommonResponse<IEnumerable<ReceiptSingleEntryDto>>();

            response.TotalCount = 0;

            try
            {
                var list = await _repository.GetListSingleEntryAsync(companyId, branchId, filter);

                if (!list.Any())
                {
                    response.Status = "Failure";
                    response.Message = "No records found";
                    return response;
                }

                var dtoList = new List<ReceiptSingleEntryDto>();

                foreach (var entity in list)
                {
                    dtoList.Add(new ReceiptSingleEntryDto
                    {
                        Id = entity.Id,
                        AccountId = entity.AccountId,
                        AccountName = "",
                        Narration = entity.Narration,
                        ReceiptDate = entity.ReceiptDate,
                        ReceiptNo = entity.ReceiptNo,
                        TotalAmount = entity.TotalAmount
                    });
                }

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


        // ========================================================
        // CREATE
        // ========================================================
        public async Task<ICommonResponse<object>> CreateDoubleEntryAsync(ReceiptDoubleEntryRequestDto req, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var entity = new ReceiptDoubleEntry
                {
                    TotalCredit = req.TotalCredit,
                    Narration = req.Narration,
                    ReceiptDate = req.ReceiptDate,
                    ReceiptNo = req.ReceiptNo,
                    TotalDebit = req.TotalDebit,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    CreatedBy = token.UserId,
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true
                };

                entity.Items = req.Items.Select(x => new ReceiptDoubleEntryItem
                {
                    BalanceType = x.BalanceType,
                    Credit = x.Credit,
                    Debit = x.Debit,
                    CurrentBalance = x.CurrentBalance,
                    ParticularAccountId = x.ParticularAccountId,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = token.UserId,
                    IsActive = true
                }).ToList();

                int id = await _repository.CreateDoubleEntryAsync(entity);

                if (id > 0)
                {
                    response.Status = "Success";
                    response.Message = "Receipt Double Entry created successfully";
                    response.Model = new { Id = id };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Status = "Failure";
                    response.Message = "Failed to create receipt double entry";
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
        public async Task<ICommonResponse<object>> UpdateDoubleEntryAsync(ReceiptDoubleEntryRequestDto req, int id, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var entity = new ReceiptDoubleEntry
                {
                    Id = id,
                    TotalCredit = req.TotalCredit,
                    TotalDebit = req.TotalDebit,
                    Narration = req.Narration,
                    ReceiptDate = req.ReceiptDate,
                    ReceiptNo = req.ReceiptNo,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    ModifiedBy = token.UserId,
                    ModifiedOn = DateTime.UtcNow
                };

                entity.Items = req.Items.Select(x => new ReceiptDoubleEntryItem
                {
                    Id = x.Id ?? 0,
                    BalanceType = x.BalanceType,
                    Credit = x.Credit,
                    Debit = x.Debit,
                    ReceiptDoubleEntryId = x.ReceiptDoubleEntryId,
                    CurrentBalance = x.CurrentBalance,
                    ParticularAccountId = x.ParticularAccountId,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    ModifiedOn = DateTime.UtcNow,
                    ModifiedBy = token.UserId
                }).ToList();

                int result = await _repository.UpdateDoubleEntryAsync(entity);

                if (result > 0)
                {
                    response.Status = "Success";
                    response.Message = "Receipt Double Entry updated successfully";
                    response.Model = new { Id = id };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Status = "Failure";
                    response.Message = "Failed to update receipt double entry";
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
        public async Task<ICommonResponse<ReceiptDoubleEntryDto>> GetByIdDoubleEntryAsync(int companyId, int id)
        {
            using ICommonResponse<ReceiptDoubleEntryDto> response =
                new CommonResponse<ReceiptDoubleEntryDto>();

            response.TotalCount = 0;

            try
            {
                var entity = await _repository.GetByIdDoubleEntryAsync(companyId, id);

                if (entity == null)
                {
                    response.Status = "Failure";
                    response.Message = "Record not found";
                    return response;
                }

                response.Model = new ReceiptDoubleEntryDto
                {
                    Id = entity.Id,
                    TotalCredit = entity.TotalCredit,
                    TotalDebit = entity.TotalDebit,
                    AccountName = "",
                    Narration = entity.Narration,
                    ReceiptDate = entity.ReceiptDate,
                    ReceiptNo = entity.ReceiptNo,
                    Items = entity.Items.Select(i => new ReceiptDoubleEntryItemDto
                    {
                        Id = i.Id,
                        BalanceType = i.BalanceType,
                        Credit = i.Credit,
                        ReceiptDoubleEntryId = i.ReceiptDoubleEntryId,
                        Debit = i.Debit,
                        CurrentBalance = i.CurrentBalance,
                        ParticularAccountId = i.ParticularAccountId,
                    }).ToList()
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
        public async Task<ICommonResponse<IEnumerable<ReceiptDoubleEntryDto>>> GetListDoubleEntryAsync(int companyId, int? branchId, Filter filter)
        {
            using ICommonResponse<IEnumerable<ReceiptDoubleEntryDto>> response =
                new CommonResponse<IEnumerable<ReceiptDoubleEntryDto>>();

            response.TotalCount = 0;

            try
            {
                var list = await _repository.GetListDoubleEntryAsync(companyId, branchId, filter);

                if (!list.Any())
                {
                    response.Status = "Failure";
                    response.Message = "No records found";
                    return response;
                }

                var dtoList = new List<ReceiptDoubleEntryDto>();

                foreach (var entity in list)
                {
                    dtoList.Add(new ReceiptDoubleEntryDto
                    {
                        Id = entity.Id,
                        TotalCredit = entity.TotalCredit,
                        TotalDebit = entity.TotalDebit,
                        AccountName = "",
                        Narration = entity.Narration,
                        ReceiptDate = entity.ReceiptDate,
                        ReceiptNo = entity.ReceiptNo,
                    });
                }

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
