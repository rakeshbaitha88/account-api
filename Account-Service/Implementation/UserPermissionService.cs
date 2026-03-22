using Account_Data.Entities;
using Account_Repository.Interface;
using Account_Service.Interface;
using Account_Service.Models.Dtos;

namespace Account_Service.Implementation
{
    public class UserPermissionService : IUserPermissionService
    {
        private readonly IUserPermissionRepository _repository;

        public UserPermissionService(IUserPermissionRepository repository)
        {
            _repository = repository;
        }

        //public Task<ICommonResponse<IEnumerable<UserPermissionDto>>> GetAll(int UserId)
        //{
        //    return _repository.GetAll(UserId);
        //}
    }
}
