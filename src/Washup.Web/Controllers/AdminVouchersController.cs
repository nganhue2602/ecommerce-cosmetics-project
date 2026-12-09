using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Washup.Web.Data;
using Washup.Web.Models;

namespace Washup.Web.Controllers;

[Authorize(Roles = "Admin")]
[AutoValidateAntiforgeryToken]
public class AdminVouchersController(ApplicationDbContext db) : Controller
{
    private static DateTime Today => DateTime.UtcNow.AddHours(7).Date;

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        ViewBag.Promotions = await db.Promotions.AsNoTracking().OrderBy(x => x.PromotionName).ToListAsync();
        return View(await db.Vouchers.AsNoTracking().Include(x => x.Promotion).OrderBy(x => x.Code).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> VoucherForm(int? id)
    {
        var voucher = id.HasValue
            ? await db.Vouchers.FindAsync(id.Value)
            : new Voucher { StartDate = Today, EndDate = Today.AddDays(30), UsageLimit = 100 };
        return voucher is null ? NotFound() : await ShowVoucherForm(voucher);
    }

    [HttpPost]
    public async Task<IActionResult> VoucherForm(int? id, Voucher input)
    {
        var voucher = id.HasValue ? await db.Vouchers.FindAsync(id.Value) : new Voucher();
        if (voucher is null)
            return NotFound();

        input.VoucherId = voucher.VoucherId;
        input.UsedCount = voucher.UsedCount;
        input.CreatedAt = voucher.CreatedAt;
        input.UpdatedAt = DateTime.UtcNow;
        input.Code = (input.Code ?? "").Trim().ToUpperInvariant();

        CheckDates(input.StartDate, input.EndDate);
        if (input.PromotionId is int promotionId && !await db.Promotions.AnyAsync(x => x.PromotionId == promotionId))
            ModelState.AddModelError(nameof(input.PromotionId), "Chương trình không tồn tại.");
        if (input.UsageLimit < input.UsedCount)
            ModelState.AddModelError(nameof(input.UsageLimit), "Giới hạn phải từ số lượt đã dùng trở lên.");
        if (input.DiscountType == Voucher.Percentage && (input.DiscountValue <= 0 || input.DiscountValue > 100))
            ModelState.AddModelError(nameof(input.DiscountValue), "Phần trăm giảm phải lớn hơn 0 và tối đa 100.");
        if (input.DiscountType == Voucher.FixedAmount && input.DiscountValue <= 0)
            ModelState.AddModelError(nameof(input.DiscountValue), "Số tiền giảm phải lớn hơn 0.");
        if (input.DiscountType == Voucher.FreeShipping)
        {
            input.DiscountValue = 0;
            input.MaxDiscountAmount = null;
        }

        if (!ModelState.IsValid)
            return await ShowVoucherForm(input);

        if (id.HasValue)
            db.Entry(voucher).CurrentValues.SetValues(input);
        else
            db.Vouchers.Add(input);

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            ModelState.AddModelError("", "Số lượt dùng vừa thay đổi. Mở lại voucher để kiểm tra trước khi lưu.");
            return await ShowVoucherForm(input);
        }
        catch (DbUpdateException e) when (e.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 })
        {
            ModelState.AddModelError(nameof(input.Code), "Mã voucher đã tồn tại.");
            return await ShowVoucherForm(input);
        }

        TempData["VoucherSuccess"] = "Đã lưu voucher.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> PromotionForm(int? id)
    {
        var promotion = id.HasValue
            ? await db.Promotions.FindAsync(id.Value)
            : new Promotion { StartDate = Today, EndDate = Today.AddDays(30) };
        return promotion is null ? NotFound() : View(promotion);
    }

    [HttpPost]
    public async Task<IActionResult> PromotionForm(int? id, Promotion input)
    {
        var promotion = id.HasValue ? await db.Promotions.FindAsync(id.Value) : new Promotion();
        if (promotion is null)
            return NotFound();

        input.PromotionId = promotion.PromotionId;
        input.CreatedAt = promotion.CreatedAt;
        input.UpdatedAt = DateTime.UtcNow;
        CheckDates(input.StartDate, input.EndDate);
        if (!ModelState.IsValid)
            return View(input);

        if (id.HasValue)
            db.Entry(promotion).CurrentValues.SetValues(input);
        else
            db.Promotions.Add(input);

        await db.SaveChangesAsync();
        TempData["VoucherSuccess"] = "Đã lưu chương trình khuyến mãi.";
        return RedirectToAction(nameof(Index));
    }

    private void CheckDates(DateTime start, DateTime end)
    {
        if (start == default || end == default || end < start)
            ModelState.AddModelError(nameof(Voucher.EndDate), "Chọn ngày bắt đầu và ngày kết thúc hợp lệ.");
    }

    private async Task<IActionResult> ShowVoucherForm(Voucher voucher)
    {
        var promotions = await db.Promotions.AsNoTracking().OrderBy(x => x.PromotionName).ToListAsync();
        ViewBag.PromotionOptions = new SelectList(promotions, nameof(Promotion.PromotionId), nameof(Promotion.PromotionName));
        return View(nameof(VoucherForm), voucher);
    }
}
