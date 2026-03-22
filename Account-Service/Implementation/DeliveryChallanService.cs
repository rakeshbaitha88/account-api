using Account_Repository.Interface;
using Account_Service.Interface;
using Account_Service.Models;
using Account_Service.Models.Dtos;
using Account_Data.Entities;
using Account_Data.Model;

namespace Account_Service.Implementation
{
    public class DeliveryChallanService : IDeliveryChallanService
    {
        private readonly IDeliveryChallanRepository _repository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IUnitRepository _unitRepository;

        public DeliveryChallanService(IDeliveryChallanRepository repository, 
            ICustomerRepository customerRepository,
            IUnitRepository unitRepository)
        {
            _repository = repository;
            _customerRepository = customerRepository;
            _unitRepository = unitRepository;
        }

        // ========================================================
        // CREATE
        // ========================================================
        public async Task<ICommonResponse<object>> CreateAsync(
            DeliveryChallanRequestDto req,
            TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var dc = new DeliveryChallan
                {
                    CustomerId = req.CustomerId,
                    BillingAddress = req.BillingAddress,
                    ShippingAddress = req.ShippingAddress,
                     
                    ChallanNo = req.ChallanNo,
                    ChallanDate = req.ChallanDate,

                    PONo = req.PONo,
                    PODate = req.PODate,

                    SpecialNotes = req.SpecialNotes,
                    Subtotal = req.Subtotal,

                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = token.UserId,
                    IsActive = true
                };

                dc.Items = req.Items.Select(x => new DeliveryChallanItem
                {
                    ProductServiceId = x.ProductServiceId,
                    BatchNo = x.BatchNo,
                    MfgDate = x.MfgDate,
                    ExpDate = x.ExpDate,
                    MRP = x.MRP,
                    Qty = x.Qty,
                    UnitId = x.UnitId,
                    Amount = x.Amount,
                    QuotationNo = x.QuotationNo,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = token.UserId,
                    IsActive = true
                }).ToList();

                int id = await _repository.CreateAsync(dc);

                if (id > 0)
                {
                    response.Message = "Delivery Challan created successfully";
                    response.Status = "Success";
                    response.Model = new { Id = id };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Message = "Failed to create delivery challan";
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
            DeliveryChallanRequestDto req,
            int id,
            TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var dc = new DeliveryChallan
                {
                    Id = id,
                    CustomerId = req.CustomerId,
                    BillingAddress = req.BillingAddress,
                    ShippingAddress = req.ShippingAddress,
                    ChallanNo = req.ChallanNo,
                    ChallanDate = req.ChallanDate,
                    PONo = req.PONo,
                    PODate = req.PODate,
                    SpecialNotes = req.SpecialNotes,
                    Subtotal = req.Subtotal,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    ModifiedOn = DateTime.UtcNow,
                    ModifiedBy = token.UserId,
                };

                dc.Items = req.Items.Select(x => new DeliveryChallanItem
                {
                    Id = x.Id ?? 0, 
                    DeliveryChallanId = id,
                    QuotationNo = x.QuotationNo,
                    ProductServiceId = x.ProductServiceId,
                    BatchNo = x.BatchNo,
                    MfgDate = x.MfgDate,
                    ExpDate = x.ExpDate,
                    MRP = x.MRP,
                    Qty = x.Qty,
                    UnitId = x.UnitId,
                    Amount = x.Amount,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    ModifiedOn = DateTime.UtcNow,
                    ModifiedBy = token.UserId
                }).ToList();

                int affected = await _repository.UpdateAsync(dc);

                if (affected > 0)
                {
                    response.Message = "Delivery Challan updated successfully";
                    response.Status = "Success";
                    response.Model = new { Id = id };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Message = "Failed to update delivery challan";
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


        // ========================================================
        // GET BY ID
        // ========================================================
        public async Task<ICommonResponse<DeliveryChallanDto>> GetByIdAsync(int companyId, int id)
        {
            using ICommonResponse<DeliveryChallanDto> response = new CommonResponse<DeliveryChallanDto>();
            response.TotalCount = 0;

            try
            {
                var entity = await _repository.GetAsync(companyId, id);

                if (entity != null)
                {
                    response.Status = "Success";
                    response.Message = "Successfully retrieved";
                    var customer = entity.CustomerId == null ? null : await _customerRepository.GetByIdAsync((int)entity.CustomerId);
                    response.Model = new DeliveryChallanDto
                    {
                        Id = entity.Id,
                        CustomerId = entity.CustomerId,
                        CustomerName = $"{customer?.FirstName} {customer?.LastName}",
                        BillingAddress = entity.BillingAddress,
                        ShippingAddress = entity.ShippingAddress,
                        ChallanNo = entity.ChallanNo,
                        ChallanDate = entity.ChallanDate,
                        PONo = entity.PONo,
                        PODate = entity.PODate,
                        SpecialNotes = entity.SpecialNotes,
                        Subtotal = entity.Subtotal,
                        Items = entity.Items.Select(i => new DeliveryChallanItemDto
                        {
                            Id = i.Id,
                            ProductServiceId = i.ProductServiceId,
                            QuotationNo = i.QuotationNo,
                            BatchNo = i.BatchNo,
                            MfgDate = i.MfgDate,
                            ExpDate = i.ExpDate,
                            MRP = i.MRP,
                            Qty = i.Qty,
                            UnitId = i.UnitId,
                            Amount = i.Amount,
                            UnitName = GetUnit(i.UnitId, i.CompanyId, i.BranchId, new Filter())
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
        // GET ALL
        // ========================================================
        public async Task<ICommonResponse<IEnumerable<DeliveryChallanDto>>> GetListAsync(int companyId, int? branchId, Filter filter)
        {
            using ICommonResponse<IEnumerable<DeliveryChallanDto>> response =
                new CommonResponse<IEnumerable<DeliveryChallanDto>>();

            response.TotalCount = 0;

            try
            {
                var list = await _repository.GetListAsync(companyId, branchId, filter);

                if (list.Any())
                {
                    response.Status = "Success";
                    response.Message = "Successfully retrieved";

                    var dtoList = new List<DeliveryChallanDto>();

                    foreach (var entity in list)
                    {
                        var customer = entity.CustomerId == null ? null : await _customerRepository.GetByIdAsync((int)entity.CustomerId);

                        dtoList.Add(new DeliveryChallanDto
                        {
                            Id = entity.Id,
                            CustomerId = entity.CustomerId,
                            CustomerName = $"{customer?.FirstName} {customer?.LastName}",
                            BillingAddress = entity.BillingAddress,
                            ShippingAddress = entity.ShippingAddress,
                            ChallanNo = entity.ChallanNo,
                            ChallanDate = entity.ChallanDate,
                            PONo = entity.PONo,
                            PODate = entity.PODate,
                            SpecialNotes = entity.SpecialNotes,
                            Subtotal = entity.Subtotal
                        });
                    }

                    response.Model = dtoList;
                    response.TotalCount = list.Count();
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

        private string GetUnit(int? id, int companyId, int? branchId, Filter filter)
        {
            var unit = _unitRepository.GetAsync(id, companyId, branchId, filter).Result;
            if (unit.Any())
            {
                return unit.FirstOrDefault()?.Name;
            }
            return "";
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
