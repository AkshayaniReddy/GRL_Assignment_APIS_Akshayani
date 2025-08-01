using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TaskHub.Interfaces;
using TaskHub.Models.Entities;
using TaskHub.Data;

namespace TaskHub.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<User>> GetAllAsync() =>
            await _context.Users.ToListAsync();

  public async Task<User?> GetByIdAsync(int id) =>
    await _context.Users.FindAsync(id);


        public async Task AddAsync(User user) =>
            await _context.Users.AddAsync(user);

        public void Update(User user) =>
            _context.Users.Update(user);

        public void Delete(User user) =>
            _context.Users.Remove(user);

        public async Task SaveAsync() =>
            await _context.SaveChangesAsync();
    }
}
