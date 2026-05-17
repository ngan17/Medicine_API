using System;
using System.Collections.Generic;

namespace Medicine_API.Entities;

public partial class ImportReceiptDetail
{
    public int Id { get; set; }

    public int ImportReceiptId { get; set; }

    public int MedicineId { get; set; }

    public int? Quantity { get; set; }

    public decimal? ImportPrice { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    public virtual ImportReceipt ImportReceipt { get; set; } = null!;

    public virtual Medicine Medicine { get; set; } = null!;
}
