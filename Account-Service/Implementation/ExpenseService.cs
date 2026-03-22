using Account_Data.Entities;
using Account_Repository.Interface;
using Account_Service.Interface;
using Account_Service.Models.Dtos;
using Account_Service.Models;
using Account_Data.Model;

namespace Account_Service.Implementation
{
    public class ExpenseService : IExpenseService
    {
        private readonly IExpenseRepository _repository;
        private readonly ICustomerRepository _vendorRepository;

        public ExpenseService(
            IExpenseRepository repository,
            ICustomerRepository vendorRepository)
        {
            _repository = repository;
            _vendorRepository = vendorRepository;
        }

        // ========================================================
        // CREATE
        // ========================================================
        public async Task<ICommonResponse<object>> CreateAsync(ExpenseRequestDto req, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var requestEntity = new Expense
                {
                    VendorId = req.VendorId,
                    BillNo = req.BillNo,
                    BillDate = req.BillDate,
                    SubTotal = req.SubTotal,
                    TaxableAmount = req.TaxableAmount,
                    TotalAmount = req.TotalAmount,
                    CGST = req.CGST,
                    PaymentMethod = req.PaymentMethod,
                    RoundOff = req.RoundOff,
                    SGST = req.SGST,
                    SpecialNotes = req.SpecialNotes,
                    VoucherDate = req.VoucherDate,
                    VoucherNo = req.VoucherNo,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    CreatedBy = token.UserId,
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true
                };

                requestEntity.Items = req.Items.Select(x => new ExpenseItem
                {
                    Description = x.Description,
                    GSTRate = x.GSTRate,
                    NatureOfExpense = x.NatureOfExpense,
                    TaxableAmount = x.TaxableAmount,
                    Amount = x.Amount,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = token.UserId,
                    IsActive = true
                }).ToList();

                int id = await _repository.CreateAsync(requestEntity);

                if (id > 0)
                {
                    response.Status = "Success";
                    response.Message = "Expense created successfully";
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
        public async Task<ICommonResponse<object>> UpdateAsync(ExpenseRequestDto req, int id, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var requestEntity = new Expense
                {
                    Id = id,
                    VendorId = req.VendorId,
                    BillNo = req.BillNo,
                    BillDate = req.BillDate,
                    SubTotal = req.SubTotal,
                    TaxableAmount = req.TaxableAmount,
                    TotalAmount = req.TotalAmount,
                    CGST = req.CGST,
                    PaymentMethod = req.PaymentMethod,
                    RoundOff = req.RoundOff,
                    SGST = req.SGST,
                    SpecialNotes = req.SpecialNotes,
                    VoucherDate = req.VoucherDate,
                    VoucherNo = req.VoucherNo,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    ModifiedBy = token.UserId,
                    ModifiedOn = DateTime.UtcNow
                };

                requestEntity.Items = req.Items.Select(x => new ExpenseItem
                {
                    Id = x.Id ?? 0,
                    Description = x.Description,
                    GSTRate = x.GSTRate,
                    NatureOfExpense = x.NatureOfExpense,
                    TaxableAmount = x.TaxableAmount,
                    Amount = x.Amount,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    ModifiedOn = DateTime.UtcNow,
                    ModifiedBy = token.UserId,
                    IsActive = true
                }).ToList();

                int result = await _repository.UpdateAsync(requestEntity);

                if (result > 0)
                {
                    response.Status = "Success";
                    response.Message = "Expense updated successfully";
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
        public async Task<ICommonResponse<ExpenseDto>> GetByIdAsync(int companyId, int id)
        {
            using ICommonResponse<ExpenseDto> response =
                new CommonResponse<ExpenseDto>();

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

                string? vendorName = entity.VendorId == null ? null : await GetVendorName(entity.VendorId);

                response.Model = new ExpenseDto
                {
                    Id = entity.Id,
                    VendorId = entity.VendorId,
                    VendorName = vendorName,
                    BillNo = entity.BillNo,
                    BillDate = entity.BillDate,
                    SubTotal = entity.SubTotal,
                    TaxableAmount = entity.TaxableAmount,
                    TotalAmount = entity.TotalAmount,
                    CGST = entity.CGST,
                    PaymentMethod = entity.PaymentMethod,
                    RoundOff = entity.RoundOff,
                    SGST = entity.SGST,
                    SpecialNotes = entity.SpecialNotes,
                    VoucherDate = entity.VoucherDate,
                    VoucherNo = entity.VoucherNo,
                    Items = entity.Items.Select(i => new ExpenseItemDto
                    {
                        Id = i.Id,
                        Description = i.Description,
                        GSTRate = i.GSTRate,
                        NatureOfExpense = i.NatureOfExpense,
                        TaxableAmount = i.TaxableAmount,
                        Amount = i.Amount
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

        private async Task<string?> GetVendorName(int? id)
        {
            var customer = await _vendorRepository.GetByIdAsync((int)id);
            var name = $"{customer?.FirstName} {customer?.LastName}";
            return name;
        }

        // ========================================================
        // GET LIST
        // ========================================================
        public async Task<ICommonResponse<IEnumerable<ExpenseDto>>> GetListAsync(int companyId, int? branchId, Filter filter)
        {
            using ICommonResponse<IEnumerable<ExpenseDto>> response =
                new CommonResponse<IEnumerable<ExpenseDto>>();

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

                var dtoList = new List<ExpenseDto>();

                foreach (var entity in list)
                {
                    dtoList.Add(new ExpenseDto
                    {
                        Id = entity.Id,
                        VendorId = entity.VendorId,
                        BillNo = entity.BillNo,
                        BillDate = entity.BillDate,
                        SubTotal = entity.SubTotal,
                        TaxableAmount = entity.TaxableAmount,
                        TotalAmount = entity.TotalAmount,
                        CGST = entity.CGST,
                        PaymentMethod = entity.PaymentMethod,
                        RoundOff = entity.RoundOff,
                        SGST = entity.SGST,
                        SpecialNotes = entity.SpecialNotes,
                        VoucherDate = entity.VoucherDate,
                        VoucherNo = entity.VoucherNo,
                        VendorName = (await GetVendorName(entity.VendorId))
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
