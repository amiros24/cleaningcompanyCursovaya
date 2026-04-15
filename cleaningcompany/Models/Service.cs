using System;
using System.Collections.Generic;

namespace cleaningcompany.Models;

public partial class Service
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public decimal Price { get; set; }

    public int DurationHours { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
