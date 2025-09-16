namespace TaskFLow.Models.Entities
{
    //is there is a customized enum that user can input. in a scenario where admin adds userROles specific to each project as technical , financial, etc
    public enum UserRole
    {
        Admin = 0, Member = 1
    }
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Title { get; set; }// gonna leave it here to apply contains or fuzzy 

        public UserRole UserRole { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public DateTime Created { get; set; } = DateTime.UtcNow;
        public DateTime Updated { get; set; } = DateTime.UtcNow;

        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiry { get; set; }

        public ICollection<Project> Projects { get; set; } = new HashSet<Project>();
        // public ICollection<Project> ProjectsAssigned { get; set; } = new HashSet<Project>();

        public ICollection<Comment> Comments { get; set; } = new HashSet<Comment>();
        public ICollection<Task> Tasks { get; set; } = new HashSet<Task>();

    }
}
