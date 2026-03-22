using Account_Repository.Interface;
using Account_Service.Interface;
using Account_Service.Models;
using Account_Service.Models.Dtos;
using Account_Data.Entities;
using Account_Data.Model;

namespace Account_Service.Implementation
{
    public class QuotationService : IQuotationService
    {
        private readonly IQuotationRepository _repository;
        private readonly ICustomerRepository _customerRepository;

        public QuotationService(IQuotationRepository repository, ICustomerRepository customerRepository)
        {
            _repository = repository;
            _customerRepository = customerRepository;
        }

        public async Task<ICommonResponse<object>> Create(CreateQuotationRequest req, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var quotation = new Quotation
                {
                    CustomerId = req.CustomerId,
                    QuotationNo = req.QuotationNo,
                    QuotationDate = req.QuotationDate,
                    ValidTill = req.ValidTill,
                    BillingAddress = req.BillingAddress,
                    ShippingAddress = req.ShippingAddress,
                    Remarks = req.Remarks,
                    CGSTAmount = req.CGSTAmount,
                    RoundOff = req.RoundOff,
                    SGSTAmount = req.SGSTAmount,
                    SubTotal = req.SubTotal,
                    TaxableAmount = req.TaxableAmount,
                    TotalAmount = req.TotalAmount,

                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = token.UserId,
                    IsActive = true
                };

                quotation.Items = req.Items.Select(x => new QuotationItem
                {
                    ProductOrServiceId = x.ProductOrServiceId,
                    Qty = x.Qty,
                    Rate = x.Rate,
                    ExclusiveRate = x.ExclusiveRate,
                    DiscountPercentage = x.DiscountPercentage,
                    DiscountAmount = x.DiscountAmount,
                    GSTRate = x.GSTRate,
                    GSTAmount = x.GSTAmount,
                    TotalAmount = x.TotalAmount,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = token.UserId,
                    IsActive = true
                }).ToList();

                int id = await _repository.CreateAsync(quotation);

                if (id > 0)
                {
                    response.Message = "Quotation created successfully";
                    response.Status = "Success";
                    response.Model = new { Id = id };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Message = "Failed to create quotation";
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

        public async Task<ICommonResponse<object>> Update(
            CreateQuotationRequest req, int quotationId, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var quotation = new Quotation
                {
                    Id = quotationId,
                    CustomerId = req.CustomerId,
                    QuotationNo = req.QuotationNo,
                    QuotationDate = req.QuotationDate,
                    ValidTill = req.ValidTill,
                    BillingAddress = req.BillingAddress,
                    ShippingAddress = req.ShippingAddress,
                    Remarks = req.Remarks,
                    CGSTAmount = req.CGSTAmount,
                    RoundOff = req.RoundOff,
                    SGSTAmount = req.SGSTAmount,
                    SubTotal = req.SubTotal,
                    TaxableAmount = req.TaxableAmount,
                    TotalAmount = req.TotalAmount,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    ModifiedOn = DateTime.UtcNow,
                    ModifiedBy = token.UserId
                };

                quotation.Items = req.Items.Select(x => new QuotationItem
                {
                    Id = x.Id ?? 0,
                    QuotationId = quotationId,
                    ProductOrServiceId = x.ProductOrServiceId,
                    Qty = x.Qty,
                    Rate = x.Rate,
                    ExclusiveRate = x.ExclusiveRate,
                    DiscountPercentage = x.DiscountPercentage,
                    DiscountAmount = x.DiscountAmount,
                    GSTRate = x.GSTRate,
                    GSTAmount = x.GSTAmount,
                    TotalAmount = x.TotalAmount,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    ModifiedOn = DateTime.UtcNow,
                    ModifiedBy = token.UserId
                }).ToList();

                int affected = await _repository.UpdateAsync(quotation);

                if (affected > 0)
                {
                    response.Message = "Quotation updated successfully";
                    response.Status = "Success";
                    response.Model = new { Id = quotationId };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Message = "Failed to update quotation";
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

        public async Task<ICommonResponse<QuotationDto>> GetQuotation(int companyId, int quotationId)
        {
            using ICommonResponse<QuotationDto> response = new CommonResponse<QuotationDto>();
            response.TotalCount = 0;

            try
            {
                var entity = await _repository.GetQuotationAsync(companyId, quotationId);

                if (entity != null)
                {
                    response.Message = "Successfully retrieved";
                    response.Status = "Success";
                    var customer = entity.CustomerId == null ? null : await _customerRepository.GetByIdAsync((int)entity.CustomerId);
                    response.Model = new QuotationDto
                    {
                        Id = entity.Id,
                        CustomerId = entity.CustomerId,
                        CustomerName = $"{customer?.FirstName} {customer?.LastName}",
                        QuotationNo = entity.QuotationNo,
                        QuotationDate = entity.QuotationDate,
                        ValidTill = entity.ValidTill,
                        BillingAddress = entity.BillingAddress,
                        ShippingAddress = entity.ShippingAddress,
                        Remarks = entity.Remarks,
                        CGSTAmount = entity.CGSTAmount,
                        RoundOff = entity.RoundOff,
                        SGSTAmount = entity.SGSTAmount,
                        SubTotal = entity.SubTotal,
                        TaxableAmount = entity.TaxableAmount,
                        TotalAmount = entity.TotalAmount,
                        Items = entity.Items.Select(i => new QuotationItemDto
                        {
                            Id = i.Id,
                            QuotationId = i.QuotationId,
                            ProductOrServiceId = i.ProductOrServiceId,
                            Qty = i.Qty,
                            Rate = i.Rate,
                            ExclusiveRate = i.ExclusiveRate,
                            DiscountPercentage = i.DiscountPercentage,
                            DiscountAmount = i.DiscountAmount,
                            GSTRate = i.GSTRate,
                            GSTAmount = i.GSTAmount,
                            TotalAmount = i.TotalAmount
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

        public async Task<ICommonResponse<IEnumerable<QuotationDto>>> GetQuotationList(int companyId, Filter filter)
        {
            using ICommonResponse<IEnumerable<QuotationDto>> response = new CommonResponse<IEnumerable<QuotationDto>>();
            response.TotalCount = 0;

            try
            {
                var entities = await _repository.GetQuotationListAsync(companyId, filter);

                if (entities.Any())
                {
                    response.Message = "Successfully retrieved";
                    response.Status = "Success";

                    response.Model = entities.Select(q => new QuotationDto
                    {
                        Id = q.Id,
                        CustomerId = q.CustomerId,
                        CustomerName = GetCustomer(q.CustomerId),
                        QuotationNo = q.QuotationNo,
                        QuotationDate = q.QuotationDate,
                        ValidTill = q.ValidTill,
                        BillingAddress = q.BillingAddress,
                        ShippingAddress = q.ShippingAddress,
                        Remarks = q.Remarks,
                        CGSTAmount = q.CGSTAmount,
                        RoundOff = q.RoundOff,
                        SGSTAmount = q.SGSTAmount,
                        SubTotal = q.SubTotal,
                        TaxableAmount = q.TaxableAmount,
                        TotalAmount = q.TotalAmount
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

        private string? GetCustomer(int? id)
        {
            if (id == null)
                return null;

            var customer = id == null ? null : _customerRepository.GetByIdAsync((int)id).Result;
            return $"{customer?.FirstName} {customer?.LastName}";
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
