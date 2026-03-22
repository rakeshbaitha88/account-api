using Account_Repository.Interface;
using Account_Service.Interface;
using Account_Service.Models.Dtos;
using Account_Service.Models;
using Account_Data.Entities;
using Account_Data.Model;

namespace Account_Service.Implementation
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _companyRepository;

        public CompanyService(ICompanyRepository companyRepository)
        {
            _companyRepository = companyRepository;
        }

        public async Task<(ICommonResponse<object>, int)> Create(CreateCompanyDto dto, int? userId, bool isTrial = false)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();
            response.TotalCount = 0;
            int id = 0;

            try
            {
                var entity = new Company
                {
                    CompanyName = dto.CompanyName,
                    Address = dto.Address,
                    Country = dto.Country,
                    State = dto.State,
                    District = dto.District,
                    Pincode = dto.Pincode,
                    ContactNumber = dto.ContactNumber,
                    Email = dto.Email,
                    Website = dto.Website,
                    MSMENumber = dto.MSMENumber,
                    CompanyCIN = dto.CompanyCIN,
                    RegistrationType = dto.RegistrationType,
                    CurrencySymbol = dto.CurrencySymbol,
                    GSTNumber = dto.GSTNumber,
                    PanNumber = dto.PanNumber,
                    CompanyLogo = dto.CompanyLogo,
                    AuthorizedSign = dto.AuthorizedSign,
                    IsActive = true,
                    ValidUpto = isTrial ? DateTime.UtcNow.AddDays(7) : null
                };

                var result = await _companyRepository.CreateAsync(entity, userId ?? 0);

                if (result > 0)
                {
                    response.Message = "Company created successfully";
                    response.Status = "Success";
                    response.Model = new { CompanyId = result };
                    response.TotalCount = 1;
                    id = result;
                }
                else
                {
                    response.Message = "Unable to create company";
                    response.Status = "Failure";
                }
            }
            catch
            {
                response.Message = "Unable to process";
                response.Status = "Failure";
            }

            return (response, id);
        }

        public async Task<ICommonResponse<object>> Update(CreateCompanyDto dto, int companyId, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();
            response.TotalCount = 0;

            try
            {
                var entity = new Company
                {
                    CompanyName = dto.CompanyName,
                    Address = dto.Address,
                    Country = dto.Country,
                    State = dto.State,
                    District = dto.District,
                    Pincode = dto.Pincode,
                    ContactNumber = dto.ContactNumber,
                    Email = dto.Email,
                    Website = dto.Website,
                    MSMENumber = dto.MSMENumber,
                    CompanyCIN = dto.CompanyCIN,
                    RegistrationType = dto.RegistrationType,
                    CurrencySymbol = dto.CurrencySymbol,
                    GSTNumber = dto.GSTNumber,
                    PanNumber = dto.PanNumber,
                    CompanyLogo = dto.CompanyLogo,
                    AuthorizedSign = dto.AuthorizedSign
                };

                var result = await _companyRepository.UpdateAsync(entity, companyId, token.UserId);

                if (result > 0)
                {
                    response.Message = "Company updated successfully";
                    response.Status = "Success";
                    response.Model = new { Updated = true };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Message = "Company not found";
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

        public async Task<ICommonResponse<CompanyDto>> GetCompany(int companyId)
        {
            using ICommonResponse<CompanyDto> response = new CommonResponse<CompanyDto>();
            response.TotalCount = 0;

            try
            {
                var entity = await _companyRepository.GetCompanyAsync(companyId);

                if (entity != null)
                {
                    response.Message = "Successfully retrieved";
                    response.Status = "Success";

                    response.Model = new CompanyDto
                    {
                        Id = entity.Id,
                        CompanyName = entity.CompanyName,
                        Address = entity.Address,
                        Country = entity.Country,
                        State = entity.State,
                        District = entity.District,
                        Pincode = entity.Pincode,
                        ContactNumber = entity.ContactNumber,
                        Email = entity.Email,
                        Website = entity.Website,
                        MSMENumber = entity.MSMENumber,
                        CompanyCIN = entity.CompanyCIN,
                        RegistrationType = entity.RegistrationType,
                        CurrencySymbol = entity.CurrencySymbol,
                        GSTNumber = entity.GSTNumber,
                        PanNumber = entity.PanNumber,
                        CompanyLogo = entity.CompanyLogo,
                        AuthorizedSign = entity.AuthorizedSign,
                        ActivationKey = entity.ActivationKey,
                        ValidUpto = entity.ValidUpto,
                        IsActivationKeyActive = entity.IsActivationKeyActive,
                        IsActive = entity.IsActive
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

        public async Task<ICommonResponse<IEnumerable<CompanyDto>>> GetCompanyList(Filter filter)
        {
            using ICommonResponse<IEnumerable<CompanyDto>> response = new CommonResponse<IEnumerable<CompanyDto>>();
            response.TotalCount = 0;

            try
            {
                var entities = await _companyRepository.GetCompanyListAsync(filter);

                if (entities != null && entities.Any())
                {
                    response.Message = "Successfully retrieved";
                    response.Status = "Success";

                    response.Model = entities.Select(x => new CompanyDto
                    {
                        Id = x.Id,
                        CompanyName = x.CompanyName,
                        Address = x.Address,
                        Country = x.Country,
                        State = x.State,
                        District = x.District,
                        Pincode = x.Pincode,
                        ContactNumber = x.ContactNumber,
                        Email = x.Email,
                        Website = x.Website,
                        MSMENumber = x.MSMENumber,
                        CompanyCIN = x.CompanyCIN,
                        RegistrationType = x.RegistrationType,
                        CurrencySymbol = x.CurrencySymbol,
                        GSTNumber = x.GSTNumber,
                        PanNumber = x.PanNumber,
                        CompanyLogo = x.CompanyLogo,
                        AuthorizedSign = x.AuthorizedSign,
                        ActivationKey = x.ActivationKey,
                        ValidUpto = x.ValidUpto,
                        IsActivationKeyActive = x.IsActivationKeyActive,
                        IsActive = x.IsActive
                    });

                    response.TotalCount = entities.Count();
                }
                else
                {
                    response.Message = "No records found";
                    response.Status = "Success";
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
