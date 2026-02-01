namespace pr14server.DTOs
{
    public partial class StockItemEditDTO
    {
        public int Id { get; set; }
        public int WarehouseId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}