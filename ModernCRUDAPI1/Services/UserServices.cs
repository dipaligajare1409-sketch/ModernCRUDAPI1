using ModernCRUDAPI1.DTO.Response;
using ModernCRUDAPI1.Repositories;
using ModernCRUDAPI1.DTO.Request;
using ModernCRUDAPI1.Models;

namespace ModernCRUDAPI1.Services
{
    public class UserServices : IUserServices
    {
        private readonly IUserRepository _repo;
        private readonly ILogger<UserServices> _logger;
        public UserServices(IUserRepository repo, ILogger<UserServices> logger)
        {
            _repo = repo;
            _logger = logger;
        }
        public async Task<List<UserResponseDto>> GetAllAsync()
        {
            var user = await _repo.GetAllAsync();
            return user.Select(u => new UserResponseDto
            {
                Id = u.Id.ToString(),
                Name = u.Name,
                Email = u.Email,
            }).ToList();
        }
        public async Task<UserResponseDto> GetByIdAsync(int id)
        {
            var user = await _repo.GetByIdAsync(id);
            if (user == null) return null;

            return new UserResponseDto
            {
                Id = user.Id.ToString(),
                Name = user.Name,
                Email = user.Email,
            };
        }
        public async Task<UserResponseDto> AddAsync(CreateUserDto dto)
        {
            User user = new User()
            {
                Name = dto.Name,
                Email = dto.Email,
            };
            await _repo.AddAsync(user);
            _logger.LogInformation("User crested with {id}", user.Id);

            return new UserResponseDto
            {
                Id = user.Id.ToString(),
                Name = user.Name,
                Email = user.Email,
            };
        }
        public async Task<bool> UpdateAsync(int id, UpdateUserDto dto)
        {
            var user = await _repo.GetByIdAsync(id);
            if(user == null) return false;

            user.Name = dto.Name;

            await _repo.UpdateAsync(user);
            return true;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var user =await _repo.GetByIdAsync(id);
            if(user == null) return false;
            await _repo.DeleteAsync(user);
            return true;
        }
    }
}
