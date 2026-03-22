using Account_Data.Entities;
using Account_Repository.Interface;
using Account_Service.Interface;
using Account_Service.Models.Dtos;
using Account_Service.Models;
using Account_Data.Model;

namespace Account_Service.Implementation
{
    public class SaleInvoiceService : ISaleInvoiceService
    {
        private readonly ISaleInvoiceRepository _repository;

        public SaleInvoiceService(ISaleInvoiceRepository repository)
        {
            _repository = repository;
        }

        public async Task<ICommonResponse<object>> Create(SaleInvoiceRequestDto requestDto, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var entity = new SaleInvoice
                {
                    CustomerId = requestDto.CustomerId,
                    MobileNo = requestDto.MobileNo,
                    Email = requestDto.Email,
                    BillingAddress = requestDto.BillingAddress,
                    PlaceOfSupply = requestDto.PlaceOfSupply,
                    ShippingAddress = requestDto.ShippingAddress,
                    InvoiceNo = requestDto.InvoiceNo,
                    InvoiceDate = requestDto.InvoiceDate,
                    DueDate = requestDto.DueDate,
                    Remarks = requestDto.Remarks,
                    Subtotal = requestDto.Subtotal,
                    VATTax15Percentage = requestDto.VATTax15Percentage,
                    Discount = requestDto.Discount,
                    NetAmount = requestDto.NetAmount,
                    TotalDue = requestDto.TotalDue,
                };

                var id = await _repository.CreateAsync(entity);

                if (id > 0)
                {
                    response.Message = "Sale invoice created successfully";
                    response.Status = "Success";
                    response.Model = new { Id = id };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Message = "Failed to create sale invoice";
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

        public async Task<ICommonResponse<object>> Update(int id, SaleInvoiceRequestDto requestDto, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var entity = new SaleInvoice
                {
                    Id = id,
                    CustomerId = requestDto.CustomerId,
                    MobileNo = requestDto.MobileNo,
                    Email = requestDto.Email,
                    BillingAddress = requestDto.BillingAddress,
                    PlaceOfSupply = requestDto.PlaceOfSupply,
                    ShippingAddress = requestDto.ShippingAddress,
                    InvoiceNo = requestDto.InvoiceNo,
                    InvoiceDate = requestDto.InvoiceDate,
                    DueDate = requestDto.DueDate,
                    Remarks = requestDto.Remarks,
                    Subtotal = requestDto.Subtotal,
                    VATTax15Percentage = requestDto.VATTax15Percentage,
                    Discount = requestDto.Discount,
                    NetAmount = requestDto.NetAmount,
                    TotalDue = requestDto.TotalDue,
                };

                var affected = await _repository.UpdateAsync(entity);

                if (affected > 0)
                {
                    response.Message = "Sale invoice updated successfully";
                    response.Status = "Success";
                    response.Model = new { Id = id };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Message = "Failed to update sale invoice";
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

        public async Task<ICommonResponse<SaleInvoiceDto>> Get(int id, int companyId)
        {
            using ICommonResponse<SaleInvoiceDto> response = new CommonResponse<SaleInvoiceDto>();
            response.TotalCount = 0;

            try
            {
                var entity = await _repository.GetByIdAsync(id);

                if (entity != null)
                {
                    response.Message = "Successfully retrieved";
                    response.Status = "Success";

                    response.Model = new SaleInvoiceDto
                    {
                        Id = entity.Id,
                        CustomerId = entity.CustomerId,
                        MobileNo = entity.MobileNo,
                        Email = entity.Email,
                        BillingAddress = entity.BillingAddress,
                        PlaceOfSupply = entity.PlaceOfSupply,
                        ShippingAddress = entity.ShippingAddress,
                        InvoiceNo = entity.InvoiceNo,
                        InvoiceDate = entity.InvoiceDate,
                        DueDate = entity.DueDate,
                        Remarks = entity.Remarks,
                        Subtotal = entity.Subtotal,
                        VATTax15Percentage = entity.VATTax15Percentage,
                        Discount = entity.Discount,
                        NetAmount = entity.NetAmount,
                        TotalDue = entity.TotalDue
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

        public async Task<ICommonResponse<IEnumerable<SaleInvoiceDto>>> GetList(int companyId, int? branchId, Filter filter)
        {
            using ICommonResponse<IEnumerable<SaleInvoiceDto>> response = new CommonResponse<IEnumerable<SaleInvoiceDto>>();
            response.TotalCount = 0;

            try
            {
                var entities = await _repository.GetAllAsync(companyId, branchId, filter);

                if (entities != null && entities.Any())
                {
                    response.Message = "Successfully retrieved";
                    response.Status = "Success";

                    response.Model = entities.Select(x => new SaleInvoiceDto
                    {
                        Id = x.Id,
                        CustomerId = x.CustomerId,
                        MobileNo = x.MobileNo,
                        Email = x.Email,
                        BillingAddress = x.BillingAddress,
                        PlaceOfSupply = x.PlaceOfSupply,
                        ShippingAddress = x.ShippingAddress,
                        InvoiceNo = x.InvoiceNo,
                        InvoiceDate = x.InvoiceDate,
                        DueDate = x.DueDate,
                        Remarks = x.Remarks,
                        Subtotal = x.Subtotal,
                        VATTax15Percentage = x.VATTax15Percentage,
                        Discount = x.Discount,
                        NetAmount = x.NetAmount,
                        TotalDue = x.TotalDue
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
