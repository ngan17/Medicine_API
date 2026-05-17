using System;
using System.Collections.Generic;

namespace Medicine_API.Entities;

public partial class MedicineBatch
{
    public int Id { get; set; }

    public int MedicineId { get; set; }

    public int SupplierId { get; set; }

    public string? BatchNumber { get; set; }

    public decimal? ImportPrice { get; set; }

    public decimal? SellingPrice { get; set; }

    public int? Quantity { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<InvoiceDetail> InvoiceDetails { get; set; } = new List<InvoiceDetail>();

    public virtual Medicine Medicine { get; set; } = null!;

    public virtual Supplier Supplier { get; set; } = null!;
}
