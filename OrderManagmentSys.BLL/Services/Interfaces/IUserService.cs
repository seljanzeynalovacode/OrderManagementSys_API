using OrderManagmentSys.BLL.DTOs;

namespace OrderManagmentSys.BLL.Services.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetAllAsync();
        Task<UserDto> GetByIdAsync(Guid id);
        Task AddAsync(UserDto dto);
        Task UpdateAsync(UserDto dto);
        Task DeleteAsync(Guid id);
    }
}
