using OrderManagmentSys.BLL.DTOs;

namespace OrderManagmentSys.BLL.Services.Interfaces
{
    public interface IOrderService
    {

        Task<IEnumerable<OrderDto>> GetAllAsync();
        Task<OrderDto> GetByIdAsync(Guid id);
        Task AddAsync(OrderDto dto);
        Task UpdateAsync(OrderDto dto);
        Task DeleteAsync(Guid id);
    }
}

