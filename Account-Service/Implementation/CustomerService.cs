using Account_Data.Entities;
using Account_Repository.Interface;
using Account_Service.Interface;
using Account_Service.Models.Dtos;
using Account_Service.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Account_Data.Model;

namespace Account_Service.Implementation
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repository;

        public CustomerService(ICustomerRepository repository)
        {
            _repository = repository;
        }

        // ============================
        // CREATE
        // ============================
        public async Task<ICommonResponse<object>> Create(CustomerRequestDto requestDto, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var entity = new Customer
                {
                    Type = requestDto.Type,
                    FirstName = requestDto.FirstName,
                    LastName = requestDto.LastName,
                    Email = requestDto.Email,
                    PhoneNo = requestDto.PhoneNo,
                    Address = requestDto.Address,
                    Country = requestDto.Country,
                    District = requestDto.District,
                    Pincode = requestDto.Pincode,
                    State = requestDto.State,
                    Gstin = requestDto.Gstin,
                    OpenBalance = requestDto.OpenBalance,
                    DueBalance = requestDto.DueBalance,
                    GstTwoDigit = requestDto.GstTwoDigit,
                    PanNumber = requestDto.PanNumber,
                    DateOfBirth = requestDto.DateOfBirth,
                    Anniversary = requestDto.Anniversary,

                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    CreatedBy = token.UserId,
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true
                };

                var id = await _repository.CreateAsync(entity);

                if (id > 0)
                {
                    response.Message = "Created successfully";
                    response.Status = "Success";
                    response.Model = new { Id = id };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Message = "Failed to create";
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
        // UPDATE
        // ============================
        public async Task<ICommonResponse<object>> Update(int id, CustomerRequestDto requestDto, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var entity = new Customer
                {
                    Id = id,
                    Type = requestDto.Type,
                    FirstName = requestDto.FirstName,
                    LastName = requestDto.LastName,
                    Email = requestDto.Email,
                    PhoneNo = requestDto.PhoneNo,
                    Address = requestDto.Address,
                    Country = requestDto.Country,
                    District = requestDto.District,
                    Pincode = requestDto.Pincode,
                    State = requestDto.State,
                    Gstin = requestDto.Gstin,
                    OpenBalance = requestDto.OpenBalance,
                    DueBalance = requestDto.DueBalance,
                    GstTwoDigit = requestDto.GstTwoDigit,
                    PanNumber = requestDto.PanNumber,
                    DateOfBirth = requestDto.DateOfBirth,
                    Anniversary = requestDto.Anniversary,

                    ModifiedBy = token.UserId,
                    ModifiedOn = DateTime.UtcNow,
                     
                };

                var affected = await _repository.UpdateAsync(entity);

                if (affected > 0)
                {
                    response.Message = "Updated successfully";
                    response.Status = "Success";
                    response.Model = new { Id = id };
                    response.TotalCount = 1;
                }
                else
                {
                    response.Message = "Failed to update";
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
        // GET BY ID
        // ============================
        public async Task<ICommonResponse<CustomerDto>> Get(int id, int companyId)
        {
            using ICommonResponse<CustomerDto> response = new CommonResponse<CustomerDto>();
            response.TotalCount = 0;

            try
            {
                var entity = await _repository.GetByIdAsync(id);

                if (entity != null)
                {
                    response.Message = "Successfully retrieved";
                    response.Status = "Success";

                    response.Model = new CustomerDto
                    {
                        Id = entity.Id,
                        Type = entity.Type,
                        FirstName = entity.FirstName,
                        LastName = entity.LastName,
                        Email = entity.Email,
                        PhoneNo = entity.PhoneNo,
                        Address = entity.Address,
                        Country = entity.Country,
                        District = entity.District,
                        Pincode = entity.Pincode,
                        State = entity.State,
                        Gstin = entity.Gstin,
                        OpenBalance = entity.OpenBalance,
                        DueBalance = entity.DueBalance,
                        GstTwoDigit = entity.GstTwoDigit,
                        PanNumber = entity.PanNumber,
                        DateOfBirth = entity.DateOfBirth,
                        Anniversary = entity.Anniversary
                    };

                    response.TotalCount = 1;
                }
                else
                {
                    response.Message = "Record not found";
                    response.Status = "Success";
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
        // GET LIST
        // ============================
        public async Task<ICommonResponse<IEnumerable<CustomerDto>>> GetList(int companyId, int? branchId, Filter filter)
        {
            using ICommonResponse<IEnumerable<CustomerDto>> response = new CommonResponse<IEnumerable<CustomerDto>>();
            response.TotalCount = 0;

            try
            {
                var entities = await _repository.GetAllAsync(filter, companyId, branchId);

                if (entities != null && entities.Any())
                {
                    response.Message = "Successfully retrieved";
                    response.Status = "Success";

                    response.Model = entities.Select(x => new CustomerDto
                    {
                        Id = x.Id,
                        Type = x.Type,
                        FirstName = x.FirstName,
                        LastName = x.LastName,
                        Email = x.Email,
                        PhoneNo = x.PhoneNo,
                        Address = x.Address,
                        Country = x.Country,
                        District = x.District,
                        Pincode = x.Pincode,
                        State = x.State,
                        Gstin = x.Gstin,
                        OpenBalance = x.OpenBalance,
                        DueBalance = x.DueBalance,
                        GstTwoDigit = x.GstTwoDigit,
                        PanNumber = x.PanNumber,
                        DateOfBirth = x.DateOfBirth,
                        Anniversary = x.Anniversary
                    });

                    response.TotalCount = entities.Count();
                }
                else
                {
                    response.Message = "No records found";
                    response.Status = "Success";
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
