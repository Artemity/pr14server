using System;
using System.Collections.Generic;

namespace pr14server.DB;

public partial class Product
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Category { get; set; }

    public string? Manufacturer { get; set; }

    public virtual ICollection<StockItem> StockItems { get; set; } = new List<StockItem>();
}
