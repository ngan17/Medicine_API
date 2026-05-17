using System;
using System.Collections.Generic;

namespace Medicine_API.Entities;

public partial class ImportReceipt
{
    public int Id { get; set; }

    public int SupplierId { get; set; }

    public int EmployeeId { get; set; }

    public decimal? TotalAmount { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual ICollection<ImportReceiptDetail> ImportReceiptDetails { get; set; } = new List<ImportReceiptDetail>();

    public virtual Supplier Supplier { get; set; } = null!;
}
