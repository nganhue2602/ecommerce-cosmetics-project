using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Washup.Web.Data;
using Washup.Web.Models;
using Washup.Web.Services;

namespace Washup.Web.Controllers
{
    public class PaymentController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly ApplicationDbContext _context;

        public PaymentController(
            IConfiguration configuration,
            ApplicationDbContext context)
        {
            _configuration = configuration;
            _context = context;
        }

        // 1. Khởi tạo yêu cầu thanh toán VNPay Sandbox
        public IActionResult CreatePaymentUrl(int orderId = 1001, decimal amount = 60000)
        {
            var vnpay = new VnPayLibrary();

            string vnp_TmnCode = _configuration["VnPay:TmnCode"];
            string vnp_HashSecret = _configuration["VnPay:HashSecret"];
            string vnp_BaseUrl = _configuration["VnPay:BaseUrl"]
                ?? "https://sandbox.vnpayment.vn/paymentv2/vpcpay.html";
            string vnp_ReturnUrl = _configuration["VnPay:PaymentBackReturnUrl"]
                ?? "http://localhost:5050/Payment/Callback";

            if (string.IsNullOrWhiteSpace(vnp_TmnCode) ||
                string.IsNullOrWhiteSpace(vnp_HashSecret))
            {
                return StatusCode(500, "Chưa cấu hình thông tin xác thực VNPay.");
            }

            string txnRef = $"{orderId}_{DateTime.Now:HHmmss}";
            string createDate = DateTime.Now.ToString("yyyyMMddHHmmss");

            vnpay.AddRequestData("vnp_Version", "2.1.0");
            vnpay.AddRequestData("vnp_Command", "pay");
            vnpay.AddRequestData("vnp_TmnCode", vnp_TmnCode);
            vnpay.AddRequestData("vnp_Amount", ((long)(amount * 100)).ToString());
            vnpay.AddRequestData("vnp_CreateDate", createDate);
            vnpay.AddRequestData("vnp_CurrCode", "VND");
            vnpay.AddRequestData("vnp_IpAddr", "127.0.0.1");
            vnpay.AddRequestData("vnp_Locale", "vn");
            vnpay.AddRequestData("vnp_OrderInfo", $"Thanh toan don hang {orderId}");
            vnpay.AddRequestData("vnp_OrderType", "other");
            vnpay.AddRequestData("vnp_ReturnUrl", vnp_ReturnUrl);
            vnpay.AddRequestData("vnp_TxnRef", txnRef);

            string paymentUrl = vnpay.CreateRequestUrl(
                vnp_BaseUrl,
                vnp_HashSecret);

            return Redirect(paymentUrl);
        }

