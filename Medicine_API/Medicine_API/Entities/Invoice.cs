using System;
using System.Collections.Generic;

namespace Medicine_API.Entities;

public partial class Invoice
{
    public int Id { get; set; }

    public int? CustomerId { get; set; }

    public int EmployeeId { get; set; }

    public decimal? TotalAmount { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Customer? Customer { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual ICollection<InvoiceDetail> InvoiceDetails { get; set; } = new List<InvoiceDetail>();
}
