
using Account_Data.Entities;
using Account_Repository.Interface;
using System.Data;

namespace Account_Repository.Implementation
{
    public class CompanyTeamPermissionRepository : ICompanyTeamPermissionRepository
    {
        //public async Task<(int, IEnumerable<CompanyTeamPermission>)> GetAll(int companyId, int teamId, int userId, IDbConnection dbConnection)
        //{
        //    int returnStatus = 0;
        //    DynamicParameters param = new();
        //    param.Add("p_CompanyId", companyId);
        //    param.Add("p_TeamId", teamId);
        //    param.Add("p_UserId", userId);
        //    param.Add("p_ReturnStatus", returnStatus, DbType.Int32, ParameterDirection.Output);
        //    var companyList = await dbConnection.QueryAsync<CompanyTeamPermission>(@"usp_getallcompanyteampermissions", param, null, 30, commandType: CommandType.StoredProcedure);

        //    return (param.Get<int>("p_ReturnStatus"), companyList);
        //}
        //public async Task<int> Add(int companyId, int teamId, string code, int userId, IDbConnection dbConnection, IDbTransaction dbtransaction)
        //{
        //    int returnStatus = 0;
        //    DynamicParameters param = new();
        //    param.Add("p_CompanyId", companyId);
        //    param.Add("p_TeamId", teamId);
        //    param.Add("p_Code", code);
        //    param.Add("p_UserId", userId);
        //    param.Add("p_ReturnStatus", returnStatus, DbType.Int32, ParameterDirection.Output);
        //    await dbConnection.ExecuteAsync(@"usp_addcompanyteampermission", param, dbtransaction, commandType: CommandType.StoredProcedure);
        //    return param.Get<int>("p_ReturnStatus");
        //}
        //public async Task<int> Delete(int companyId, int teamId, string code, int userId, IDbConnection dbConnection, IDbTransaction dbtransaction)
        //{
        //    int returnStatus = 0;
        //    DynamicParameters param = new();
        //    param.Add("p_CompanyId", companyId);
        //    param.Add("p_TeamId", teamId);
        //    param.Add("p_Code", code);
        //    param.Add("p_UserId", userId);
        //    param.Add("p_ReturnStatus", returnStatus, DbType.Int32, ParameterDirection.Output);
        //    await dbConnection.ExecuteAsync(@"usp_deletecompanyteampermission", param, dbtransaction, commandType: CommandType.StoredProcedure);
        //    return param.Get<int>("p_ReturnStatus");
        //}
    }

}