        // 2. Nhận Callback từ VNPay và lưu kết quả vào CSDL
        public IActionResult Callback()
        {
            var vnpay = new VnPayLibrary();
            var query = Request.Query;

            foreach (var (key, value) in query)
            {
                if (!string.IsNullOrEmpty(key) && key.StartsWith("vnp_"))
                {
                    vnpay.AddResponseData(key, value.ToString());
                }
            }

            string vnp_SecureHash = query["vnp_SecureHash"].ToString();
            string vnp_HashSecret = _configuration["VnPay:HashSecret"];

            if (string.IsNullOrWhiteSpace(vnp_HashSecret))
            {
                return StatusCode(500, "Chưa cấu hình HashSecret của VNPay.");
            }

            bool checkSignature = !string.IsNullOrWhiteSpace(vnp_SecureHash)
                && vnpay.ValidateSignature(vnp_SecureHash, vnp_HashSecret);

            string vnp_ResponseCode = vnpay.GetResponseData("vnp_ResponseCode");
            string vnp_TxnRef = vnpay.GetResponseData("vnp_TxnRef");
            string vnp_TransactionNo = vnpay.GetResponseData("vnp_TransactionNo");

            string amountText = vnpay.GetResponseData("vnp_Amount");
            long rawAmount = long.TryParse(amountText, out long parsedAmount)
                ? parsedAmount
                : 0;

            decimal amount = rawAmount / 100m;

            int orderId = 0;

            if (!string.IsNullOrEmpty(vnp_TxnRef) &&
                vnp_TxnRef.Contains('_'))
            {
                int.TryParse(vnp_TxnRef.Split('_')[0], out orderId);
            }

            string paymentStatus =
                checkSignature && vnp_ResponseCode == "00"
                    ? "Paid"
                    : "Failed";

            // 3. Cập nhật dữ liệu thanh toán
            if (orderId > 0 && _context.Payments != null)
            {
                var payment = _context.Payments
                    .FirstOrDefault(p => p.OrderId == orderId);

                if (payment == null)
                {
                    payment = new Payment
                    {
                        OrderId = orderId,
                        Amount = amount,
                        PaymentMethod = "VNPay",
                        PaymentProvider = "VNPay Sandbox",
                        TransactionId = vnp_TransactionNo,
                        PaymentReference = vnp_TxnRef,
                        PaymentStatus = paymentStatus,
                        ResponseCode = vnp_ResponseCode,
                        ResponseMessage = vnp_ResponseCode == "00"
                            ? "Success"
                            : "Failed",
                        PaidAt = paymentStatus == "Paid"
                            ? DateTime.UtcNow
                            : null,
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.Payments.Add(payment);
                }
                else
                {
                    payment.Amount = amount;
                    payment.PaymentStatus = paymentStatus;
                    payment.TransactionId = vnp_TransactionNo;
                    payment.PaymentReference = vnp_TxnRef;
                    payment.ResponseCode = vnp_ResponseCode;
                    payment.ResponseMessage = vnp_ResponseCode == "00"
                        ? "Success"
                        : "Failed";
                    payment.PaymentMethod = "VNPay";
                    payment.PaymentProvider = "VNPay Sandbox";
                    payment.PaidAt = paymentStatus == "Paid"
                        ? DateTime.UtcNow
                        : null;
                    payment.UpdatedAt = DateTime.UtcNow;
                }

                _context.SaveChanges();
            }

            // 4. Hiển thị kết quả thanh toán
            string resultTitle = paymentStatus == "Paid"
                ? "Thanh toán thành công!"
                : "Thanh toán thất bại hoặc đã hủy!";

            string resultColor = paymentStatus == "Paid"
                ? "#198754"
                : "#dc3545";

            string htmlResult = $@"
<!DOCTYPE html>
<html lang='vi'>
<head>
    <meta charset='UTF-8'>
    <title>Kết quả thanh toán VNPay Sandbox</title>
    <link href='https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css' rel='stylesheet'>
</head>
<body class='bg-light text-center pt-5'>
    <div class='container' style='max-width: 520px;'>
        <div class='card p-4 shadow-sm border-0 rounded-4'>
            <h3 style='color: {resultColor};' class='fw-bold mb-3'>{resultTitle}</h3>
            <p class='text-muted'>Đơn hàng <strong>#{orderId}</strong> - VNPay Sandbox</p>
            <div class='bg-light p-3 rounded-3 text-start small mb-4'>
                <p class='mb-1'><strong>Số tiền:</strong> <span class='text-danger fw-bold'>{amount:N0} VNĐ</span></p>
                <p class='mb-1'><strong>Mã giao dịch VNPay:</strong> {vnp_TransactionNo}</p>
                <p class='mb-1'><strong>Mã phản hồi (ResponseCode):</strong> {vnp_ResponseCode}</p>
                <p class='mb-0'><strong>Trạng thái CSDL (Payments):</strong> <span class='badge bg-{(paymentStatus == "Paid" ? "success" : "danger")}'>{paymentStatus}</span></p>
            </div>
            <a href='/' class='btn btn-primary w-100 rounded-3 py-2'>Quay về trang chủ Washup</a>
        </div>
    </div>
</body>
</html>";

            return Content(htmlResult, "text/html; charset=utf-8");
        }
    }
}