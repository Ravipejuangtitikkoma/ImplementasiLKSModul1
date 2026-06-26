using System;
using System.Collections.Generic;

namespace Ekspedisi.Models;

public partial class Shipment
{
    public int Id { get; set; }

    public string Resi { get; set; } = null!;

    public string NamaPenerima { get; set; } = null!;

    public string Status { get; set; } = null!;

    public int CourierId { get; set; }

    public virtual Courier Courier { get; set; } = null!;
}
