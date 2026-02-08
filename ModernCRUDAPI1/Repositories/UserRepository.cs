using ModernCRUDAPI1.Data;
using Microsoft.EntityFrameworkCore;
using ModernCRUDAPI1.Models;


namespace ModernCRUDAPI1.Repositories
{
    public class UserRepository : IUserRepository
    {
        public readonly AppDbContext _context;
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }
        //public async Task<List<User>> GetAllAsync() => await _context.users.ToListAsync();
        public async Task<List<User>> GetAllAsync() => await _context.users.ToListAsync();
        public async Task<User> GetByIdAsync(int id) => await _context.users.FirstOrDefaultAsync(x => x.Id == id);
        public async Task<User> AddAsync(User user)
        {
            _context.users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }
        public async Task UpdateAsync(User user)
        {
            _context.users.Update(user);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(User user)
        {
            _context.users.Remove(user);
            await _context.SaveChangesAsync();
        }

    }
}
