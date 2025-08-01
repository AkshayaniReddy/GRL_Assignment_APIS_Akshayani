using System.Collections.Generic;
using System.Threading.Tasks;
using TaskHub.Models.Entities;
using TaskHub.Models.DTOs;

namespace TaskHub.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<User> GetUserByIdAsync(int id);
        Task<User> CreateUserAsync(UserDTO dto);
        Task<bool> UpdateUserAsync(int id, UserDTO dto);
        Task<bool> DeleteUserAsync(int id);
    }
}
