using System;
using System.Collections.Generic;

namespace cleaningcompany.Models;

public partial class Order
{
    public int Id { get; set; }

    public int? ClientId { get; set; }

    public int? ServiceId { get; set; }

    public DateOnly? OrderDate { get; set; }

    public string Address { get; set; } = null!;

    public decimal TotalPrice { get; set; }

    public string? Status { get; set; }

    public virtual User? Client { get; set; }

    public virtual ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();

    public virtual Service? Service { get; set; }
}
