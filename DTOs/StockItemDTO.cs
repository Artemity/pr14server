using pr14server.DB;

namespace pr14server.DTOs
{
    public partial class StockItemInfoDTO
    {
        public int Id { get; set; }
        public string WarehouseAddress { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }
        public int Quantity { get; set; }
        public string ManagerLastName { get; set; }

        public StockItemInfoDTO() { }

        public StockItemInfoDTO(StockItem value)
        {
            Id = value.Id;
            WarehouseAddress = value.Warehouse.Address;
            ProductName = value.Product.Name;
            Category = value.Product.Category;
            Quantity = value.Quantity;
            ManagerLastName = value.Warehouse.ManagerLastName;
        }
    }
}