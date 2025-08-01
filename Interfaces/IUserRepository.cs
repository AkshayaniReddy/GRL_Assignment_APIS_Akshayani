using System.Collections.Generic;
using System.Threading.Tasks;
using TaskHub.Models.Entities;

namespace TaskHub.Interfaces
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllAsync();
       Task<User?> GetByIdAsync(int id);

        Task AddAsync(User user);
        void Update(User user);
        void Delete(User user);
        Task SaveAsync(); // <- updated line added
    }
}
