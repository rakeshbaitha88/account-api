using Account_Data.Entities;
using Account_Data.Model;
using Account_Repository.Interface;
using Account_Service.Interface;
using Account_Service.Models;
using Account_Service.Models.Dtos;

namespace Account_Service.Implementation
{
    public class PurchaseOrderService : IPurchaseOrderService
    {
        private readonly IPurchaseOrderRepository _repository;
        private readonly ICustomerRepository _vendorRepository;

        public PurchaseOrderService(
            IPurchaseOrderRepository repository,
            ICustomerRepository vendorRepository)
        {
            _repository = repository;
            _vendorRepository = vendorRepository;
        }

        // ========================================================
        // CREATE
        // ========================================================
        public async Task<ICommonResponse<object>> CreateAsync(
            PurchaseOrderRequestDto req,
            TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var purchase = new PurchaseOrder
                {
                    VendorId = req.VendorId,
                    PONo = req.PONo,
                    PODate = req.PODate,
                    DueDate = req.DueDate,
                    BillingAddress = req.BillingAddress,
                    Remarks = req.Remarks,
                    TaxableAmount = req.TaxableAmount,
                    TotalAmount = req.TotalAmount,
                    AutoRoundOff = req.AutoRoundOff,
                    CgstTotal = req.CgstTotal,
                    SgstTotal = req.SgstTotal,
                    SubTotal = req.SubTotal,
                    ShippingAddress = req.ShippingAddress,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = token.UserId,
                    IsActive = true
                };

                purchase.Items = req.Items.Select(x => new PurchaseOrderItem
                {
                    ProductServiceId = x.ProductServiceId,
                    Qty = x.Qty,
                    Rate = x.Rate,
                    DiscountPercent = x.DiscountPercent,
                    GstPercent = x.GstPercent,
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
                    response.Message = "Purchase created successfully";
                    response.Status = "Success";
                    response.Model = new { Id = id };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Message = "Failed to create purchase";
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

        // ========================================================
        // UPDATE
        // ========================================================
        public async Task<ICommonResponse<object>> UpdateAsync(
            PurchaseOrderRequestDto req,
            int id,
            TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var purchase = new PurchaseOrder
                {
                    Id = id,
                    VendorId = req.VendorId,
                    PONo = req.PONo,
                    PODate = req.PODate,
                    DueDate = req.DueDate,
                    BillingAddress = req.BillingAddress,
                    Remarks = req.Remarks,
                    TaxableAmount = req.TaxableAmount,
                    TotalAmount = req.TotalAmount,
                    AutoRoundOff = req.AutoRoundOff,
                    CgstTotal = req.CgstTotal,
                    SgstTotal = req.SgstTotal,
                    SubTotal = req.SubTotal,
                    ShippingAddress = req.ShippingAddress,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    ModifiedOn = DateTime.UtcNow,
                    ModifiedBy = token.UserId
                };

                purchase.Items = req.Items.Select(x => new PurchaseOrderItem
                {
                    Id = x.Id ?? 0,
                    PurchaseOrderId = id,
                    ProductServiceId = x.ProductServiceId,
                    Qty = x.Qty,
                    Rate = x.Rate,
                    DiscountPercent = x.DiscountPercent,
                    Amount = x.Amount,
                    GstPercent = x.GstPercent,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    ModifiedOn = DateTime.UtcNow,
                    ModifiedBy = token.UserId
                }).ToList();

                int affected = await _repository.UpdateAsync(purchase);

                if (affected > 0)
                {
                    response.Message = "Purchase updated successfully";
                    response.Status = "Success";
                    response.Model = new { Id = id };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Message = "Failed to update purchase";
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


        // ========================================================
        // GET BY ID
        // ========================================================
        public async Task<ICommonResponse<PurchaseOrderDto>> GetByIdAsync(int companyId, int id)
        {
            using ICommonResponse<PurchaseOrderDto> response = new CommonResponse<PurchaseOrderDto>();

            try
            {
                var entity = await _repository.GetByIdAsync(companyId, id);

                if (entity != null)
                {
                    var vendor = entity.VendorId == null
                        ? null
                        : await _vendorRepository.GetByIdAsync((int)entity.VendorId);

                    response.Status = "Success";
                    response.Message = "Successfully retrieved";
                    string? vendorName = entity.VendorId == null ? null : await GetVendorName(entity.VendorId);
                    response.Model = new PurchaseOrderDto
                    {
                        Id = entity.Id,
                        VendorId = entity.VendorId,
                        VendorName = vendorName,
                        PONo = entity.PONo,
                        PODate = entity.PODate,
                        DueDate = entity.DueDate,
                        BillingAddress = entity.BillingAddress,
                        Remarks = entity.Remarks,
                        TaxableAmount = entity.TaxableAmount,
                        TotalAmount = entity.TotalAmount,
                        AutoRoundOff = entity.AutoRoundOff,
                        CgstTotal = entity.CgstTotal,
                        SgstTotal = entity.SgstTotal,
                        SubTotal = entity.SubTotal,
                        ShippingAddress = entity.ShippingAddress,

                        Items = entity.Items.Select(i => new PurchaseOrderItemDto
                        {
                            Id = i.Id,
                            ProductServiceId = i.ProductServiceId,
                            Qty = i.Qty,
                            Rate = i.Rate,
                            DiscountPercent = i.DiscountPercent,
                            Amount = i.Amount,
                            GstPercent = i.GstPercent
                        }).ToList()
                    };

                    response.TotalCount = 1;
                }
                else
                {
                    response.Status = "Failure";
                    response.Message = "Record not found";
                }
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
        public async Task<ICommonResponse<IEnumerable<PurchaseOrderDto>>> GetListAsync(int companyId, int? branchId, Filter filter)
        {
            using ICommonResponse<IEnumerable<PurchaseOrderDto>> response =
                new CommonResponse<IEnumerable<PurchaseOrderDto>>();

            try
            {
                var list = await _repository.GetListAsync(companyId, branchId, filter);

                if (list.Any())
                {
                    var dtoList = new List<PurchaseOrderDto>();

                    foreach (var entity in list)
                    {
                        string? vendorName = entity.VendorId == null ? null : await GetVendorName(entity.VendorId);

                        dtoList.Add(new PurchaseOrderDto
                        {
                            Id = entity.Id,
                            VendorId = entity.VendorId,
                            VendorName = vendorName,
                            PONo = entity.PONo,
                            PODate = entity.PODate,
                            DueDate = entity.DueDate,
                            BillingAddress = entity.BillingAddress,
                            Remarks = entity.Remarks,
                            TaxableAmount = entity.TaxableAmount,
                            TotalAmount = entity.TotalAmount,
                            AutoRoundOff = entity.AutoRoundOff,
                            CgstTotal = entity.CgstTotal,
                            SgstTotal = entity.SgstTotal,
                            SubTotal = entity.SubTotal,
                            ShippingAddress = entity.ShippingAddress
                        });
                    }

                    response.Status = "Success";
                    response.Message = "Successfully retrieved";
                    response.Model = dtoList;
                    response.TotalCount = list.Count;
                }
                else
                {
                    response.Status = "Failure";
                    response.Message = "No records found";
                }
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
