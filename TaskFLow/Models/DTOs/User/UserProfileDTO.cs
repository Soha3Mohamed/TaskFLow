using TaskFLow.Models.DTOs.Comment;
using TaskFLow.Models.DTOs.Project;
using TaskFLow.Models.DTOs.Task;
using TaskFLow.Models.Entities;

namespace TaskFLow.Models.DTOs.User
{
    public class UserProfileDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Title { get; set; }// gonna leave it here to apply contains or fuzzy 
        public string Email { get; set; }
        public UserRole UserRole { get; set; }
        public DateTime Created { get; set; }

        public List<GetProjectDTO> Projects { get; set; } = new List<GetProjectDTO>();


        public ICollection<GetCommentDTO> Comments { get; set; } = new HashSet<GetCommentDTO>();
        public List<GetTaskDTO> Tasks { get; set; } = new List<GetTaskDTO>();
    }
}
