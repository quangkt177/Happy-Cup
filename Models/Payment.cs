using System;
using System.Collections.Generic;

namespace Models;

public partial class Payment
{
    public int PaymentId { get; set; }

    public int OrderId { get; set; }

    public string PaymentMethod { get; set; } = null!;

    public decimal Amount { get; set; }

    public string Status { get; set; } = null!;

    public DateTime? PaidAt { get; set; }

    public int? CollectedByUserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User? CollectedByUser { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual ICollection<PaymentTransaction> PaymentTransactions { get; set; } = new List<PaymentTransaction>();
}
