using System;
using System.Collections.Generic;

namespace pr14server.DB;

public partial class Warehouse
{
    public int Id { get; set; }

    public string? Address { get; set; }

    public int? Phone { get; set; }

    public string? ManagerLastName { get; set; }

    public virtual ICollection<StockItem> StockItems { get; set; } = new List<StockItem>();
}
