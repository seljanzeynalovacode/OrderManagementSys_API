namespace OrderManagmentSys.DAL.Entities
{
    public class User : BaseEntity
    {
        public string Name { get; set; }
        public ICollection<Order> Orders { get; set; }

    }
}
