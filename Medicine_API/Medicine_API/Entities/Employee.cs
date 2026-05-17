using System;
using System.Collections.Generic;

namespace Medicine_API.Entities;

public partial class Employee
{
    public int Id { get; set; }

    public string? FullName { get; set; }

    public string? Username { get; set; }

    public string? PasswordHash { get; set; }

    public string? Role { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<ImportReceipt> ImportReceipts { get; set; } = new List<ImportReceipt>();

    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}
