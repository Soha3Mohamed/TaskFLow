using TaskFLow.Helpers;
using TaskFLow.Models.DTOs.Comment;
using TaskFLow.Models.DTOs.Task;

namespace TaskFLow.Services.Interfaces
{
    public interface ICommentService
    {
        

        ServiceResult<GetCommentDTO> GetComment(int taskId, int commentId);
        
        ServiceResult<List<GetCommentDTO>> GetUserComments(int userId);
        ServiceResult<GetCommentDTO> AddComment(int taskId, int userId, AddCommentDTO commentDTO);

        ServiceResult<GetCommentDTO> UpdateComment(int taskId, int commentId, AddCommentDTO commentDTO);

        ServiceResult<bool> DeleteComment(int taskId, int commentId);
    }
}
