using System.ComponentModel.DataAnnotations.Schema;

namespace TaskFLow.Models.Entities
{
    public class Project
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        public int Version { get; set; }

        [ForeignKey("User")]
        public int AdminId { get; set; }
        public User User { get; set; }

        public ICollection<Task> Tasks { get; set; } = new HashSet<Task>();
    }
}
