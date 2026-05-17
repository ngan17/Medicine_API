using System;
using System.Collections.Generic;

namespace Medicine_API.Entities;

public partial class InvoiceDetail
{
    public int Id { get; set; }

    public int InvoiceId { get; set; }

    public int BatchId { get; set; }

    public int Quantity { get; set; }

    public decimal? UnitPrice { get; set; }

    public decimal? TotalPrice { get; set; }

    public virtual MedicineBatch Batch { get; set; } = null!;

    public virtual Invoice Invoice { get; set; } = null!;
}
