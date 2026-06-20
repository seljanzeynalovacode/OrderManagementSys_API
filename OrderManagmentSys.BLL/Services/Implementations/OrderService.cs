using AutoMapper;
using OrderManagmentSys.BLL.DTOs;
using OrderManagmentSys.BLL.Services.Interfaces;
using OrderManagmentSys.DAL.Entities;
using OrderManagmentSys.DAL.Repository;

namespace OrderManagmentSys.BLL.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly IGenericRepository<Order> _orderRepo;
        private readonly IGenericRepository<OrderItem> _itemRepo;
        private readonly IMapper _mapper;

        public OrderService(
            IGenericRepository<Order> orderRepo,
            IGenericRepository<OrderItem> itemRepo,
            IMapper mapper)
        {
            _orderRepo = orderRepo;
            _itemRepo = itemRepo;
            _mapper = mapper;
        }

        public async Task AddAsync(OrderDto dto)
        {
            var entity = new Order
            {
                Id = Guid.NewGuid(),
                Status = OrderStatus.Pending
            };

            await _orderRepo.AddAsync(entity);

            if (dto.OrderItems != null)
            {
                foreach (var itemDto in dto.OrderItems)
                {
                    var item = new OrderItem
                    {
                        Id = Guid.NewGuid(),
                        OrderId = entity.Id,
                        ProductId = itemDto.ProductId,
                        Quantity = itemDto.Quantity,
                        Price = itemDto.Price
                    };

                    await _itemRepo.AddAsync(item);
                }
            }

            dto.Id = entity.Id;
        }

        public async Task DeleteAsync(Guid id)
        {
            await _orderRepo.DeleteAsync(id);
        }

        public async Task<IEnumerable<OrderDto>> GetAllAsync()
        {
            var orders = await _orderRepo.GetAllAsync();

            return orders.Select(o => new OrderDto
            {
                Id = o.Id,
                Status = o.Status,
                OrderItems = new List<OrderItemDto>()
            });
        }

        public async Task<OrderDto> GetByIdAsync(Guid id)
        {
            var order = await _orderRepo.GetByIdAsync(id);

            if (order == null)
                throw new KeyNotFoundException($"Order with id {id} not found.");

            var items = (await _itemRepo.GetAllAsync())
                .Where(i => i.OrderId == id)
                .Select(i => new OrderItemDto
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    Price = i.Price
                })
                .ToList();

            return new OrderDto
            {
                Id = order.Id,
                Status = order.Status,
                OrderItems = items
            };
        }

        public async Task UpdateAsync(OrderDto dto)
        {
            var entity = new Order
            {
                Id = dto.Id,
                Status = dto.Status
            };

            await _orderRepo.UpdateAsync(entity);

            // OrderItems update is not handled here.
        }
    }
}