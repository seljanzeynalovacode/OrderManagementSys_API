namespace OrderManagmentSys.BLL.DTOs
{
    public record ProductDto : BaseDto   
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
    }
}
