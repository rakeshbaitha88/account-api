using Account_Data.Entities;
using Account_Repository.Interface;
using Account_Service.Interface;
using Account_Service.Models.Dtos;
using Account_Service.Models;
using Account_Data.Model;

namespace Account_Service.Implementation
{
    public class SupportTicketService : ISupportTicketService
    {
        private readonly ISupportTicketRepository _repository;

        public SupportTicketService(ISupportTicketRepository repository)
        {
            _repository = repository;
        }

        // ============================
        // CREATE
        // ============================
        public async Task<ICommonResponse<object>> Create(SupportTicketRequestDto requestDto, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var entity = new SupportTicket
                {
                    AssignedToUserId = requestDto.AssignedToUserId,
                    Category = requestDto.Category,
                    ClosedOn = DateTime.UtcNow,
                    CreatedByUserId = token.UserId,
                    Description = requestDto.Description,
                    Priority = requestDto.Priority,
                    Status = requestDto.Status,
                    TicketNo = requestDto.TicketNo,
                    Subject = requestDto.Subject,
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
        public async Task<ICommonResponse<object>> Update(int id, SupportTicketRequestDto requestDto, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var entity = new SupportTicket
                {
                    Id = id,
                    AssignedToUserId = requestDto.AssignedToUserId,
                    Category = requestDto.Category,
                    ClosedOn = DateTime.UtcNow,
                    CreatedByUserId = token.UserId,
                    Description = requestDto.Description,
                    Priority = requestDto.Priority,
                    Status = requestDto.Status,
                    TicketNo = requestDto.TicketNo,
                    Subject = requestDto.Subject,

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
        public async Task<ICommonResponse<SupportTicketDto>> Get(int id, int companyId)
        {
            using ICommonResponse<SupportTicketDto> response = new CommonResponse<SupportTicketDto>();
            response.TotalCount = 0;

            try
            {
                var entity = await _repository.GetByIdAsync(companyId, id);

                if (entity != null)
                {
                    response.Message = "Successfully retrieved";
                    response.Status = "Success";

                    response.Model = new SupportTicketDto
                    {
                        Id = id,
                        AssignedToUserId = entity.AssignedToUserId,
                        Category = entity.Category,
                        ClosedOn = entity.CreatedOn,
                        CreatedByUserId = entity.CreatedByUserId,
                        Description = entity.Description,
                        Priority = entity.Priority,
                        Status = entity.Status,
                        TicketNo = entity.TicketNo,
                        Subject = entity.Subject,
                        AssignedToUserName = "",
                        CreatedByUserName = "",
                        Attachments = entity.Attachments.Select(x => new SupportTicketAttachmentDto
                        {
                            CommentBy = x.CreatedBy,
                            CommentByName = "",
                            FileName = x.FileName,
                            FilePath = x.FilePath,
                            ContentType = x.ContentType,
                        }).ToList(),
                        Comments = entity.Comments.Select(x => new SupportTicketCommentDto
                        {
                            CommentBy = x.CreatedBy,
                            CommentByName = "",
                            Comment = x.Comment,
                        }).ToList()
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
        public async Task<ICommonResponse<IEnumerable<SupportTicketDto>>> GetList(int companyId, int? branchId, Filter filter)
        {
            using ICommonResponse<IEnumerable<SupportTicketDto>> response = new CommonResponse<IEnumerable<SupportTicketDto>>();
            response.TotalCount = 0;

            try
            {
                var entities = await _repository.GetListAsync(companyId, branchId, filter);

                if (entities != null && entities.Any())
                {
                    response.Message = "Successfully retrieved";
                    response.Status = "Success";

                    response.Model = entities.Select(x => new SupportTicketDto
                    {
                        Id = x.Id,
                        AssignedToUserId = x.AssignedToUserId,
                        Category = x.Category,
                        ClosedOn = x.CreatedOn,
                        CreatedByUserId = x.CreatedByUserId,
                        Description = x.Description,
                        Priority = x.Priority,
                        Status = x.Status,
                        TicketNo = x.TicketNo,
                        Subject = x.Subject,
                        AssignedToUserName = "",
                        CreatedByUserName = ""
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

        public async Task<ICommonResponse<object>> CreateCommentAsync(SupportTicketCommentRequestDto requestDto, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var entity = new SupportTicketComment
                {
                    SupportTicketId = requestDto.SupportTicketId,
                    Comment = requestDto.Comment,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    CreatedBy = token.UserId,
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true
                };

                var id = await _repository.CreateCommentAsync(entity);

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

        public async Task<ICommonResponse<object>> CreateAttachmentAsync(SupportTicketAttachmentRequestDto requestDto, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var entity = new SupportTicketAttachment
                {
                    SupportTicketId = requestDto.SupportTicketId,
                    FileName = requestDto.FileName,
                    FilePath = requestDto.FilePath,
                    ContentType = requestDto.ContentType,
                    CompanyId = token.CompanyId,
                    BranchId = token.BranchId,
                    CreatedBy = token.UserId,
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true
                };

                var id = await _repository.CreateAttachmentAsync(entity);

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

        public async Task<ICommonResponse<object>> DeleteCommentAsync(int id, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {                
                var affected = await _repository.DeleteCommentAsync(id, token.UserId);

                if (affected > 0)
                {
                    response.Message = "Deleted successfully";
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

        public async Task<ICommonResponse<object>> DeleteAttachmentAsync(int id, TokenInfo token)
        {
            using ICommonResponse<object> response = new CommonResponse<object>();

            try
            {
                var affected = await _repository.DeleteAttachmentAsync(id, token.UserId);

                if (affected > 0)
                {
                    response.Message = "Deleted successfully";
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
    }
}
