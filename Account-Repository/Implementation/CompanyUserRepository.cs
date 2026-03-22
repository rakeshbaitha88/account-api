using Account_Data.Entities;
using Account_Repository.Interface;
using System.Data;

namespace Account_Repository.Implementation
{
    public class CompanyUserRepository : ICompanyUserRepository
    {
        //public async Task<(int, IEnumerable<CompanyUser>)> GetCompanyUserByTeam(int teamId, IDbConnection dbConnection)
        //{
        //    int returnStatus = 0;
        //    DynamicParameters param = new();
        //    param.Add("p_TeamId", teamId);
        //    param.Add("p_ReturnStatus", returnStatus, DbType.Int32, ParameterDirection.Output);

        //    var teamInfo = await dbConnection.QueryAsync<CompanyUser>(@"usp_getcompanyuserbyteam", param, null, 30, commandType: CommandType.StoredProcedure);

        //    return (param.Get<int>("p_ReturnStatus"), teamInfo);
        //}
        //public async Task<(int, CompanyUser)> Invite(int companyId, UserInvite userInvite, int createdBy, IDbConnection dbConnection, IDbTransaction dbtransaction)
        //{
        //    int returnStatus = 0;
        //    DynamicParameters param = new();
        //    param.Add("p_Email", userInvite.Email);
        //    param.Add("p_UserType", userInvite.UserType);
        //    param.Add("p_ExpDays", userInvite.ExpDays);
        //    param.Add("p_ExpStartDate", userInvite.ExpStartDate);
        //    param.Add("p_ExpEndDate", userInvite.ExpEndDate);
        //    param.Add("p_TeamId", userInvite.TeamId);
        //    param.Add("p_CompanyId", companyId);
        //    param.Add("p_Designation", userInvite.Designation);
        //    param.Add("p_CreatedBy", createdBy);
        //    param.Add("p_ReturnStatus", returnStatus, DbType.Int32, ParameterDirection.Output);

        //    var userDetail = await dbConnection.QueryFirstOrDefaultAsync<CompanyUser>(@"usp_inviteuser", param, dbtransaction, 30, commandType: CommandType.StoredProcedure);

        //    return (param.Get<int>("p_ReturnStatus"), userDetail);
        //}
        //public async Task<int> Accept(int userId, int companyId, IDbConnection dbConnection)
        //{
        //    int returnStatus = 0;
        //    DynamicParameters param = new();
        //    param.Add("p_CompanyId", companyId);
        //    param.Add("p_UserId", userId);
        //    param.Add("p_ReturnValue", returnStatus, DbType.Int32, ParameterDirection.Output);

        //    await dbConnection.ExecuteAsync(@"usp_acceptcompanyinvitation", param, null, commandType: CommandType.StoredProcedure);

        //    return param.Get<int>("p_ReturnValue");
        //}
        //public async Task<(int, int, IEnumerable<CompanyUser>)> GetCompanyUser(int companyId, int pageNumber, int pageSize, string searchText, IDbConnection dbConnection)
        //{
        //    int returnStatus = 0;
        //    int totalCount = 0;

        //    DynamicParameters param = new();
        //    param.Add("p_CompanyId", companyId);
        //    param.Add("p_PageNumber", pageNumber);
        //    param.Add("p_PageSize", pageSize);
        //    param.Add("p_SearchText", searchText);
        //    param.Add("p_TotalCount", totalCount, DbType.Int32, ParameterDirection.Output);
        //    param.Add("p_ReturnValue", returnStatus, DbType.Int32, ParameterDirection.Output);

        //    var userDetail = await dbConnection.QueryAsync<CompanyUser>(@"usp_getusersbycompany", param, null, 30, commandType: CommandType.StoredProcedure);

        //    return (param.Get<int>("p_ReturnValue"), param.Get<int>("p_TotalCount"), userDetail);
        //}

        //public async Task<int> ChangeTeam(int userId, int teamId, int companyId, string designation, int createdBy, IDbConnection dbConnection)
        //{
        //    int returnStatus = 0;
        //    DynamicParameters param = new();
        //    param.Add("p_CompanyId", companyId);
        //    param.Add("p_TeamId", teamId);
        //    param.Add("p_UserId", userId);
        //    param.Add("p_Designation", designation);
        //    param.Add("p_CreatedBy", createdBy);
        //    param.Add("p_ReturnStatus", returnStatus, DbType.Int32, ParameterDirection.Output);

        //    returnStatus = await dbConnection.ExecuteAsync(@"usp_update_userteam", param, null, 30, commandType: CommandType.StoredProcedure);

        //    return param.Get<int>("p_ReturnStatus");
        //}

        //public async Task<int> ChangeTeamNew(int userId, int teamId, int companyId, string designation, int createdBy, string UserNo, string Department, int ReportingUserId,
        //    string LocationId, IDbConnection dbConnection)
        //{
        //    int returnStatus = 0;
        //    DynamicParameters param = new();
        //    param.Add("p_CompanyId", companyId);
        //    param.Add("p_TeamId", teamId);
        //    param.Add("p_UserId", userId);
        //    param.Add("p_Designation", designation);
        //    param.Add("p_CreatedBy", createdBy);
        //    param.Add("p_UserNo", UserNo);
        //    param.Add("p_Department", Department);
        //    param.Add("p_ReportingUserId", ReportingUserId);
        //    param.Add("p_LocationId", LocationId);
        //    param.Add("p_ReturnStatus", returnStatus, DbType.Int32, ParameterDirection.Output);

        //    returnStatus = await dbConnection.ExecuteAsync(@"usp_update_userteam_new", param, null, 30, commandType: CommandType.StoredProcedure);

        //    return param.Get<int>("p_ReturnStatus");
        //}

        //public async Task<CompanyUser> GetCompanyUserByUserId(int companyId, int userId, IDbConnection dbConnection)
        //{
        //    int returnStatus = 0;
        //    DynamicParameters param = new();
        //    param.Add("p_CompanyId", companyId);
        //    param.Add("p_UserId", userId);
        //    param.Add("p_ReturnValue", returnStatus, DbType.Int32, ParameterDirection.Output);

        //    return await dbConnection.QueryFirstAsync<CompanyUser>(@"usp_getcompanyusersbyuserid", param, null, 30, commandType: CommandType.StoredProcedure);
        //}

        //public async Task<(int, IEnumerable<CompanyUser>)> GetCompanyActiveUser(int companyId, IDbConnection dbConnection)
        //{
        //    int returnStatus = 0;
        //    DynamicParameters param = new();
        //    param.Add("p_CompanyId", companyId);
        //    param.Add("p_ReturnValue", returnStatus, DbType.Int32, ParameterDirection.Output);

        //    var userDetail = await dbConnection.QueryAsync<CompanyUser>(@"usp_getactiveusersbycompany", param, null, 30, commandType: CommandType.StoredProcedure);

        //    return (param.Get<int>("p_ReturnValue"), userDetail);
        //}
    }

}
