namespace OrderManagmentSys.DAL.Entities
{
    public class Order : BaseEntity
    {
        public Guid UserId { get; set; }
        public User User { get; set; }
        public OrderStatus Status { get; set; }
        public ICollection<OrderItem> Items { get; set; }


    }
}

public enum OrderStatus
{
    Pending,
    Canceled,
    Accepted

}
