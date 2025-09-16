using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using TaskFLow.Helpers;
using TaskFLow.Models.Data;
using TaskFLow.Models.DTOs.Comment;
using TaskFLow.Models.DTOs.Project;
using TaskFLow.Models.DTOs.Task;
using TaskFLow.Models.DTOs.User;
using TaskFLow.Models.Entities;
using TaskFLow.Services.Interfaces;

namespace TaskFLow.Services.Implementation
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly string _key = "YourSuperVerySecurityKeyTest12345678";

        public UserService(ApplicationDbContext dbContext)
        {
            this._dbContext = dbContext;
        }
        public ServiceResult<AuthResponseDTO> Register(AddUserDTO userDto)
        {
            var userExists = _dbContext.Users.FirstOrDefault(U=>U.Email == userDto.Email);
            if (userExists != null)
            {
                return ServiceResult<AuthResponseDTO>.Fail("User With This Email Already Exists");
            }
            var user = new User
            {
                Name = userDto.Name,
                Title = userDto.Title,
                UserRole = userDto.UserRole,
                Email = userDto.Email,
                PasswordHash = PasswordHelper.Hash(userDto.Password),
                Created = DateTime.UtcNow,
                Updated = DateTime.UtcNow,
            };
            _dbContext.Users.Add(user);
            _dbContext.SaveChanges();
            var responseDto = GenerateTokens(user);
            return responseDto;

        }//---------------------
        public ServiceResult<AuthResponseDTO> Login(AuthRequestDTO userRequestDto)
        {
            var user = _dbContext.Users.FirstOrDefault(U=>U.Email == userRequestDto.Email);
            if(user == null)
            {
                return ServiceResult<AuthResponseDTO>.Fail("User With This Email Doesn't Exist");
            }
            if(!PasswordHelper.VerifyPassword(user.PasswordHash, userRequestDto.Password))
            {
                return ServiceResult<AuthResponseDTO>.Fail("Wrong Email or Password");//actually it is the password but security and stuff
            }
            var responseDto = GenerateTokens(user);
           
            return responseDto;
        }//-----------------
        public ServiceResult<RefreshResponseDto> Logout(int userId)
        {
            var user = _dbContext.Users.Find(userId);
            user.RefreshToken = null;
            user.RefreshTokenExpiry = null;
            _dbContext.SaveChanges();
            var refreshDto = new RefreshResponseDto
            {
                RefreshToken = user.RefreshToken,
                RefreshTokenExpiry = (DateTime)user.RefreshTokenExpiry
            };
            return ServiceResult<RefreshResponseDto>.Ok(refreshDto);
        }
            public ServiceResult<AuthResponseDTO> GenerateTokens(User user)
        {
            var accessToken = GenerateAccessToken(user);
            var refreshToken = GenerateRefreshToken();
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            _dbContext.SaveChanges();
            return ServiceResult<AuthResponseDTO>.Ok(new AuthResponseDTO
            {
                Email = user.Email,
                Role = user.UserRole.ToString(),
                AccessToken = accessToken,
                RefreshToken = refreshToken,

            });
        }
        public ServiceResult<AuthResponseDTO> RefreshToken(RefreshRequestDto refreshDto)
        {
            var user = _dbContext.Users.FirstOrDefault(u =>
                u.RefreshToken == refreshDto.RefreshToken &&
                u.RefreshTokenExpiry > DateTime.UtcNow);

            if (user == null)
                return ServiceResult<AuthResponseDTO>.Fail("Invalid or expired refresh token");

            var tokens = GenerateTokens(user);
            return tokens;
        }

        //
        public ServiceResult<List<GetUserDTO>> GetAllUsers()
        {
            var users = _dbContext.Users.ToList();
            if (users.Count <= 0)
            {
                return ServiceResult<List<GetUserDTO>>.Fail($"No Users Were Found.");
            }
            var getUsersDto = users.Select(u => new GetUserDTO
            {
                Id = u.Id,
                Name = u.Name,
                Title = u.Title,
                UserRole = u.UserRole,
                Email = u.Email,
                Created = u.Created,
                ProjectsCount = u.Projects.Count,
                TasksCount = u.Tasks.Count,
                CommentsCount = u.Comments.Count,

            }).ToList();
            return ServiceResult<List<GetUserDTO>>.Ok(getUsersDto);
        }//----------------------

        public ServiceResult<GetUserDTO> GetCurrentUser(int userId)
        {
            var user = _dbContext.Users.FirstOrDefault(U => U.Id == userId);
            if (user == null)
            {
                return ServiceResult<GetUserDTO>.Fail($"No Users Were Found With This Id: {userId}");// can this case happen ?!!!!!!!!!!!
            }
            var getUserDto = new GetUserDTO
            {
                Id = user.Id,
                Name = user.Name,
                Title = user.Title,
                UserRole = user.UserRole,
                Email = user.Email,
                Created = user.Created,
                ProjectsCount = user.Projects.Count,
                TasksCount = user.Tasks.Count,
                CommentsCount = user.Comments.Count,

            };
            return ServiceResult<GetUserDTO>.Ok(getUserDto);
        }//---------------------

        public ServiceResult<GetUserDTO> GetProjectUser(int projectId)
        {
            //every project has one user as he or she is the admin and so projects related to user are the ones he created as admin not the 
             //ones he is assigned to, instead there are tasks that are related to projects, that is the logic for now
            var project = _dbContext.Projects.FirstOrDefault(U => U.Id == projectId);
            if (project == null)
            {
                return ServiceResult<GetUserDTO>.Fail($"Project With This Id: {projectId} Isn't Found");
            }
            var projectUser = _dbContext.Users.FirstOrDefault(U => U.Id == project.AdminId);
            if (projectUser == null)
            {
                return ServiceResult<GetUserDTO>.Fail($"No Admin Is Assigned To This Project Now, Something Wrong Happened");
            }
        
            var getUserDto = new GetUserDTO
            {
                Id = projectUser.Id,
                Name = projectUser.Name,
                Title = projectUser.Title,
                UserRole = projectUser.UserRole,
                Email = projectUser.Email,
                Created = projectUser.Created,
                ProjectsCount = projectUser.Projects.Count,
                TasksCount = projectUser.Tasks.Count,
                CommentsCount = projectUser.Comments.Count,
            };
            return ServiceResult<GetUserDTO>.Ok(getUserDto);
        }//-------------------
    
        public ServiceResult<GetUserDTO> SearchUserByEmail(string email)
        {
            var user = _dbContext.Users.FirstOrDefault(U => U.Email == email);
            if (user == null)
            {
                return ServiceResult<GetUserDTO>.Fail($"No Users Were Found With This email: {email}");
            }
            var getUserDto = new GetUserDTO
            {
                Id = user.Id,
                Name = user.Name,
                Title = user.Title,
                UserRole = user.UserRole,
                Email = user.Email,
                Created = user.Created,
                ProjectsCount = user.Projects.Count,
                TasksCount = user.Tasks.Count,
                CommentsCount = user.Comments.Count,

            };
            return ServiceResult<GetUserDTO>.Ok(getUserDto);
        }//-----------------

        public ServiceResult<List<GetUserDTO>> SearchUsersByName(string name)
        {
            var users = _dbContext.Users.Where(U=>U.Name.Contains(name)).ToList();
            if(users.Count <= 0)
            {
                return ServiceResult<List<GetUserDTO>>.Fail($"No Users Were Found With This Name: {name}");
            }
            var getUsersDto = users.Select(u => new GetUserDTO
            {
                Id = u.Id,
                Name = u.Name,
                Title = u.Title,
                UserRole = u.UserRole,
                Email = u.Email,
                Created =u.Created,
                ProjectsCount = u.Projects.Count,
                TasksCount = u.Tasks.Count,
                CommentsCount = u.Comments.Count,
               
            }).ToList();
            return ServiceResult<List<GetUserDTO>>.Ok(getUsersDto);
        }//----------------
        public ServiceResult<GetUserDTO> UpdateUser(UpdateUserDTO userDto, int userId)
        {
            var user = _dbContext.Users.FirstOrDefault(u => u.Id == userId);
            if(user == null)
            {
                return ServiceResult<GetUserDTO>.Fail($"User With This Id: {userId} Doesn't Exist");
            }
            user.Name = userDto.Name;
            user.Title = userDto.Title;
            user.Email = userDto.Email;
            user.UserRole = userDto.UserRole;
            user.Updated = DateTime.UtcNow;
           
            _dbContext.SaveChanges();
            var getUserDTO = new GetUserDTO
            {
                Id = user.Id,
                Name = user.Name,
                Title = user.Title,
                UserRole = user.UserRole,
                Email = user.Email,
                Created = user.Created,
                ProjectsCount = user.Projects.Count,
                TasksCount = user.Tasks.Count,
                CommentsCount = user.Comments.Count,
            };
            return ServiceResult<GetUserDTO>.Ok(getUserDTO);
        }//-------------------

        public ServiceResult<bool> DeleteUser(int userId)
        {
            var user = _dbContext.Users.Find(userId);
            if (user == null)
            {
               return ServiceResult<bool>.Fail($"User with this Id {userId} doesn't exist");
            }
            _dbContext.Users.Remove(user);
            _dbContext.SaveChanges();
            return ServiceResult<bool>.Ok(true);
        }//------------------


        //
        //I intend to make 2 versions of this method, one for users and one for admins because admins have projects and comments i think 
         //or should i add all of them but users with 0 projects are known to be not admins and visa versa???

        public ServiceResult<UserProfileDTO> UserProfile(int userId)
        {
            var user = _dbContext.Users.Include(U=>U.Tasks)
                                      .ThenInclude(U=>U.Comments)
                                      .FirstOrDefault(U=>U.Id == userId);
            
            if (user == null)
            {
                return ServiceResult<UserProfileDTO>.Fail($"User With This Id: {userId} Doesn't Exist");
            }
            var userProfileDto = new UserProfileDTO
            {
                Id = user.Id,
                Name = user.Name,
                Title = user.Title,
                Email = user.Email,
                UserRole = user.UserRole,
                Created = user.Created,
                Projects = user.Projects.Select(P=> new GetProjectDTO
                {
                    Id=P.Id,
                    Name=P.Name,
                    Description=P.Description,
                    AdminId=P.Id,
                    TasksCount = P.Tasks.Count,

                }).ToList(),
                Tasks = user.Tasks.Select(T=> new GetTaskDTO
                {
                     Id = T.Id,
                     Name = T.Name,
                     Description = T.Description,
                     CreatedDate = T.CreatedDate,
                     UpdatedDate = T.UpdatedDate,
                     ProjectId = T.ProjectId,
                     UserId = T.UserId,
                    CommentsCount = T.Comments.Count,
                }).ToList(),
                Comments = user.Comments.Select(C=> new GetCommentDTO
                {
                     Id =C.Id,
                     Content = C.Content,
                     CreatedAt = C.CreatedAt,
                     UpdatedAt = C.UpdatedAt,
                     UserId = C.UserId,
                     TaskId = C.TaskId,
                }).ToList(),
            };
            return ServiceResult<UserProfileDTO>.Ok(userProfileDto);

        }//-----------------
        public ServiceResult<UserProfileDTO> ChangeEmail(int userId, string newEmail)
        {
            var user = _dbContext.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null)
            {
                return ServiceResult<UserProfileDTO>.Fail($"User With This Id: {userId} Doesn't Exist");
            }
            var existingEmailUser = _dbContext.Users.FirstOrDefault(u => u.Email == newEmail);
            if (existingEmailUser != null)
                return ServiceResult<UserProfileDTO>.Fail("Email already in use.");

            user.Email = newEmail;
            _dbContext.SaveChanges();
            return UserProfile(userId);//now that is a cool move!
        }//-------------------

        //i don't  understand what is the difference between reset password and change password, i always should write the old password first anyways!
        public ServiceResult<string> ChangePassword(int userId, string oldPassword, string newPassword)
        {
            var user = _dbContext.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null)
            {
                return ServiceResult<string>.Fail($"User With This Id: {userId} Doesn't Exist");
            }
            
            if(!PasswordHelper.VerifyPassword(PasswordHelper.Hash(oldPassword), oldPassword))
            {
                return ServiceResult<string>.Fail($"Wrong Password, Try again");
            }
            user.PasswordHash = PasswordHelper.Hash(newPassword);
            _dbContext.SaveChanges();
            return ServiceResult<string>.Ok($"Password Updated Successfully");
        }//-----------------

        public ServiceResult<string> ResetPassword(string email, string newPassword)
        {
            throw new NotImplementedException();
        }

        public string GenerateAccessToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.UserRole.ToString()),

            };

            var token = new JwtSecurityToken(
                issuer: "your-app",
                audience: "your-users",
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds
                );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        public string GenerateRefreshToken()
        {
            var randomBytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);
            return Convert.ToBase64String(randomBytes);
        }

    }
}
