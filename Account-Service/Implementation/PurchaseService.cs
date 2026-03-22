using Account_Repository.Interface;
using Account_Service.Interface;
using Account_Service.Models;
using Account_Service.Models.Dtos;
using Account_Data.Entities;
using System.Numerics;
using Account_Data.Model;

namespace Account_Service.Implementation
{
    public class PurchaseService : IPurchaseService
    {
        private readonly IPurchaseRepository _repository;
        private readonly ICustomerRepository _vendorRepository;

        public PurchaseService(
            IPurchaseRepository repository,
            ICustomerRepository vendorRepository)
        {
            _repository = repository;
            _vendorRepository = vendorRepository;
        }

        // ========================================================
        // CREATE
        // ========================================================
        public async Task<ICommonResponse<object>> CreateAsync(PurchaseRequestDto req, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var purchase = new Purchase
                {
                    VendorId = req.VendorId,
                    BillNo = req.BillNo,
                    BillDate = req.BillDate,
                    DueDate = req.DueDate,
                    BillingAddress = req.BillingAddress,
                    PlaceOfSupply = req.PlaceOfSupply,
                    Remarks = req.Remarks,
                    SubTotal = req.SubTotal,
                    TaxableAmount = req.TaxableAmount,
                    TotalAmount = req.TotalAmount,
                    TotalDue = req.TotalDue,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    CreatedBy = token.UserId,
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true
                };

                purchase.Items = req.Items.Select(x => new PurchaseItem
                {
                    ProductServiceId = x.ProductServiceId,
                    Qty = x.Qty,
                    Rate = x.Rate,
                    DiscountPercent = x.DiscountPercent,
                    Amount = x.Amount,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = token.UserId,
                    IsActive = true
                }).ToList();

                int id = await _repository.CreateAsync(purchase);

                if (id > 0)
                {
                    response.Status = "Success";
                    response.Message = "Purchase created successfully";
                    response.Model = new { Id = id };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Status = "Failure";
                    response.Message = "Failed to create purchase";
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
        public async Task<ICommonResponse<object>> UpdateAsync(PurchaseRequestDto req, int id, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var purchase = new Purchase
                {
                    Id = id,
                    VendorId = req.VendorId,
                    BillNo = req.BillNo,
                    BillDate = req.BillDate,
                    DueDate = req.DueDate,
                    BillingAddress = req.BillingAddress,
                    PlaceOfSupply = req.PlaceOfSupply,
                    Remarks = req.Remarks,
                    SubTotal = req.SubTotal,
                    TaxableAmount = req.TaxableAmount,
                    TotalAmount = req.TotalAmount,
                    TotalDue = req.TotalDue,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    ModifiedBy = token.UserId,
                    ModifiedOn = DateTime.UtcNow
                };

                purchase.Items = req.Items.Select(x => new PurchaseItem
                {
                    Id = x.Id ?? 0,
                    PurchaseId = id,
                    ProductServiceId = x.ProductServiceId,
                    Qty = x.Qty,
                    Rate = x.Rate,
                    DiscountPercent = x.DiscountPercent,
                    Amount = x.Amount,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    ModifiedOn = DateTime.UtcNow,
                    ModifiedBy = token.UserId
                }).ToList();

                int result = await _repository.UpdateAsync(purchase);

                if (result > 0)
                {
                    response.Status = "Success";
                    response.Message = "Purchase updated successfully";
                    response.Model = new { Id = id };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Status = "Failure";
                    response.Message = "Failed to update purchase";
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
        public async Task<ICommonResponse<PurchaseDto>> GetByIdAsync(int companyId, int id)
        {
            using ICommonResponse<PurchaseDto> response =
                new CommonResponse<PurchaseDto>();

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

                response.Model = new PurchaseDto
                {
                    Id = entity.Id,
                    VendorId = entity.VendorId,
                    VendorName = vendorName,
                    BillNo = entity.BillNo,
                    BillDate = entity.BillDate,
                    DueDate = entity.DueDate,
                    BillingAddress = entity.BillingAddress,
                    PlaceOfSupply = entity.PlaceOfSupply,
                    Remarks = entity.Remarks,
                    SubTotal = entity.SubTotal,
                    TaxableAmount = entity.TaxableAmount,
                    TotalAmount = entity.TotalAmount,
                    TotalDue = entity.TotalDue,
                    Items = entity.Items.Select(i => new PurchaseItemDto
                    {
                        Id = i.Id,
                        ProductServiceId = i.ProductServiceId,
                        Qty = i.Qty,
                        Rate = i.Rate,
                        DiscountPercent = i.DiscountPercent,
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
        public async Task<ICommonResponse<IEnumerable<PurchaseDto>>> GetListAsync(int companyId, int? branchId, Filter filter)
        {
            using ICommonResponse<IEnumerable<PurchaseDto>> response =
                new CommonResponse<IEnumerable<PurchaseDto>>();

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

                var dtoList = new List<PurchaseDto>();

                foreach (var entity in list)
                {
                    dtoList.Add(new PurchaseDto
                    {
                        Id = entity.Id,
                        VendorId = entity.VendorId,
                        BillNo = entity.BillNo,
                        BillDate = entity.BillDate,
                        DueDate = entity.DueDate,
                        BillingAddress = entity.BillingAddress,
                        PlaceOfSupply = entity.PlaceOfSupply,
                        Remarks = entity.Remarks,
                        SubTotal = entity.SubTotal,
                        TaxableAmount = entity.TaxableAmount,
                        TotalAmount = entity.TotalAmount,
                        TotalDue = entity.TotalDue,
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
