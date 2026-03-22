
using Account_Data.Entities;
using Account_Service.Models.Dtos;
using Account_Service.Models;
using Account_Data.Model;

namespace Account_Service.Interface
{
    public interface IBranchService
    {
        Task<ICommonResponse<int>> Create(BranchRequest requestDto, TokenInfo token);
        Task<ICommonResponse<int>> Update(int id, BranchRequest requestDto, TokenInfo token);
        Task<ICommonResponse<BranchDto>> Get(int id);
        Task<ICommonResponse<IEnumerable<BranchDto>>> GetList(int companyId, Filter filter);
    }
}
