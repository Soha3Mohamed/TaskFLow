using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using TaskFLow.Helpers;
using TaskFLow.Models.Data;
using TaskFLow.Models.DTOs.Comment;
using TaskFLow.Models.DTOs.Task;
using TaskFLow.Models.Entities;
using TaskFLow.Services.Interfaces;

namespace TaskFLow.Services.Implementation
{
    public class CommentService : ICommentService
    {
        private readonly ApplicationDbContext _dbContext;

        public CommentService(ApplicationDbContext dbContext)
        {
            this._dbContext = dbContext;
        }
        public ServiceResult<GetCommentDTO> GetComment(int taskId, int commentId)
        {
            var task = _dbContext.Tasks.Include(t=>t.Comments).FirstOrDefault(t=>t.Id ==taskId);
            if(task == null)
            {
                return ServiceResult<GetCommentDTO>.Fail($"No Task Was Found With This Id: {taskId}");
            }
            var comment = task.Comments.Where(c => c.Id == commentId).FirstOrDefault();
            if(comment == null)
            {
                return ServiceResult<GetCommentDTO>.Fail($"No Comment Was Found With This Id: {commentId}");
            }
            var commentDto = new GetCommentDTO
            {
                Content = comment.Content,
                TaskId = taskId,
                UserId = comment.UserId,
                CreatedAt = comment.CreatedAt,
                UpdatedAt = comment.UpdatedAt,
            };
            
            return ServiceResult<GetCommentDTO>.Ok(commentDto);
        }

        public ServiceResult<List<GetCommentDTO>> GetUserComments(int userId)
        {
            var user = _dbContext.Tasks.Include(u => u.Comments).FirstOrDefault(u => u.Id == userId);
            if (user == null)
            {
                return ServiceResult<List<GetCommentDTO>>.Fail($"No User Was Found With This Id: {userId}");
            }
            var commentsDto = user.Comments.Select(c => new GetCommentDTO
            {
                Content = c.Content,
                TaskId = c.TaskId,
                UserId = c.UserId,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt,
            }).ToList();
            return ServiceResult<List<GetCommentDTO>>.Ok(commentsDto);
        }
        public ServiceResult<GetCommentDTO> AddComment(int taskId,int userId, AddCommentDTO commentDTO)
        {
            var task = _dbContext.Tasks.Include(t => t.Comments).FirstOrDefault(t => t.Id == taskId);
            if (task == null)
            {
                return ServiceResult<GetCommentDTO>.Fail($"No Task Was Found With This Id: {taskId}");
            }
            var comment = new Comment
            {
                Content = commentDTO.Content,
                TaskId = taskId,
                UserId =userId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _dbContext.Comments.Add(comment);
            _dbContext.SaveChanges();

            var getCommentDTO = new GetCommentDTO
            {
                Content = comment.Content,
                TaskId = comment.TaskId,
                UserId = comment.UserId,
                CreatedAt = comment.CreatedAt,
                UpdatedAt = comment.UpdatedAt,
            };
            return ServiceResult<GetCommentDTO>.Ok(getCommentDTO);
        }

        public ServiceResult<GetCommentDTO> UpdateComment(int taskId,int commentId, AddCommentDTO commentDTO)
        {
            var task = _dbContext.Tasks.FirstOrDefault(t => t.Id == taskId);
            if (task == null)
            {
                return ServiceResult<GetCommentDTO>.Fail($"No Task Was Found With This Id: {taskId}");
            }
            var comment = _dbContext.Comments.FirstOrDefault(c => c.Id == commentId);
            if (comment == null)
            {
                return ServiceResult<GetCommentDTO>.Fail($"No Comment Was Found With This Id: {commentId}");
            }
            comment.Content = commentDTO.Content;
            comment.UpdatedAt = DateTime.UtcNow;
            _dbContext.SaveChanges();

            var getCommentDTO = new GetCommentDTO
            {
                Content = comment.Content,
                TaskId = comment.TaskId,
                UserId = comment.UserId,
                CreatedAt = comment.CreatedAt,
                UpdatedAt = comment.UpdatedAt,
            };
            return ServiceResult<GetCommentDTO>.Ok(getCommentDTO);
        }

        public ServiceResult<bool> DeleteComment(int taskId, int commentId)
        {
            var task = _dbContext.Tasks.FirstOrDefault(t => t.Id == taskId);
            if (task == null)
            {
                return ServiceResult<bool>.Fail($"No Task Was Found With This Id: {taskId}");
            }
            var comment = _dbContext.Comments.FirstOrDefault(c => c.Id == commentId);
            if (comment == null)
            {
                return ServiceResult<bool>.Fail($"No Comment Was Found With This Id: {commentId}");
            }
            _dbContext.Comments.Remove(comment);
            _dbContext.SaveChanges();
            return ServiceResult<bool>.Ok(true);
        }

    }
}
