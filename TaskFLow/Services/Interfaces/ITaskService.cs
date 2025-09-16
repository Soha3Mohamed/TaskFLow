using TaskFLow.Helpers;
using TaskFLow.Models.DTOs.Comment;
using TaskFLow.Models.DTOs.Task;

namespace TaskFLow.Services.Interfaces
{
    public interface ITaskService
    {
        ServiceResult<List<GetTaskDTO>> GetProjectTasks(int projectId);
        ServiceResult<List<GetTaskDTO>> GetUserTasks(int userId);
        ServiceResult<GetTaskDTO> GetTask(int projectId, int taskId);
        ServiceResult<List<GetCommentDTO>> GetTaskComments(int projectId, int taskId);
        ServiceResult<GetTaskDTO> AddTask(int projectId, int userId, AddTaskDTO taskDTO);

        ServiceResult<GetTaskDTO> UpdateTask(int projectId, int taskId, AddTaskDTO taskDTO);

        ServiceResult<bool> DeleteTask(int projectId, int taskId);

    }
}
