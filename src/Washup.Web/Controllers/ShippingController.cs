using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Washup.Web.Models;
using Washup.Web.Services;
using Washup.Web.Data;

namespace Washup.Web.Controllers
{
    public class ShippingController : Controller
    {
        private readonly ShippingService _shippingService = new();
        private readonly ApplicationDbContext _db;

        public ShippingController(ApplicationDbContext db)
        {
            _db = db;
        }

        private static readonly string[] TimeSlots =
        {
            "08:00 - 10:00",
            "10:00 - 12:00",
            "13:00 - 15:00",
            "15:00 - 17:00",
            "17:00 - 19:00",
            "19:00 - 21:00"
        };

        private static DateTime VietnamNow =>
            DateTime.UtcNow.AddHours(7);

        // Hiển thị biểu mẫu giao nhận
        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.TimeSlots = TimeSlots;

            var model = new ShippingViewModel
            {
                ServiceAmount = 15000m,
                PickupDate = VietnamNow.Date.AddDays(1)
            };

            CalculateAmounts(model);

            return View(model);
        }

        // Kiểm tra và lưu thông tin giao nhận
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(ShippingViewModel model)
        {
            ViewBag.TimeSlots = TimeSlots;

            if (!model.PickupDate.HasValue)
            {
                ModelState.AddModelError(
                    nameof(model.PickupDate),
                    "Vui lòng chọn ngày nhận đồ."
                );
            }
            else if (model.PickupDate.Value.Date < VietnamNow.Date)
            {
                ModelState.AddModelError(
                    nameof(model.PickupDate),
                    "Ngày nhận đồ không được nằm trong quá khứ."
                );
            }

            if (!TimeSlots.Contains(model.PickupTimeSlot))
            {
                ModelState.AddModelError(
                    nameof(model.PickupTimeSlot),
                    "Vui lòng chọn khung giờ hợp lệ."
                );
            }
            else if (model.PickupDate.HasValue &&
                     model.PickupDate.Value.Date == VietnamNow.Date)
            {
                var startTime = TimeSpan.Parse(
                    model.PickupTimeSlot.Split(" - ")[0]
                );

                if (startTime <= VietnamNow.TimeOfDay)
                {
                    ModelState.AddModelError(
                        nameof(model.PickupTimeSlot),
                        "Khung giờ nhận đồ đã qua."
                    );
                }
            }

            if (model.ServiceAmount <= 0 ||
                model.ServiceAmount > 100000000m)
            {
                ModelState.AddModelError(
                    nameof(model.ServiceAmount),
                    "Giá trị dịch vụ không hợp lệ."
                );
            }

            CalculateAmounts(model);

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Tạo dữ liệu giao nhận
            var shippingDetail = new ShippingDetail
            {
                FullName = model.FullName,
                PhoneNumber = model.PhoneNumber,
                Address = model.Address,
                PickupDate = model.PickupDate!.Value,
                PickupTimeSlot = model.PickupTimeSlot,
                ServiceAmount = model.ServiceAmount,
                ShippingFee = model.ShippingFee,
                TotalAmount = model.TotalAmount,
                CreatedAt = DateTime.UtcNow
            };

            // Lưu thông tin vào Database
            _db.ShippingDetails.Add(shippingDetail);
            _db.SaveChanges();

            // Thông báo lưu thành công
            TempData["ShippingSuccess"] =
                "Xác nhận thông tin giao nhận thành công! " +
                "Thông tin đã được lưu vào hệ thống. " +
                "Mã giao nhận: #" +
                shippingDetail.ShippingDetailId;

            return RedirectToAction(nameof(Confirmation));
        }

        // Hiển thị kết quả sau khi lưu
        [HttpGet]
        public IActionResult Confirmation()
        {
            ViewBag.TimeSlots = TimeSlots;
            ViewBag.SuccessMessage = TempData["ShippingSuccess"];

            var model = new ShippingViewModel
            {
                ServiceAmount = 15000m,
                PickupDate = VietnamNow.Date.AddDays(1)
            };

            CalculateAmounts(model);

            return View("Index", model);
        }

        // API tính phí giao nhận
        [HttpGet]
        public IActionResult CalculateFee(decimal serviceAmount)
        {
            if (!ModelState.IsValid ||
                serviceAmount <= 0 ||
                serviceAmount > 100000000m)
            {
                return BadRequest(new
                {
                    message = "Giá trị dịch vụ không hợp lệ."
                });
            }

            return Json(new
            {
                serviceAmount = serviceAmount,

                shippingFee = _shippingService
                    .CalculateShippingFee(serviceAmount),

                totalAmount = _shippingService
                    .CalculateTotalAmount(serviceAmount),

                freeShipping = _shippingService
                    .IsFreeShipping(serviceAmount)
            });
        }

        // Tính phí giao nhận và tổng thanh toán
        private void CalculateAmounts(ShippingViewModel model)
        {
            if (model.ServiceAmount <= 0 ||
                model.ServiceAmount > 100000000m)
            {
                model.ShippingFee = 0;
                model.TotalAmount = 0;
                return;
            }

            model.ShippingFee = _shippingService
                .CalculateShippingFee(model.ServiceAmount);

            model.TotalAmount = _shippingService
                .CalculateTotalAmount(model.ServiceAmount);
        }
    }
}