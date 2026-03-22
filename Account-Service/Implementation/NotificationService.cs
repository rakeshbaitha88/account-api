using Account_Data.Entities;
using Account_Repository.Interface;
using Account_Service.Interface;
using Account_Service.Models.Dtos;
using Account_Service.Models;
using Account_Data.Model;

namespace Account_Service.Implementation
{
    public class NotificationService: INotificationService
    {
        private readonly INotificationRepository _repository;

        public NotificationService(INotificationRepository repository)
        {
            _repository = repository;
        }

        public async Task<ICommonResponse<int>> Create(NotificationRequest request, TokenInfo user)
        {
            using ICommonResponse<int> response = new CommonResponse<int>();
            response.TotalCount = 0;

            try
            {
                var entity = new Notification
                {
                    NotificationType = request.NotificationType,
                    NotificationTypeName = "", // Fill if needed
                    MessageId = request.MessageId,
                    Message = "", // Fill if needed
                    NotificationDate = request.NotificationDate,
                    NotificationMode = request.NotificationMode,
                    IsCompleted = request.IsCompleted,
                    WhatsAppNumber = request.WhatsAppNumber,
                    PhoneNumber = request.PhoneNumber,
                    Email = request.Email,
                    CompanyId = user.CompanyId,
                    BranchId = user.BranchId,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = user.UserId,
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

        public async Task<ICommonResponse<int>> Update(int id, NotificationRequest request, TokenInfo user)
        {
            using ICommonResponse<int> response = new CommonResponse<int>();
            response.TotalCount = 0;

            try
            {
                var entity = new Notification
                {
                    Id = id,
                    NotificationType = request.NotificationType,
                    NotificationTypeName = "", // Fill if needed
                    MessageId = request.MessageId,
                    Message = "", // Fill if needed
                    NotificationDate = request.NotificationDate,
                    NotificationMode = request.NotificationMode,
                    IsCompleted = request.IsCompleted,
                    WhatsAppNumber = request.WhatsAppNumber,
                    PhoneNumber = request.PhoneNumber,
                    Email = request.Email,
                    CompanyId = user.CompanyId,
                    BranchId = user.BranchId,
                    ModifiedOn = DateTime.UtcNow,
                    ModifiedBy = user.UserId,
                    IsActive = true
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

        public async Task<ICommonResponse<NotificationDto>> Get(int id, int companyId)
        {
            using ICommonResponse<NotificationDto> response = new CommonResponse<NotificationDto>();
            response.TotalCount = 0;

            try
            {
                var entity = (await _repository.GetAsync(id, companyId, null, new Filter())).FirstOrDefault();

                if (entity != null)
                {
                    response.Message = "Successfully retrieved";
                    response.Status = "Success";
                    response.Model = new NotificationDto
                    {
                        Id = entity.Id,
                        NotificationType = entity.NotificationType,
                        NotificationTypeName = entity.NotificationTypeName,
                        MessageId = entity.MessageId,
                        Message = entity.Message,
                        NotificationDate = entity.NotificationDate,
                        NotificationMode = entity.NotificationMode,
                        IsCompleted = entity.IsCompleted,
                        WhatsAppNumber = entity.WhatsAppNumber,
                        PhoneNumber = entity.PhoneNumber,
                        Email = entity.Email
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

        public async Task<ICommonResponse<IEnumerable<NotificationDto>>> GetList(int companyId, int? branchId, Filter filter)
        {
            using ICommonResponse<IEnumerable<NotificationDto>> response = new CommonResponse<IEnumerable<NotificationDto>>();
            response.TotalCount = 0;

            try
            {
                var entities = await _repository.GetAsync(null, companyId, branchId, filter);

                if (entities != null && entities.Any())
                {
                    response.Message = "Successfully retrieved";
                    response.Status = "Success";

                    response.Model = entities.Select(x => new NotificationDto
                    {
                        Id = x.Id,
                        NotificationType = x.NotificationType,
                        NotificationTypeName = x.NotificationTypeName,
                        MessageId = x.MessageId,
                        Message = x.Message,
                        NotificationDate = x.NotificationDate,
                        NotificationMode = x.NotificationMode,
                        IsCompleted = x.IsCompleted,
                        WhatsAppNumber = x.WhatsAppNumber,
                        PhoneNumber = x.PhoneNumber,
                        Email = x.Email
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

        public async Task<ICommonResponse<IEnumerable<NotificationTypeDto>>> GetNotificationTypeList(int companyId, int? branchId, Filter filter)
        {
            using ICommonResponse<IEnumerable<NotificationTypeDto>> response = new CommonResponse<IEnumerable<NotificationTypeDto>>();
            response.TotalCount = 0;

            try
            {
                var entities = await _repository.GetNotificationTypesAsync(companyId, branchId, filter);

                if (entities != null && entities.Any())
                {
                    response.Message = "Successfully retrieved";
                    response.Status = "Success";

                    response.Model = entities.Select(x => new NotificationTypeDto
                    {
                        Id = x.Id,
                        NotificationType = x.NotificationType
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
