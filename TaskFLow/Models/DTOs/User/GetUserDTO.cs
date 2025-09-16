using TaskFLow.Models.Entities;

namespace TaskFLow.Models.DTOs.User
{
    public class GetUserDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Title { get; set; }// gonna leave it here to apply contains or fuzzy 
        public string Email { get; set; }
        public UserRole UserRole { get; set; }
        public DateTime Created { get; set; }

        // ICollection<Project> Projects { get; set; } = new HashSet<Project>();
        public int ProjectsCount { get; set; }

        // public ICollection<Comment> Comments { get; set; } = new HashSet<Comment>();
        public int CommentsCount { get; set; }
        // public ICollection<Entities.Task> Tasks { get; set; } = new HashSet<Entities.Task>();

        public int TasksCount { get; set; }
    }

}
