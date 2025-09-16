using TaskFLow.Models.Entities;

namespace TaskFLow.Models.DTOs.User
{
    public class AuthResponseDTO
    {
        public int Id { get; set; }
        public string Role { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }

    }
}
