using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using TaskHub.Interfaces;
using TaskHub.Models.DTOs;
using TaskHub.Models.Entities;

namespace TaskHub.Services
{
    public class UserService : IUserService
    {
        private readonly Interfaces.IUserRepository _repo;
        private readonly IMapper _mapper;

        public UserService(Interfaces.IUserRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync() =>
            await _repo.GetAllAsync();

        public async Task<User> GetUserByIdAsync(int id)
        {
            var user = await _repo.GetByIdAsync(id);
            return user ?? throw new ArgumentException($"User with ID {id} not found.");
        }

        public async Task<User> CreateUserAsync(UserDTO dto)
        {
            var user = _mapper.Map<User>(dto);
            await _repo.AddAsync(user);
            await _repo.SaveAsync();
            return user;
        }

        public async Task<bool> UpdateUserAsync(int id, UserDTO dto)
        {
            var user = await _repo.GetByIdAsync(id);
            if (user == null) return false;

            _mapper.Map(dto, user);
            _repo.Update(user);
            await _repo.SaveAsync();
            return true;
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _repo.GetByIdAsync(id);
            if (user == null) return false;

            _repo.Delete(user);
            await _repo.SaveAsync();
            return true;
        }
    }
}