using System;
using System.Collections.Generic;

namespace Models;

public partial class PaymentTransaction
{
    public int TransactionId { get; set; }

    public int PaymentId { get; set; }

    public string Provider { get; set; } = null!;

    public string RequestRef { get; set; } = null!;

    public string? ProviderTransactionNo { get; set; }

    public decimal Amount { get; set; }

    public string TransactionStatus { get; set; } = null!;

    public string? ResponseCode { get; set; }

    public DateTime? ProcessedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Payment Payment { get; set; } = null!;
}
