using OrderManagmentSys.DAL.Entities;

namespace OrderManagmentSys.BLL.DTOs
{
    public record OrderDto : BaseDto
    {
        public Guid UserId { get; set; }
        public string ProductName { get; set; }
        public OrderStatus Status { get; set; }
        public ICollection<OrderItemDto> OrderItems { get; set; }

    }
}
