using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Models;

namespace Services
{
    public class VnPayCallbackResult
    {
        public bool IsSuccess { get; set; }
        public bool IsSignatureValid { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public string? VnPayTransactionNo { get; set; }
        public string? ResponseCode { get; set; }
        public string? TransactionStatus { get; set; }
        public decimal Amount { get; set; }
        public string? OrderInfo { get; set; }
        public string? Message { get; set; }
    }

    public interface IVnPaymentService
    {
        string CreatePaymentUrl(HttpContext context, Order order, decimal amount, string orderInfo, string? returnUrl = null);
        VnPayCallbackResult ProcessCallback(IQueryCollection collections);
    }
}
