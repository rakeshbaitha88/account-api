using Account_Data.Entities;
using Account_Repository.Interface;
using Account_Service.Models.Dtos;
using Account_Service.Models;
using Account_Service.Interface;
using Account_Repository.Implementation;
using Account_Data.Model;

namespace Account_Service.Implementation
{
    public class CreditNoteService : ICreditNoteService
    {
        private readonly ICreditNoteRepository _repository;
        private readonly ICustomerRepository _customerRepository;

        public CreditNoteService(ICreditNoteRepository repository, ICustomerRepository customerRepository)
        {
            _repository = repository;
            _customerRepository = customerRepository;
        }

        // ============================
        // CREATE
        // ============================
        public async Task<ICommonResponse<object>> CreateAsync(CreditNoteRequestDto req, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var entity = new CreditNote
                {
                    CustomerId = req.CustomerId,
                    BillingAddress = req.BillingAddress,
                    PlaceOfSupply = req.PlaceOfSupply,
                    ShippingAddress = req.ShippingAddress,
                    Subtotal = req.Subtotal,
                    TaxableAmount = req.TaxableAmount,
                    IGST = req.IGST,
                    AutoRoundOff = req.AutoRoundOff,
                    TotalAmount = req.TotalAmount,
                    SpecialNotes = req.SpecialNotes,

                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = token.UserId,
                    IsActive = true
                };

                entity.Items = req.Items.Select(x => new CreditNoteItem
                {
                    ProductServiceId = x.ProductServiceId,
                    BatchNo = x.BatchNo,
                    MfgDate = x.MfgDate,
                    ExpDate = x.ExpDate,
                    MRP = x.MRP,
                    InvoiceNo = x.InvoiceNo,
                    InvoiceDate = x.InvoiceDate,
                    InvoiceQty = x.InvoiceQty,
                    Qty = x.Qty,
                    Rate = x.Rate,
                    DiscountPercentage = x.DiscountPercentage,
                    GstRate = x.GstRate,
                    CessPercentage = x.CessPercentage,
                    Amount = x.Amount,

                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = token.UserId,
                    IsActive = true
                }).ToList();

                int id = await _repository.CreateAsync(entity);

                if (id > 0)
                {
                    response.Message = "Credit Note created successfully";
                    response.Status = "Success";
                    response.Model = new { Id = id };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Message = "Failed to create Credit Note";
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

        // ============================
        // UPDATE
        // ============================
        public async Task<ICommonResponse<object>> UpdateAsync(
            CreditNoteRequestDto req, int id, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var entity = new CreditNote
                {
                    Id = id,
                    CustomerId = req.CustomerId,
                    BillingAddress = req.BillingAddress,
                    PlaceOfSupply = req.PlaceOfSupply,
                    ShippingAddress = req.ShippingAddress,
                    Subtotal = req.Subtotal,
                    TaxableAmount = req.TaxableAmount,
                    IGST = req.IGST,
                    AutoRoundOff = req.AutoRoundOff,
                    TotalAmount = req.TotalAmount,
                    SpecialNotes = req.SpecialNotes,

                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    ModifiedOn = DateTime.UtcNow,
                    ModifiedBy = token.UserId
                };

                entity.Items = req.Items.Select(x => new CreditNoteItem
                {
                    Id = x.Id ?? 0,
                    CreditNoteId = id,
                    ProductServiceId = x.ProductServiceId,
                    BatchNo = x.BatchNo,
                    MfgDate = x.MfgDate,
                    ExpDate = x.ExpDate,
                    MRP = x.MRP,
                    InvoiceNo = x.InvoiceNo,
                    InvoiceDate = x.InvoiceDate,
                    InvoiceQty = x.InvoiceQty,
                    Qty = x.Qty,
                    Rate = x.Rate,
                    DiscountPercentage = x.DiscountPercentage,
                    GstRate = x.GstRate,
                    CessPercentage = x.CessPercentage,
                    Amount = x.Amount,

                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    ModifiedOn = DateTime.UtcNow,
                    ModifiedBy = token.UserId
                }).ToList();

                int affected = await _repository.UpdateAsync(entity);

                if (affected > 0)
                {
                    response.Message = "Credit Note updated successfully";
                    response.Status = "Success";
                    response.Model = new { Id = id };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Message = "Failed to update Credit Note";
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
        // GET SINGLE
        // ============================
        public async Task<ICommonResponse<CreditNoteDto>> GetByIdAsync(int companyId, int id)
        {
            using ICommonResponse<CreditNoteDto> response = new CommonResponse<CreditNoteDto>();

            try
            {
                var entity = await _repository.GetAsync(companyId, id);

                if (entity != null)
                {
                    var customer = await _customerRepository.GetByIdAsync(companyId);

                    response.Message = "Successfully retrieved";
                    response.Status = "Success";

                    response.Model = new CreditNoteDto
                    {
                        Id = entity.Id,
                        CustomerId = entity.CustomerId,
                        CustomerName = $"{customer?.FirstName} {customer?.LastName}",
                        BillingAddress = entity.BillingAddress,
                        PlaceOfSupply = entity.PlaceOfSupply,
                        ShippingAddress = entity.ShippingAddress,
                        Subtotal = entity.Subtotal,
                        TaxableAmount = entity.TaxableAmount,
                        IGST = entity.IGST,
                        AutoRoundOff = entity.AutoRoundOff,
                        TotalAmount = entity.TotalAmount,
                        SpecialNotes = entity.SpecialNotes,

                        Items = entity.Items.Select(i => new CreditNoteItemDto
                        {
                            Id = i.Id,
                            CreditNoteId = i.CreditNoteId,
                            ProductServiceId = i.ProductServiceId,
                            BatchNo = i.BatchNo,
                            MfgDate = i.MfgDate,
                            ExpDate = i.ExpDate,
                            MRP = i.MRP,
                            InvoiceNo = i.InvoiceNo,
                            InvoiceDate = i.InvoiceDate,
                            InvoiceQty = i.InvoiceQty,
                            Qty = i.Qty,
                            Rate = i.Rate,
                            DiscountPercentage = i.DiscountPercentage,
                            GstRate = i.GstRate,
                            CessPercentage = i.CessPercentage,
                            Amount = i.Amount
                        }).ToList()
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

        // ============================
        // GET LIST
        // ============================
        public async Task<ICommonResponse<IEnumerable<CreditNoteDto>>> GetAllAsync(int companyId, int? branchId, Filter filter)
        {
            ICommonResponse<IEnumerable<CreditNoteDto>> response = new CommonResponse<IEnumerable<CreditNoteDto>>();

            try
            {
                var list = await _repository.GetListAsync(companyId, filter);

                if (list.Any())
                {
                    var dtoList = new List<CreditNoteDto>();

                    foreach (var entity in list)
                    {
                        var customer = entity.CustomerId == null ? null : await _customerRepository.GetByIdAsync((int)entity.CustomerId);

                        dtoList.Add(new CreditNoteDto
                        {
                            Id = entity.Id,
                            CustomerId = entity.CustomerId,
                            CustomerName = $"{customer?.FirstName} {customer?.LastName}",
                            BillingAddress = entity.BillingAddress,
                            PlaceOfSupply = entity.PlaceOfSupply,
                            ShippingAddress = entity.ShippingAddress,
                            Subtotal = entity.Subtotal,
                            TaxableAmount = entity.TaxableAmount,
                            IGST = entity.IGST,
                            AutoRoundOff = entity.AutoRoundOff,
                            TotalAmount = entity.TotalAmount,
                            SpecialNotes = entity.SpecialNotes
                        });
                    }

                    response.Message = "Successfully retrieved";
                    response.Status = "Success";
                    response.Model = dtoList;
                    response.TotalCount = dtoList.Count;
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
