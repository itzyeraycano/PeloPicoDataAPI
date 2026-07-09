using Microsoft.EntityFrameworkCore;
using PeloPicoData.Core.Entities;
using PeloPicoData.Persistence.Interfaces;
using PeloPicoData.Persistencia.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PeloPicoData.Persistence.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByIdAsync(Guid id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<string?> GetUserRoleAsync(Guid id)
        {
            return await _context.Users
                .Where(u => u.Id == id)
                .Select(u => u.Role)
                .FirstOrDefaultAsync();
        }

        public async Task<string?> GetUserNameAsync(Guid id)
        {
            return await _context.Users
                .Where(u => u.Id == id)
                .Select(u => u.Name)
                .FirstOrDefaultAsync();
        }
        public async Task<User?> GetByPetIdAsync(Guid petId)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Pets.Any(p => p.Id == petId));
        }
        public async Task<User?> GetByFarmIdAsync(Guid farmId)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Farms.Any(f => f.Id == farmId));
        }
        public async Task<List<User>> GetAllAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsByEmailAsync(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }
        public async Task<User> GetByNameAsync(string name)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Name == name);
        }

        public async Task DeleteAsync(User user)
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }
    }
}