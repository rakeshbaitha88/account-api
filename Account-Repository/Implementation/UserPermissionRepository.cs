using Account_Data.Entities;
using Account_Repository.Interface;
using System.Data;

namespace Account_Repository.Implementation
{
    public class UserPermissionRepository : IUserPermissionRepository
    {
        //public async Task<(int, IEnumerable<UserPermission>)> GetAll(int UserId, IDbConnection dbConnection)
        //{
        //    int returnStatus = 0;
        //    DynamicParameters param = new();
        //    param.Add("p_UserId", UserId);
        //    param.Add("p_ReturnStatus", returnStatus, DbType.Int32, ParameterDirection.Output);
        //    var permissions = await dbConnection.QueryAsync<UserPermission>(@"usp_getalluserpermissions", param, null, 30, commandType: CommandType.StoredProcedure);

        //    return (param.Get<int>("p_ReturnStatus"), permissions);
        //}
    }
}
