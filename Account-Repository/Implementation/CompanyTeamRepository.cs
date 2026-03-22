using Account_Data.Entities;
using Account_Repository.Interface;
using System.Data;
using System.Text.Json;

namespace Account_Repository.Implementation
{
    public class CompanyTeamRepository : ICompanyTeamRepository
    {
        //public async Task<(int, IEnumerable<CompanyTeam>)> GetCompanyTeamByCompany(int companyId, IDbConnection dbConnection)
        //{
        //    int returnStatus = 0;
        //    DynamicParameters param = new();
        //    param.Add("p_CompanyId", companyId);
        //    param.Add("p_ReturnStatus", returnStatus, DbType.Int32, ParameterDirection.Output);

        //    var teamInfo = await dbConnection.QueryAsync<CompanyTeam>(@"usp_getcompanyteambycompany", param, null, 30, commandType: CommandType.StoredProcedure);

        //    return (param.Get<int>("p_ReturnStatus"), teamInfo);
        //}
        //public async Task<int> Create(int companyId, CompanyTeam team, IDbConnection dbConnection)
        //{
        //    int returnStatus = 0;
        //    DynamicParameters param = new();
        //    param.Add("p_CompanyId", companyId);
        //    param.Add("p_Name", team.Name);
        //    param.Add("p_description", team.Description);
        //    param.Add("p_ReturnStatus", returnStatus, DbType.Int32, ParameterDirection.Output);

        //    await dbConnection.ExecuteAsync(@"usp_createcompanyteam", param, null, commandType: CommandType.StoredProcedure);

        //    return param.Get<int>("p_ReturnStatus");
        //}
        //public async Task<int> Update(int companyId, int teamId, CompanyTeam team, IDbConnection dbConnection)
        //{
        //    int returnStatus = 0;
        //    DynamicParameters param = new();
        //    param.Add("p_CompanyId", companyId);
        //    param.Add("p_TeamId", teamId);
        //    param.Add("p_Name", team.Name);
        //    param.Add("p_description", team.Description);
        //    param.Add("p_ReturnStatus", returnStatus, DbType.Int32, ParameterDirection.Output);

        //    await dbConnection.ExecuteAsync(@"usp_updatecompanyteam", param, null, commandType: CommandType.StoredProcedure);

        //    return param.Get<int>("p_ReturnStatus");
        //}
        //public async Task<int> Delete(int companyId, int teamId, IDbConnection dbConnection)
        //{
        //    int returnStatus = 0;
        //    DynamicParameters param = new();
        //    param.Add("p_TeamId", teamId);
        //    param.Add("p_CompanyId", companyId);
        //    param.Add("p_ReturnStatus", returnStatus, DbType.Int32, ParameterDirection.Output);

        //    await dbConnection.ExecuteAsync(@"usp_deletecompanyteam", param, null, commandType: CommandType.StoredProcedure);

        //    return param.Get<int>("p_ReturnStatus");
        //}

        //public async Task<CompanyTeam> GetCompanyTeam(int companyId, int teamId, IDbConnection dbConnection)
        //{
        //    DynamicParameters param = new();
        //    param.Add("p_CompanyId", companyId);
        //    param.Add("p_TeamId", teamId);

        //    return await dbConnection.QueryFirstAsync<CompanyTeam>(@"usp_getcompanyteam", param, null, 30, commandType: CommandType.StoredProcedure);
        //}

        //public async Task<IEnumerable<CompanyTeam>> GetCompanyTeams(int companyId, int[] teamIds, IDbConnection dbConnection)
        //{
        //    DynamicParameters param = new();
        //    param.Add("p_CompanyId", companyId);
        //    param.Add("p_TeamIds", JsonSerializer.Serialize(teamIds));

        //    return await dbConnection.QueryAsync<CompanyTeam>(@"usp_getcompanyteam_mutiple", param, null, 30, commandType: CommandType.StoredProcedure);
        //}

        //public async Task<IEnumerable<CompanyTeam>> GetMappedTeams(int companyId, int teamId, IDbConnection dbConnection)
        //{
        //    DynamicParameters param = new();
        //    param.Add("p_CompanyId", companyId);
        //    param.Add("p_TeamId", teamId);

        //    return await dbConnection.QueryAsync<CompanyTeam>(@"usp_getmappedteams", param, null, 30, commandType: CommandType.StoredProcedure);
        //}

        //public async Task<int> MapTeams(int companyId, int teamId, int userId, int[] mappedTeamIds, IDbConnection dbConnection)
        //{
        //    int returnStatus = 0;
        //    DynamicParameters param = new();
        //    param.Add("p_CompanyId", companyId);
        //    param.Add("p_TeamId", teamId);
        //    param.Add("p_UserId", userId);
        //    param.Add("p_MappedTeamIds", JsonSerializer.Serialize(mappedTeamIds));
        //    param.Add("p_ReturnStatus", returnStatus, DbType.Int32, ParameterDirection.Output);

        //    await dbConnection.ExecuteAsync(@"usp_mapteams", param, null, commandType: CommandType.StoredProcedure);

        //    return param.Get<int>("p_ReturnStatus");
        //}

        //public async Task<int> UnMapTeams(int companyId, int teamId, int[] mappedTeamIds, IDbConnection dbConnection)
        //{
        //    int returnStatus = 0;
        //    DynamicParameters param = new();
        //    param.Add("p_CompanyId", companyId);
        //    param.Add("p_TeamId", teamId);
        //    param.Add("p_MappedTeamIds", JsonSerializer.Serialize(mappedTeamIds));

        //    returnStatus = await dbConnection.ExecuteAsync(@"usp_unmapteams", param, null, commandType: CommandType.StoredProcedure);

        //    return returnStatus;
        //}
    }

}
