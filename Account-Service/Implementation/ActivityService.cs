using Account_Data.Entities;
using Account_Service.Interface;
using System;
using Account_Repository.Interface;
using Account_Service.Models.Dtos;

namespace Account_Service.Implementation
{
    public class ActivityService : IActivityService
    {
        private readonly IActivityRepository _activityRepository;

        public ActivityService(IActivityRepository activityRepository)
        {
            _activityRepository = activityRepository;
        }

        //public Task<ICommonResponse<IEnumerable<ActivityDto>>> GetUserActivityData(int companyId, int userId)
        //{
        //    _activityRepository.GetUserActivityData(companyId, userId);
        //}
    }
}
