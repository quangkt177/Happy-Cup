using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Models;

namespace Services
{
    public class VnPaymentService : IVnPaymentService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<VnPaymentService> _logger;

        public VnPaymentService(IConfiguration configuration, ILogger<VnPaymentService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public string CreatePaymentUrl(HttpContext context, Order order, decimal amount, string orderInfo, string? returnUrl = null)
        {
            var tmnCode = _configuration["VnPay:TmnCode"] ?? "DEMO_TMN";
            var hashSecret = _configuration["VnPay:HashSecret"] ?? "DEMO_SECRET";
            var baseUrl = _configuration["VnPay:BaseUrl"] ?? "https://pay.congthanh.name.vn/paymentv2/vpcpay.html";
            var version = _configuration["VnPay:Version"] ?? "2.1.0";
            var command = _configuration["VnPay:Command"] ?? "pay";
            var currCode = _configuration["VnPay:CurrCode"] ?? "VND";
            var locale = _configuration["VnPay:Locale"] ?? "vn";

            var req = context.Request;
            var domain = $"{req.Scheme}://{req.Host}";

            if (baseUrl.StartsWith("/"))
            {
                baseUrl = $"{domain}{baseUrl}";
            }

            if (string.IsNullOrEmpty(returnUrl))
            {
                returnUrl = _configuration["VnPay:ReturnUrl"];
            }

            if (string.IsNullOrEmpty(returnUrl) || returnUrl.StartsWith("/"))
            {
                returnUrl = $"{domain}{(string.IsNullOrEmpty(returnUrl) ? "/Payment/VnPayReturn" : returnUrl)}";
            }

            var payData = new SortedDictionary<string, string>(new VnPayCompare());

            payData.Add("vnp_Version", version);
            payData.Add("vnp_Command", command);
            payData.Add("vnp_TmnCode", tmnCode);
            payData.Add("vnp_Amount", ((long)(amount * 100)).ToString());
            payData.Add("vnp_CreateDate", DateTime.Now.ToString("yyyyMMddHHmmss"));
            payData.Add("vnp_CurrCode", currCode);
            payData.Add("vnp_IpAddr", GetIpAddress(context));
            payData.Add("vnp_Locale", locale);
            payData.Add("vnp_OrderInfo", string.IsNullOrWhiteSpace(orderInfo) ? $"Thanh toan don hang {order.OrderCode}" : orderInfo);
            payData.Add("vnp_OrderType", "other");
            payData.Add("vnp_ReturnUrl", returnUrl);
            payData.Add("vnp_TxnRef", order.OrderCode);

            var rawData = new StringBuilder();
            var queryString = new StringBuilder();

            foreach (var kv in payData)
            {
                if (!string.IsNullOrEmpty(kv.Value))
                {
                    rawData.Append(WebUtility.UrlEncode(kv.Key) + "=" + WebUtility.UrlEncode(kv.Value) + "&");
                    queryString.Append(WebUtility.UrlEncode(kv.Key) + "=" + WebUtility.UrlEncode(kv.Value) + "&");
                }
            }

            var signData = rawData.ToString().TrimEnd('&');
            var secureHash = HmacSha512(hashSecret, signData);

            var paymentUrl = $"{baseUrl}?{queryString}vnp_SecureHash={secureHash}";
            _logger.LogInformation("Generated VNPay Payment URL for Order {OrderCode}: {Url}", order.OrderCode, paymentUrl);
            return paymentUrl;
        }

        public VnPayCallbackResult ProcessCallback(IQueryCollection collections)
        {
            var hashSecret = _configuration["VnPay:HashSecret"] ?? "DEMO_SECRET";
            var payData = new SortedDictionary<string, string>(new VnPayCompare());

            string? inputHash = null;

            foreach (var key in collections.Keys)
            {
                var val = collections[key].ToString();
                if (string.IsNullOrEmpty(val)) continue;

                if (key.Equals("vnp_SecureHash", StringComparison.OrdinalIgnoreCase))
                {
                    inputHash = val;
                }
                else if (key.StartsWith("vnp_", StringComparison.OrdinalIgnoreCase) &&
                         !key.Equals("vnp_SecureHashType", StringComparison.OrdinalIgnoreCase))
                {
                    payData.Add(key, val);
                }
            }

            var rawData = new StringBuilder();
            foreach (var kv in payData)
            {
                if (!string.IsNullOrEmpty(kv.Value))
                {
                    rawData.Append(WebUtility.UrlEncode(kv.Key) + "=" + WebUtility.UrlEncode(kv.Value) + "&");
                }
            }

            var signData = rawData.ToString().TrimEnd('&');
            var computedHash = HmacSha512(hashSecret, signData);

            bool isSignatureValid = string.Equals(computedHash, inputHash, StringComparison.OrdinalIgnoreCase);

            var orderCode = collections.TryGetValue("vnp_TxnRef", out var txnRef) ? txnRef.ToString() : string.Empty;
            var vnpTransactionNo = collections.TryGetValue("vnp_TransactionNo", out var transNo) ? transNo.ToString() : null;
            var responseCode = collections.TryGetValue("vnp_ResponseCode", out var rspCode) ? rspCode.ToString() : null;
            var transStatus = collections.TryGetValue("vnp_TransactionStatus", out var status) ? status.ToString() : null;
            var orderInfo = collections.TryGetValue("vnp_OrderInfo", out var info) ? info.ToString() : null;

            decimal amount = 0;
            if (collections.TryGetValue("vnp_Amount", out var rawAmount) && long.TryParse(rawAmount, out var parsedAmt))
            {
                amount = parsedAmt / 100m;
            }

            bool isSuccess = isSignatureValid && responseCode == "00" && (transStatus == null || transStatus == "00");

            string message = isSuccess
                ? "Giao dịch thanh toán VNPay thành công."
                : (!isSignatureValid ? "Chữ ký không hợp lệ (Sai checksum)." : GetVnPayErrorMessage(responseCode));

            return new VnPayCallbackResult
            {
                IsSuccess = isSuccess,
                IsSignatureValid = isSignatureValid,
                OrderCode = orderCode,
                VnPayTransactionNo = vnpTransactionNo,
                ResponseCode = responseCode,
                TransactionStatus = transStatus,
                Amount = amount,
                OrderInfo = orderInfo,
                Message = message
            };
        }

        private static string HmacSha512(string key, string inputData)
        {
            var hash = new StringBuilder();
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            byte[] inputBytes = Encoding.UTF8.GetBytes(inputData);
            using (var hmac = new HMACSHA512(keyBytes))
            {
                byte[] hashValue = hmac.ComputeHash(inputBytes);
                foreach (var b in hashValue)
                {
                    hash.Append(b.ToString("x2"));
                }
            }
            return hash.ToString();
        }

        private static string GetIpAddress(HttpContext context)
        {
            try
            {
                if (context.Request.Headers.TryGetValue("X-Forwarded-For", out var headerIp))
                {
                    var ip = headerIp.ToString().Split(',').FirstOrDefault()?.Trim();
                    if (!string.IsNullOrEmpty(ip)) return ip;
                }

                var remoteIp = context.Connection.RemoteIpAddress?.ToString();
                if (string.IsNullOrEmpty(remoteIp) || remoteIp == "::1")
                {
                    return "127.0.0.1";
                }
                return remoteIp;
            }
            catch
            {
                return "127.0.0.1";
            }
        }

        private static string GetVnPayErrorMessage(string? responseCode)
        {
            return responseCode switch
            {
                "07" => "Trừ tiền thành công. Giao dịch bị nghi ngờ (liên quan tới lừa đảo, giao dịch bất thường).",
                "09" => "Thẻ/Tài khoản chưa đăng ký dịch vụ InternetBanking tại ngân hàng.",
                "10" => "Khách hàng xác thực thông tin thẻ/tài khoản không đúng quá 3 lần.",
                "11" => "Đã hết hạn chờ thanh toán. Vui lòng thử lại.",
                "12" => "Thẻ/Tài khoản bị khóa.",
                "13" => "Quý khách nhập sai mật khẩu xác thực giao dịch (OTP).",
                "24" => "Khách hàng hủy giao dịch thanh toán.",
                "51" => "Tài khoản của quý khách không đủ số dư để thực hiện giao dịch.",
                "65" => "Tài khoản của Quý khách đã vượt quá hạn mức giao dịch trong ngày.",
                "75" => "Ngân hàng thanh toán đang bảo trì.",
                "79" => "Khách hàng nhập sai mật khẩu thanh toán quá số lần quy định.",
                _ => $"Giao dịch không thành công (Mã phản hồi: {responseCode ?? "Unknown"})."
            };
        }
    }

    public class VnPayCompare : IComparer<string>
    {
        public int Compare(string? x, string? y)
        {
            if (x == y) return 0;
            if (x == null) return -1;
            if (y == null) return 1;
            return string.Compare(x, y, StringComparison.Ordinal);
        }
    }
}
