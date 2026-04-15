using System;
using System.Collections.Generic;

namespace cleaningcompany.Models;

public partial class OrderProduct
{
    public int Id { get; set; }

    public int? OrderId { get; set; }

    public int? ProductId { get; set; }

    public int Quantity { get; set; }

    public virtual Order? Order { get; set; }

    public virtual Product? Product { get; set; }

    public decimal ProductTotal
    {
        get
        {
            if (Product != null)
            {
                return Product.Price * Quantity;
            }
            return 0;
        }
    }
}