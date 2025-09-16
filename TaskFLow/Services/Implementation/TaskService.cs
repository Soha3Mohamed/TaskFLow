using Microsoft.EntityFrameworkCore;
using TaskFLow.Helpers;
using TaskFLow.Models.Data;
using TaskFLow.Models.DTOs.Comment;
using TaskFLow.Models.DTOs.Task;
using TaskFLow.Models.Entities;
using TaskFLow.Services.Interfaces;

namespace TaskFLow.Services.Implementation
{
    public class TaskService : ITaskService
    {
        private readonly ApplicationDbContext _dbContext;

        public TaskService(ApplicationDbContext dbContext)
        {
            this._dbContext = dbContext;
        }
        public ServiceResult<List<GetTaskDTO>> GetProjectTasks(int projectId)
        {
            var project = _dbContext.Projects.Include(p => p.Tasks).FirstOrDefault(p=>p.Id == projectId);
            if (project == null)
            {
                return ServiceResult<List<GetTaskDTO>>.Fail($"No Project Was Found With This Id:{projectId}");
            }
            var tasksDTO = project.Tasks.Select(t => new GetTaskDTO
            {
                Id = t.Id,
                Name = t.Name,
                Description = t.Description,
                ProjectId = t.ProjectId,
                UserId = t.UserId,
                CreatedDate = t.CreatedDate,
                UpdatedDate = t.UpdatedDate,
                CommentsCount = t.Comments.Count,

            }).ToList();
            return ServiceResult<List<GetTaskDTO>>.Ok(tasksDTO);
        }//--------------

        public ServiceResult<GetTaskDTO> GetTask(int projectId, int taskId)
        {
            var task = _dbContext.Tasks.FirstOrDefault(t => t.Id == taskId && t.ProjectId == projectId);
            if (task == null)
            {
                return ServiceResult<GetTaskDTO>.Fail($"There Is No Task With This Id: {taskId} And This Project Id: {projectId}");
            }
            var taskDTO = new GetTaskDTO
            {
                Id = task.Id,
                Name = task.Name,
                Description = task.Description,
                ProjectId = task.ProjectId,
                UserId = task.UserId,
                CreatedDate = task.CreatedDate,
                UpdatedDate = task.UpdatedDate,
                CommentsCount = task.Comments.Count,
            };
            return ServiceResult<GetTaskDTO>.Ok(taskDTO);
        }//----------------

        public ServiceResult<List<GetCommentDTO>> GetTaskComments(int projectId, int taskId)
        {
            var task = _dbContext.Tasks.Include(t => t.Comments).FirstOrDefault(t => t.Id == taskId && t.ProjectId == projectId);
            if (task == null)
            {
                return ServiceResult<List<GetCommentDTO>>.Fail($"There Is No Task With This Id: {taskId} And This Project Id: {projectId}");
            }
            var commentsDTO = task.Comments.Select(c => new GetCommentDTO
            {
                Id = c.Id,
                Content = c.Content,
                TaskId = taskId,
                UserId = c.UserId,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt,

            }).ToList();
            return ServiceResult<List<GetCommentDTO>>.Ok(commentsDTO);
        }//----------------

        public ServiceResult<List<GetTaskDTO>> GetUserTasks(int userId)
        {
            var user = _dbContext.Users.Include(u => u.Tasks).FirstOrDefault(u => u.Id == userId);
            if (user == null)
            {
                return ServiceResult<List<GetTaskDTO>>.Fail($"No User With This Id: {userId} Is Found");
            }
            var tasksDTO = user.Tasks.Select(t => new GetTaskDTO
            {
                Id = t.Id,
                Name = t.Name,
                Description = t.Description,
                ProjectId = t.ProjectId,
                UserId = t.UserId,
                CreatedDate = t.CreatedDate,
                UpdatedDate = t.UpdatedDate,
                CommentsCount = t.Comments.Count,

            }).ToList();
            return ServiceResult<List<GetTaskDTO>>.Ok(tasksDTO);
        }//------------------

        public ServiceResult<GetTaskDTO> AddTask(int projectId,int userId, AddTaskDTO taskDTO)
        {
            var project = _dbContext.Projects.FirstOrDefault(p=>p.Id == projectId);
            if (project == null)
            {
                return ServiceResult<GetTaskDTO>.Fail($"No Project Was Found With This Id:{projectId}");
            }
            var task = new Models.Entities.Task
            {
                Name = taskDTO.Name,
                Description = taskDTO.Description,
                ProjectId = projectId,
                UserId = userId,
                CreatedDate = DateTime.UtcNow,
                UpdatedDate = DateTime.UtcNow,
               
            };
            _dbContext.Tasks.Add(task);
            _dbContext.SaveChanges();

            var getTaskDTO = new GetTaskDTO
            {
                Id = task.Id,
                Name = task.Name,
                Description = task.Description,
                ProjectId = task.ProjectId,
                UserId = task.UserId,
                CreatedDate = task.CreatedDate,
                UpdatedDate = task.UpdatedDate,
                CommentsCount = task.Comments.Count,
            };
            return ServiceResult<GetTaskDTO>.Ok(getTaskDTO);

        }//----------------------
        public ServiceResult<GetTaskDTO> UpdateTask(int projectId, int taskId, AddTaskDTO taskDTO)
        {
            var task = _dbContext.Tasks.FirstOrDefault(t => t.Id == taskId && t.ProjectId == projectId);
            if (task == null)
            {
                return ServiceResult<GetTaskDTO>.Fail($"There Is No Task With This Id: {taskId} And This Project Id: {projectId}");
            }
            task.Name = taskDTO.Name;
            task.Description = taskDTO.Description;
            task.UpdatedDate = DateTime.UtcNow;
            _dbContext.SaveChanges();

            var getTaskDTO = new GetTaskDTO
            {
                Id = task.Id,
                Name = task.Name,
                Description = task.Description,
                ProjectId = task.ProjectId,
                UserId = task.UserId,
                CreatedDate = task.CreatedDate,
                UpdatedDate = task.UpdatedDate,
                CommentsCount = task.Comments.Count,
            };
            return ServiceResult<GetTaskDTO>.Ok(getTaskDTO);
        }//-----------------

        public ServiceResult<bool> DeleteTask(int projectId, int taskId)
        {
            var task = _dbContext.Tasks.FirstOrDefault(t => t.Id == taskId && t.ProjectId == projectId);
            if (task == null)
            {
                return ServiceResult<bool>.Fail($"There Is No Task With This Id: {taskId} And This Project Id: {projectId}");
            }
            _dbContext.Tasks.Remove(task);
            _dbContext.SaveChanges();
            return ServiceResult<bool>.Ok(true);
        }//------------------------
    }
}
