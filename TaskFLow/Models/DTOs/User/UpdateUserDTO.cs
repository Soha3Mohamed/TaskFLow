using TaskFLow.Models.Entities;

namespace TaskFLow.Models.DTOs.User
{
    public class UpdateUserDTO
    {
        public string Name { get; set; }
        public string Title { get; set; }// gonna leave it here to apply contains or fuzzy 
        public string Email { get; set; }

        public UserRole UserRole { get; set; }
        public DateTime Updated { get; set; }
    }
}
