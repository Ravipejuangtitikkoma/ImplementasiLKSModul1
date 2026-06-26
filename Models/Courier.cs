using System;
using System.Collections.Generic;

namespace Ekspedisi.Models;

public partial class Courier
{
    public int Id { get; set; }

    public string Nama { get; set; } = null!;

    public string NoHp { get; set; } = null!;

    public string Wilayah { get; set; } = null!;

    public virtual ICollection<Shipment> Shipments { get; set; } = new List<Shipment>();
}
