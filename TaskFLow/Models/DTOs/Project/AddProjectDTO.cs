using System.ComponentModel.DataAnnotations.Schema;

namespace TaskFLow.Models.DTOs.Project
{
    public class AddProjectDTO
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int Version { get; set; }
        public int AdminId { get; set; }
    }
}
