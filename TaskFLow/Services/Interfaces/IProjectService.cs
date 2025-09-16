using TaskFLow.Helpers;
using TaskFLow.Models.DTOs.Project;
using TaskFLow.Models.DTOs.Task;

namespace TaskFLow.Services.Interfaces
{
    public interface IProjectService
    {
        ServiceResult<List<GetProjectDTO>> GetAllProjects(); //admin only like GetAllUsers
        ServiceResult<List<GetProjectDTO>> GetProjectByName(string projectName);
        ServiceResult<GetProjectDTO> GetProject(int projectId);
        ServiceResult<List<GetProjectDTO>> GetAdminProjects(int adminId);
        ServiceResult<List<GetTaskDTO>> GetProjectTasks(int projectId);


        ServiceResult<GetProjectDTO> AddProject(int adminId, AddProjectDTO projectDTO);

        //for update and delete, no one can do those actions unless he is the owner of the project
        ServiceResult<GetProjectDTO> UpdateProject(int adminId, int projectId, AddProjectDTO projectDTO);

        ServiceResult<bool> DeleteProject(int projectId, int adminId);


    }
}
