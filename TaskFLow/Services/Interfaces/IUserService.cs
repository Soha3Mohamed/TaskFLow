using TaskFLow.Helpers;
using TaskFLow.Models.DTOs.User;
using TaskFLow.Models.Entities;

namespace TaskFLow.Services.Interfaces
{
    public interface IUserService
    {
        //authentication and authorization
        ServiceResult<AuthResponseDTO> Register(AddUserDTO userDto);
        ServiceResult<AuthResponseDTO> Login(AuthRequestDTO userRequestDto);

        ServiceResult<RefreshResponseDto> Logout(int userId);
        string GenerateAccessToken(User user);//after successful login 
        string GenerateRefreshToken();
        public ServiceResult<AuthResponseDTO> GenerateTokens(User user);
        public ServiceResult<AuthResponseDTO> RefreshToken(RefreshRequestDto refreshDto);


        //rest of CRUD
        ServiceResult<GetUserDTO> GetCurrentUser(int userId);
        ServiceResult<List<GetUserDTO>> GetAllUsers(); //Admin Only ( won't be used i think) 
        ServiceResult<GetUserDTO> GetProjectUser(int projectId); //Admin Only
        ServiceResult<GetUserDTO> SearchUserByEmail(string email);
        ServiceResult<List<GetUserDTO>> SearchUsersByName(string name);
        ServiceResult<GetUserDTO> UpdateUser(UpdateUserDTO userDto, int userId);
        ServiceResult<bool> DeleteUser(int userId);

        // Account management
        ServiceResult<string> ChangePassword(int userId, string oldPassword, string newPassword);
        ServiceResult<UserProfileDTO> ChangeEmail(int userId, string newEmail);
        ServiceResult<string> ResetPassword(string email, string newPassword);

        ServiceResult<UserProfileDTO> UserProfile(int userId);

    }
}
