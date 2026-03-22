using Account_Data.Entities;
using Account_Repository.Interface;
using Account_Service.Models.Dtos;
using Account_Service.Models;
using Account_Service.Interface;
using Account_Data.Model;

namespace Account_Service.Implementation
{
    public class JournalVoucherService : IJournalVoucherService
    {
        private readonly IJournalVoucherRepository _repository;
        public JournalVoucherService(
            IJournalVoucherRepository repository)
        {
            _repository = repository;
        }

        // ========================================================
        // CREATE
        // ========================================================
        public async Task<ICommonResponse<object>> CreateAsync(JournalVoucherRequestDto req, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var entity = new JournalVoucher
                {
                    JVNo = req.JVNo,
                    JVDate = req.JVDate,
                    SubTotal = req.SubTotal,
                    TotalAmount = req.TotalAmount,
                    ReferenceNo = req.ReferenceNo,
                    SpecialNotes = req.SpecialNotes,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    CreatedBy = token.UserId,
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true
                };

                entity.Entries = req.Entries.Select(x => new JournalVoucherEntry
                {
                    AccountId = x.AccountId,
                    Credit = x.Credit,
                    Debit = x.Debit,
                    Description = x.Description,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = token.UserId,
                    IsActive = true
                }).ToList();

                int id = await _repository.CreateAsync(entity);

                if (id > 0)
                {
                    response.Status = "Success";
                    response.Message = "Journal Voucher created successfully";
                    response.Model = new { Id = id };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Status = "Failure";
                    response.Message = "Failed to create contra";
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
        public async Task<ICommonResponse<object>> UpdateAsync(JournalVoucherRequestDto req, int id, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var entity = new JournalVoucher
                {
                    Id = id,
                    JVNo = req.JVNo,
                    JVDate = req.JVDate,
                    SubTotal = req.SubTotal,
                    TotalAmount = req.TotalAmount,
                    ReferenceNo = req.ReferenceNo,
                    SpecialNotes = req.SpecialNotes,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    ModifiedBy = token.UserId,
                    ModifiedOn = DateTime.UtcNow
                };

                entity.Entries = req.Entries.Select(x => new JournalVoucherEntry
                {
                    Id = x.Id ?? 0,
                    AccountId = x.AccountId,
                    Credit = x.Credit,
                    Debit = x.Debit,
                    Description = x.Description,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    ModifiedOn = DateTime.UtcNow,
                    ModifiedBy = token.UserId
                }).ToList();

                int result = await _repository.UpdateAsync(entity);

                if (result > 0)
                {
                    response.Status = "Success";
                    response.Message = "Journal Voucher updated successfully";
                    response.Model = new { Id = id };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Status = "Failure";
                    response.Message = "Failed to update contra";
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
        public async Task<ICommonResponse<JournalVoucherDto>> GetByIdAsync(int companyId, int id)
        {
            using ICommonResponse<JournalVoucherDto> response =
                new CommonResponse<JournalVoucherDto>();

            response.TotalCount = 0;

            try
            {
                var entity = await _repository.GetByIdAsync(companyId, id);

                if (entity == null)
                {
                    response.Status = "Failure";
                    response.Message = "Record not found";
                    return response;
                }

                response.Model = new JournalVoucherDto
                {
                    Id = entity.Id,
                    JVNo = entity.JVNo,
                    JVDate = entity.JVDate,
                    SubTotal = entity.SubTotal,
                    TotalAmount = entity.TotalAmount,
                    ReferenceNo = entity.ReferenceNo,
                    SpecialNotes = entity.SpecialNotes,
                    Entries = entity.Entries.Select(i => new JournalVoucherEntryDto
                    {
                        Id = i.Id,
                        AccountId = i.AccountId,
                        AccountName = "",
                        Credit = i.Credit,
                        Debit = i.Debit,
                        Description = i.Description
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
        public async Task<ICommonResponse<IEnumerable<JournalVoucherDto>>> GetListAsync(int companyId, int? branchId, Filter filter)
        {
            using ICommonResponse<IEnumerable<JournalVoucherDto>> response =
                new CommonResponse<IEnumerable<JournalVoucherDto>>();

            response.TotalCount = 0;

            try
            {
                var list = await _repository.GetListAsync(companyId, branchId, filter);

                if (!list.Any())
                {
                    response.Status = "Failure";
                    response.Message = "No records found";
                    return response;
                }

                var dtoList = new List<JournalVoucherDto>();

                foreach (var entity in list)
                {
                    dtoList.Add(new JournalVoucherDto
                    {
                        Id = entity.Id,
                        JVNo = entity.JVNo,
                        JVDate = entity.JVDate,
                        ReferenceNo = entity.ReferenceNo,
                        SpecialNotes = entity.SpecialNotes,
                        SubTotal = entity.SubTotal,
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
