using Account_Repository.Interface;
using Account_Service.Interface;
using Account_Service.Models.Dtos;
using Account_Service.Models;
using Account_Data.Entities;
using Azure;

namespace Account_Service.Implementation
{
    public class AddressService : IAddressService
    {
        private readonly IAddressRepository _addressRepository;

        public AddressService(IAddressRepository addressRepository)
        {
            _addressRepository = addressRepository;
        }

        public async Task<ICommonResponse<int>> Create(CreateAddressDto requestDto, TokenInfo token)
        {
            using ICommonResponse<int> response = new CommonResponse<int>();
            response.TotalCount = 0;

            try
            {
                var entity = new Address
                {
                     Type = requestDto.Type,
                    AddressLine1 = requestDto.AddressLine1,
                    AddressLine2 = requestDto.AddressLine2,
                    City = requestDto.City,
                    Country = requestDto.Country,
                    Pincode = requestDto.Pincode,
                    VatCode = requestDto.VatCode,
                    State = requestDto.State,                      
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = token.UserId,
                    IsActive = true,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId
                };

                var result = await _addressRepository.CreateAsync(entity, token.UserId);

                if (result > 0)
                {
                    response.Message = "Successfully Created";
                    response.Status = "Success";
                    response.Model = result;
                }
                else
                {
                    response.Message = "Unable to process";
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
        public async Task<ICommonResponse<int>> Update(CreateAddressDto requestDto, int id, TokenInfo token)
        {
            using ICommonResponse<int> response = new CommonResponse<int>();
            response.TotalCount = 0;
            try
            {
                var entity = new Address
                {
                    Type = requestDto.Type,
                    AddressLine1 = requestDto.AddressLine1,
                    AddressLine2 = requestDto.AddressLine2,
                    City = requestDto.City,
                    Country = requestDto.Country,
                    Pincode = requestDto.Pincode,
                    VatCode = requestDto.VatCode,
                    State = requestDto.State,
                    ModifiedOn = DateTime.UtcNow,
                    ModifiedBy = token.UserId,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId
                };

                var result = await _addressRepository.UpdateAsync(entity, token.UserId);

                if (result > 0)
                {
                    response.Message = "Successfully Updated";
                    response.Status = "Success";
                    response.Model = result;
                }
                else
                {
                    response.Message = "Unable to process";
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
        public async Task<ICommonResponse<AddressDto>> GetAddress(int id, int companyId)
        {
            using ICommonResponse<AddressDto> response = new CommonResponse<AddressDto>();
            response.TotalCount = 0;

            try
            {
                var entity = (await _addressRepository.GetAddressAsync(id, companyId)).FirstOrDefault();

                if (entity != null)
                {
                    response.Message = "Successfully retrieved";
                    response.Status = "Success";
                    response.Model = new AddressDto
                    {
                        Id = entity.Id,
                        Type = entity.Type,
                        AddressLine1 = entity.AddressLine1,
                        AddressLine2 = entity.AddressLine2,
                        Pincode = entity.Pincode,
                        City = entity.City,
                        State = entity.State,
                        Country = entity.Country,
                        VatCode = entity.VatCode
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

        public async Task<ICommonResponse<IEnumerable<AddressDto>>> GetAddressList(int companyId)
        {
            using ICommonResponse<IEnumerable<AddressDto>> response = new CommonResponse<IEnumerable<AddressDto>>();
            response.TotalCount = 0;

            try
            {
                var entities = await _addressRepository.GetAddressAsync(null, companyId);

                if (entities != null && entities.Any())
                {
                    response.Message = "Successfully retrieved";
                    response.Status = "Success";
                    response.Model = entities.Select(x => new AddressDto
                    {
                        Id = x.Id,
                        Type = x.Type,
                        AddressLine1 = x.AddressLine1,
                        AddressLine2 = x.AddressLine2,
                        Pincode = x.Pincode,
                        City = x.City,
                        State = x.State,
                        Country = x.Country,
                        VatCode = x.VatCode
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

    }
}
