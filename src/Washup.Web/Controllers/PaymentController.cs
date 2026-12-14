using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Globalization;
using Washup.Web.Data;
using Washup.Web.Models;
using Washup.Web.Services;

namespace Washup.Web.Controllers;

[Authorize(Roles = "Customer")]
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

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePaymentUrl(int orderId)
    {
        if (!_configuration.GetValue<bool>("VnPay:Enabled"))
            return Failure("Thanh toán VNPay đang tạm ngừng.");
        if (!int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var userId))
            return Challenge();

        var tmnCode = _configuration["VnPay:TmnCode"];
        var hashSecret = _configuration["VnPay:HashSecret"];
        var baseUrl = _configuration["VnPay:BaseUrl"];
        var returnUrl =
            _configuration["VnPay:PaymentBackReturnUrl"];

        if (string.IsNullOrWhiteSpace(tmnCode) ||
            string.IsNullOrWhiteSpace(hashSecret) ||
            !Uri.TryCreate(baseUrl, UriKind.Absolute, out var gateway) ||
            gateway.Scheme != "https" ||
            (gateway.Host != "sandbox.vnpayment.vn" &&
             gateway.Host != "sandbox.vnpaytest.vn") ||
            gateway.AbsolutePath != "/paymentv2/vpcpay.html" ||
            !gateway.IsDefaultPort ||
            !string.IsNullOrEmpty(gateway.UserInfo) ||
            !string.IsNullOrEmpty(gateway.Query) ||
            !string.IsNullOrEmpty(gateway.Fragment) ||
            !Uri.TryCreate(returnUrl, UriKind.Absolute, out _))
        {
            return Failure("Cấu hình VNPay Sandbox chưa hợp lệ.");
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        var order = await _context.Orders
            .Include(x => x.Payments)
            .FirstOrDefaultAsync(x =>
                x.OrderId == orderId &&
                x.UserId == userId &&
                x.User.IsActive);

        if (order == null)
            return NotFound();

        if (order.Status != "Pending")
            return Failure("Đơn hàng không đủ điều kiện thanh toán.");

        if (order.Payments.Any(x => x.PaymentStatus == "Paid"))
            return Failure("Đơn hàng đã được thanh toán.");

        var payment = order.Payments
            .Where(x => x.PaymentMethod == "VNPay")
            .OrderByDescending(x => x.PaymentId)
            .FirstOrDefault();

        if (payment == null)
            return Failure("Đơn hàng không sử dụng VNPay.");

        if (payment.PaymentStatus == "Pending")
            return Failure("Giao dịch đang chờ xác minh. Vui lòng không thanh toán trùng.");

        if (payment.PaymentStatus != "Unpaid")
            return Failure("Giao dịch cần được kiểm tra trước khi thanh toán lại.");

        if (payment.Amount != order.TotalAmount ||
            payment.Amount <= 0 ||
            payment.Amount != decimal.Truncate(payment.Amount))
            return Failure("Số tiền thanh toán không hợp lệ.");

        var reference = Guid.NewGuid().ToString("N");
        var now = DateTime.UtcNow.AddHours(7);

        var vnpay = new VnPayLibrary();

        vnpay.AddRequestData("vnp_Version", "2.1.0");
        vnpay.AddRequestData("vnp_Command", "pay");
        vnpay.AddRequestData("vnp_TmnCode", tmnCode);
        vnpay.AddRequestData("vnp_Amount",
            ((long)(payment.Amount * 100))
                .ToString(CultureInfo.InvariantCulture));

        vnpay.AddRequestData("vnp_CreateDate",
            now.ToString("yyyyMMddHHmmss"));

        vnpay.AddRequestData("vnp_ExpireDate",
            now.AddMinutes(15).ToString("yyyyMMddHHmmss"));

        vnpay.AddRequestData("vnp_CurrCode", "VND");
        vnpay.AddRequestData("vnp_IpAddr",
            HttpContext.Connection.RemoteIpAddress?
                .MapToIPv4().ToString() ?? "127.0.0.1");

        vnpay.AddRequestData("vnp_Locale", "vn");
        vnpay.AddRequestData("vnp_OrderInfo",
            $"Thanh toan don hang {order.OrderId}");

        vnpay.AddRequestData("vnp_OrderType", "other");
        vnpay.AddRequestData("vnp_ReturnUrl", returnUrl!);
        vnpay.AddRequestData("vnp_TxnRef", reference);

        var url = vnpay.CreateRequestUrl(baseUrl!, hashSecret);

        payment.PaymentReference = reference;
        payment.PaymentProvider = "VNPay Sandbox";
        payment.PaymentStatus = "Pending";
        payment.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return Redirect(url);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Callback()
    {
        var secret = _configuration["VnPay:HashSecret"];
        var tmnCode = _configuration["VnPay:TmnCode"];

        if (string.IsNullOrWhiteSpace(secret) ||
            string.IsNullOrWhiteSpace(tmnCode))
            return Failure("Cấu hình thanh toán chưa sẵn sàng.");

        var vnpay = new VnPayLibrary();

        foreach (var pair in Request.Query)
        {
            if (!pair.Key.StartsWith("vnp_", StringComparison.Ordinal))
                continue;

            if (pair.Value.Count != 1)
                return Failure("Dữ liệu giao dịch không hợp lệ.");

            vnpay.AddResponseData(
                pair.Key, pair.Value.ToString());
        }

        var signature =
            Request.Query["vnp_SecureHash"].ToString();

        if (string.IsNullOrWhiteSpace(signature) ||
            !vnpay.ValidateSignature(signature, secret))
            return Failure("Không thể xác thực chữ ký VNPay.");

        if (vnpay.GetResponseData("vnp_TmnCode") != tmnCode)
            return Failure("Mã đơn vị thanh toán không hợp lệ.");

        var reference = vnpay.GetResponseData("vnp_TxnRef");
        var responseCode = vnpay.GetResponseData("vnp_ResponseCode");
        var transactionStatus =
            vnpay.GetResponseData("vnp_TransactionStatus");

        var transactionId =
            vnpay.GetResponseData("vnp_TransactionNo");

        if (string.IsNullOrWhiteSpace(reference))
            return Failure("Thiếu mã tham chiếu giao dịch.");

        var payment = await _context.Payments
            .AsNoTracking()
            .Include(x => x.Order)
            .FirstOrDefaultAsync(x =>
                x.PaymentReference == reference &&
                x.PaymentMethod == "VNPay");

        if (payment == null)
            return Failure("Không tìm thấy giao dịch.");

        if (!long.TryParse(
                vnpay.GetResponseData("vnp_Amount"),
                out var rawAmount) ||
            rawAmount / 100m != payment.Amount ||
            payment.Amount != payment.Order.TotalAmount)
            return Failure("Số tiền giao dịch không khớp.");

        if (payment.PaymentStatus == "Paid")
            return View("Success");

        if (payment.PaymentStatus == "Pending")
            return Failure(
                "Giao dịch đang chờ VNPay xác nhận. " +
                "Vui lòng kiểm tra lại trong lịch sử đơn hàng.");

        return Failure(
            payment.ResponseMessage ??
            "Thanh toán chưa hoàn tất.");
    }

    [HttpGet]
    [AllowAnonymous]

    public async Task<IActionResult> Ipn()
    {
        var secret = _configuration["VnPay:HashSecret"];
        var tmnCode = _configuration["VnPay:TmnCode"];

        if (string.IsNullOrWhiteSpace(secret) ||
            string.IsNullOrWhiteSpace(tmnCode))
            return Json(new { RspCode = "99", Message = "Configuration error" });

        var vnpay = new VnPayLibrary();

        foreach (var pair in Request.Query)
        {
            if (!pair.Key.StartsWith("vnp_", StringComparison.Ordinal))
                continue;

            if (pair.Value.Count != 1)
                return Json(new { RspCode = "97", Message = "Invalid signature" });

            vnpay.AddResponseData(pair.Key, pair.Value.ToString());
        }

        var signature = Request.Query["vnp_SecureHash"].ToString();

        if (!vnpay.ValidateSignature(signature, secret) ||
            vnpay.GetResponseData("vnp_TmnCode") != tmnCode)
            return Json(new { RspCode = "97", Message = "Invalid signature" });

        var reference = vnpay.GetResponseData("vnp_TxnRef");

        if (string.IsNullOrWhiteSpace(reference))
            return Json(new { RspCode = "01", Message = "Order not found" });

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        var payment = await _context.Payments
            .Include(x => x.Order)
            .FirstOrDefaultAsync(x =>
                x.PaymentReference == reference &&
                x.PaymentMethod == "VNPay");

        if (payment == null)
            return Json(new { RspCode = "01", Message = "Order not found" });

        if (!long.TryParse(
                vnpay.GetResponseData("vnp_Amount"),
                out var rawAmount) ||
            rawAmount / 100m != payment.Amount ||
            payment.Amount != payment.Order.TotalAmount)
            return Json(new { RspCode = "04", Message = "Invalid amount" });

        if (payment.PaymentStatus != "Pending")
            return Json(new { RspCode = "02", Message = "Order already confirmed" });

        var responseCode = vnpay.GetResponseData("vnp_ResponseCode");
        var transactionStatus = vnpay.GetResponseData("vnp_TransactionStatus");
        var transactionId = vnpay.GetResponseData("vnp_TransactionNo");

        if (responseCode == "00" && transactionStatus == "00")
        {
            if (string.IsNullOrWhiteSpace(transactionId))
                return Json(new { RspCode = "99", Message = "Missing transaction ID" });

            if (await _context.Payments.AnyAsync(x =>
                x.PaymentId != payment.PaymentId &&
                x.PaymentMethod == "VNPay" &&
                x.TransactionId == transactionId))
                return Json(new { RspCode = "99", Message = "Duplicate transaction" });

            payment.PaymentStatus = "Paid";
            payment.TransactionId = transactionId;
            payment.PaidAt = DateTime.UtcNow;
            payment.ResponseMessage = "Thanh toán thành công.";
        }
        else
        {
            payment.PaymentStatus = responseCode == "24"
                ? "Cancelled" : "Failed";

            payment.ResponseMessage = "Thanh toán chưa thành công.";
        }

        payment.ResponseCode = responseCode;
        payment.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return Json(new { RspCode = "00", Message = "Confirm success" });
    }

    private IActionResult Failure(string message)
    {
        ViewBag.Message = message;
        return View("Failure");
    }
}
