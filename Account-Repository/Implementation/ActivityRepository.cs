using Account_Repository.Interface;
using System.Data;

namespace Account_Repository.Implementation
{
    public class ActivityRepository : IActivityRepository
    {
        public ActivityRepository()
        {
        }
        //public async Task<IEnumerable<Activity>> GetUserActivityData(int companyId, int userId, IDbConnection dbConnection)
        //{
        //    int returnStatus = 0;
        //    DynamicParameters param = new();
        //    param.Add("p_UserId", userId);
        //    param.Add("p_CompanyId", companyId);
        //    param.Add("p_ReturnStatus", returnStatus, DbType.Int32, ParameterDirection.Output);
        //    return await dbConnection.QueryAsync<Activity>(@"usp_getUsergctivitydata", param, null, 30, commandType: CommandType.StoredProcedure);
        //}
    }
}
