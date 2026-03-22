using Account_Data.Entities;
using Account_Repository.Interface;
using Account_Service.Interface;
using Account_Service.Models.Dtos;
using Account_Service.Models;
using System.ComponentModel.Design;
using Account_Data.Model;
namespace Account_Service.Implementation
{
    public class BranchService : IBranchService
    {
        private readonly IBranchRepository _repository;
        private readonly ICompanyRepository _companyRepository;

        public BranchService(IBranchRepository repository, ICompanyRepository companyRepository)
        {
            _repository = repository;
            _companyRepository = companyRepository;
        }

        public async Task<ICommonResponse<int>> Create(BranchRequest requestDto, TokenInfo token)
        {
            using ICommonResponse<int> response = new CommonResponse<int>();
            response.TotalCount = 0;

            try
            {
                var entity = new Branch
                {
                    BranchName = requestDto.BranchName,
                    CompanyId = token.CompanyId,
                    Address = requestDto.Address,
                    Country = requestDto.Country,
                    State = requestDto.State,
                    District = requestDto.District,
                    Pincode = requestDto.Pincode,
                    ContactNumber = requestDto.ContactNumber,
                    Email = requestDto.Email,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = token.UserId,
                    IsActive = true
                };

                var result = await _repository.CreateAsync(entity);

                if (result > 0)
                {
                    response.Message = "Successfully Created";
                    response.Status = "Success";
                    response.Model = result;
                    response.TotalCount = 1;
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

        public async Task<ICommonResponse<int>> Update(int id, BranchRequest requestDto, TokenInfo token)
        {
            using ICommonResponse<int> response = new CommonResponse<int>();
            response.TotalCount = 0;

            try
            {
                var entity = new Branch
                {
                    Id = id,
                    BranchName = requestDto.BranchName,
                    Address = requestDto.Address,
                    Country = requestDto.Country,
                    State = requestDto.State,
                    District = requestDto.District,
                    Pincode = requestDto.Pincode,
                    ContactNumber = requestDto.ContactNumber,
                    Email = requestDto.Email,
                    ModifiedOn = DateTime.UtcNow,
                    ModifiedBy = token.UserId
                };

                var result = await _repository.UpdateAsync(entity);

                if (result > 0)
                {
                    response.Message = "Successfully Updated";
                    response.Status = "Success";
                    response.Model = result;
                    response.TotalCount = 1;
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

        public async Task<ICommonResponse<BranchDto>> Get(int id)
        {
            using ICommonResponse<BranchDto> response = new CommonResponse<BranchDto>();
            response.TotalCount = 0;

            try
            {
                var entity = await _repository.GetAsync(id);

                if (entity != null)
                {
                    var company = await _companyRepository.GetCompanyAsync(entity.CompanyId);
                    response.Message = "Successfully retrieved";
                    response.Status = "Success";
                    response.Model = new BranchDto
                    {
                        Id = entity.Id ?? 0,
                        BranchName = entity.BranchName,
                        Address = entity.Address,
                        Country = entity.Country,
                        State = entity.State,
                        District = entity.District,
                        Pincode = entity.Pincode,
                        ContactNumber = entity.ContactNumber,
                        Email = entity.Email,
                        IsActive = entity.IsActive,
                        CompanyId = entity.CompanyId,
                        CompanyName = company?.CompanyName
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

        public async Task<ICommonResponse<IEnumerable<BranchDto>>> GetList(int companyId, Filter filter)
        {
            using ICommonResponse<IEnumerable<BranchDto>> response = new CommonResponse<IEnumerable<BranchDto>>();
            response.TotalCount = 0;

            try
            {
                var entities = await _repository.GetListAsync(companyId, filter);

                if (entities != null && entities.Any())
                {
                    var company = await _companyRepository.GetCompanyAsync(companyId);
                    response.Message = "Successfully retrieved";
                    response.Status = "Success";
                    response.Model = entities.Select(x => new BranchDto
                    {
                        Id = x.Id ?? 0,
                        BranchName = x.BranchName,
                        Address = x.Address,
                        Country = x.Country,
                        State = x.State,
                        District = x.District,
                        Pincode = x.Pincode,
                        ContactNumber = x.ContactNumber,
                        Email = x.Email,
                        IsActive = x.IsActive,
                        CompanyId = companyId,
                        CompanyName = company?.CompanyName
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
