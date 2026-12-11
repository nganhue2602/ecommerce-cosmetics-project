using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Linq;
using System.Security.Claims;
using Washup.Web.Data;
using Washup.Web.Models;
using Washup.Web.Services;

namespace Washup.Web.Controllers
{
    [Authorize] // Bắt buộc đăng nhập
    public class PaymentController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly ApplicationDbContext _context;

        public PaymentController(IConfiguration configuration, ApplicationDbContext context)
        {
            _configuration = configuration;
            _context = context;
        }

        // =========================================================================
        // 1. KHỞI TẠO PAYMENT URL
        // =========================================================================
        [HttpGet]
        public IActionResult CreatePaymentUrl(int orderId)
        {
            string? currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId))
            {
                return Unauthorized("Bạn cần đăng nhập để thực hiện thanh toán.");
            }

            // SỬA LỖI CS1061: Thay o.Id thành o.OrderId
            var order = _context.Orders
                .FirstOrDefault(o => o.OrderId == orderId && o.UserId.ToString() == currentUserId);

            if (order == null)
            {
                return NotFound("Đơn hàng không tồn tại hoặc bạn không có quyền truy cập.");
            }

            if (order.Status == "Paid")
            {
                return BadRequest("Đơn hàng này đã được thanh toán thành công trước đó.");
            }

            decimal totalAmount = order.TotalAmount;

            // SỬA LỖI CS1061: Thay order.Id thành order.OrderId
            string paymentRef = $"WASHUP_{order.OrderId}_{DateTime.Now:yyyyMMddHHmmss}";

            var payment = new Payment
            {
                OrderId = order.OrderId, // SỬA order.Id thành order.OrderId
                TransactionId = paymentRef,
                PaymentMethod = "VNPay",
                PaymentProvider = "VNPay Sandbox",
                Amount = totalAmount,
                PaymentStatus = "Pending",
                CreatedAt = DateTime.Now
            };

            _context.Payments.Add(payment);
            _context.SaveChanges();

            var vnpay = new VnPayLibrary();
            string tmnCode = _configuration["VnPay:TmnCode"] ?? string.Empty;
            string hashSecret = _configuration["VnPay:HashSecret"] ?? string.Empty;
            string baseUrl = _configuration["VnPay:BaseUrl"] ?? string.Empty;
            string returnUrl = _configuration["VnPay:PaymentBackReturnUrl"] ?? string.Empty;

            string clientIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";

            vnpay.AddRequestData("vnp_Version", "2.1.0");
            vnpay.AddRequestData("vnp_Command", "pay");
            vnpay.AddRequestData("vnp_TmnCode", tmnCode);
            vnpay.AddRequestData("vnp_Amount", ((long)(totalAmount * 100)).ToString());
            vnpay.AddRequestData("vnp_CreateDate", DateTime.Now.ToString("yyyyMMddHHmmss"));
            vnpay.AddRequestData("vnp_CurrCode", "VND");
            vnpay.AddRequestData("vnp_IpAddr", clientIp);
            vnpay.AddRequestData("vnp_Locale", "vn");
            vnpay.AddRequestData("vnp_OrderInfo", $"Thanh toan don hang giat la #{order.OrderId}"); // SỬA order.Id thành order.OrderId
            vnpay.AddRequestData("vnp_OrderType", "other");
            vnpay.AddRequestData("vnp_ReturnUrl", returnUrl);
            vnpay.AddRequestData("vnp_TxnRef", paymentRef);

            string paymentUrl = vnpay.CreateRequestUrl(baseUrl, hashSecret);
            return Redirect(paymentUrl);
        }

        // =========================================================================
        // 2. KẾT QUẢ VÀO CALLBACK
        // =========================================================================
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Callback()
        {
            var vnpay = new VnPayLibrary();

            foreach (var (key, value) in Request.Query)
            {
                if (!string.IsNullOrEmpty(key) && key.StartsWith("vnp_"))
                {
                    vnpay.AddResponseData(key, value.ToString());
                }
            }

            string paymentRef = vnpay.GetResponseData("vnp_TxnRef") ?? string.Empty;
            string vnpayTranId = vnpay.GetResponseData("vnp_TransactionNo") ?? string.Empty;
            string vnpResponseCode = vnpay.GetResponseData("vnp_ResponseCode") ?? string.Empty;
            string vnpSecureHash = Request.Query["vnp_SecureHash"].ToString();
            string hashSecret = _configuration["VnPay:HashSecret"] ?? string.Empty;

            bool isSignatureValid = vnpay.ValidateSignature(vnpSecureHash, hashSecret);
            if (!isSignatureValid)
            {
                ViewBag.Message = "Lỗi xác thực chữ ký an toàn (Invalid Secure Hash)!";
                return View("Failure");
            }

            var payment = _context.Payments
                .Include(p => p.Order)
                .FirstOrDefault(p => p.TransactionId == paymentRef);

            if (payment == null)
            {
                return NotFound("Giao dịch không tồn tại trong hệ thống.");
            }

            if (payment.PaymentStatus == "Paid")
            {
                ViewBag.Message = "Giao dịch này đã được ghi nhận thanh toán thành công trước đó.";
                return View("Success", payment);
            }

            string rawAmountStr = vnpay.GetResponseData("vnp_Amount") ?? "0";
            long vnpAmount = long.TryParse(rawAmountStr, out long parsedAmt) ? parsedAmt : 0;
            decimal amountFromVnPay = vnpAmount / 100;

            if (amountFromVnPay != payment.Amount)
            {
                payment.PaymentStatus = "AmountMismatch";
                _context.SaveChanges();
                ViewBag.Message = "Số tiền thanh toán không khớp với giá trị đơn hàng!";
                return View("Failure");
            }

            if (vnpResponseCode == "00")
            {
                payment.PaymentStatus = "Paid";
                if (!string.IsNullOrEmpty(vnpayTranId))
                {
                    payment.TransactionId = vnpayTranId;
                }

                if (payment.Order != null)
                {
                    payment.Order.Status = "Paid";
                }

                _context.SaveChanges();
                ViewBag.Message = "Thanh toán đơn hàng thành công!";
                return View("Success", payment);
            }
            else if (vnpResponseCode == "24")
            {
                payment.PaymentStatus = "Cancelled";
                _context.SaveChanges();
                ViewBag.Message = "Bạn đã hủy giao dịch thanh toán.";
                return View("Failure");
            }
            else
            {
                payment.PaymentStatus = "Failed";
                _context.SaveChanges();
                ViewBag.Message = $"Thanh toán thất bại. Mã phản hồi: {vnpResponseCode}";
                return View("Failure");
            }
        }
    }
}