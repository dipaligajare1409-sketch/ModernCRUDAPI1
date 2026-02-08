using ModernCRUDAPI1.DTO.Request;
using ModernCRUDAPI1.DTO.Response;

namespace ModernCRUDAPI1.Services
{
    public interface IUserServices
    {
        Task<List<UserResponseDto>> GetAllAsync();
        Task<UserResponseDto> GetByIdAsync(int id);
        Task<UserResponseDto> AddAsync(CreateUserDto dto);
        Task<bool> UpdateAsync(int id, UpdateUserDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
