using Account_Data.Entities;
using Account_Repository.Interface;
using Account_Service.Interface;
using Account_Service.Models.Dtos;
using Account_Service.Models;
using Account_Repository.Implementation;
using Account_Data.Model;

namespace Account_Service.Implementation
{
    public class ContraService : IContraService
    {
        private readonly IContraRepository _repository;
        public ContraService(
            IContraRepository repository)
        {
            _repository = repository;
        }

        // ========================================================
        // CREATE
        // ========================================================
        public async Task<ICommonResponse<object>> CreateAsync(ContraRequestDto req, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var entity = new Contra
                {
                    ContraNo = req.ContraNo,
                    ContraEntryDate = req.ContraEntryDate,
                    Mode = req.Mode,
                    ReferenceNo = req.ReferenceNo,
                    SpecialNotes = req.SpecialNotes,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    CreatedBy = token.UserId,
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true
                };

                entity.Items = req.Items.Select(x => new ContraItem
                {
                    Account = x.Account,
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
                    response.Message = "Contra created successfully";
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
        public async Task<ICommonResponse<object>> UpdateAsync(ContraRequestDto req, int id, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var entity = new Contra
                {
                    Id = id,
                    ContraNo = req.ContraNo,
                    ContraEntryDate = req.ContraEntryDate,
                    Mode = req.Mode,
                    ReferenceNo = req.ReferenceNo,
                    SpecialNotes = req.SpecialNotes,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    ModifiedBy = token.UserId,
                    ModifiedOn = DateTime.UtcNow
                };

                entity.Items = req.Items.Select(x => new ContraItem
                {
                    Id = x.Id ?? 0,
                    Account = x.Account,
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
                    response.Message = "Contra updated successfully";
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
        public async Task<ICommonResponse<ContraDto>> GetByIdAsync(int companyId, int id)
        {
            using ICommonResponse<ContraDto> response =
                new CommonResponse<ContraDto>();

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

                response.Model = new ContraDto
                {
                    Id = entity.Id,
                    ContraNo = entity.ContraNo,
                    ContraEntryDate = entity.ContraEntryDate,
                    Mode = entity.Mode,
                    ReferenceNo = entity.ReferenceNo,
                    SpecialNotes = entity.SpecialNotes,
                    SubTotal = entity.SubTotal,
                    TotalAmount = entity.TotalAmount,
                    Items = entity.Items.Select(i => new ContraItemDto
                    {
                        Id = i.Id,
                        Account = i.Account,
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
        public async Task<ICommonResponse<IEnumerable<ContraDto>>> GetListAsync(int companyId, int? branchId, Filter filter)
        {
            using ICommonResponse<IEnumerable<ContraDto>> response =
                new CommonResponse<IEnumerable<ContraDto>>();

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

                var dtoList = new List<ContraDto>();

                foreach (var entity in list)
                {
                    dtoList.Add(new ContraDto
                    {
                        Id = entity.Id,
                        ContraNo = entity.ContraNo,
                        ContraEntryDate = entity.ContraEntryDate,
                        Mode = entity.Mode,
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
                await _repository.Deleted(id, token.CompanyId, token.UserId);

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
