
using System;
using System.ComponentModel.DataAnnotations;

namespace Washup.Web.Models;

public class Payment
{
    public int PaymentId { get; set; }

    public int OrderId { get; set; }

    [Required]
    [StringLength(50)]
    public string PaymentMethod { get; set; } = "";

    [StringLength(50)]
    public string? PaymentProvider { get; set; }

    public decimal Amount { get; set; }

    [StringLength(150)]
    public string? TransactionId { get; set; }

    [StringLength(150)]
    public string? PaymentReference { get; set; }

    // Unpaid, Paid, Failed, Cancelled
    [Required]
    [StringLength(30)]
    public string PaymentStatus { get; set; } = "Unpaid";

    [StringLength(100)]
    public string? ResponseCode { get; set; }

    [StringLength(500)]
    public string? ResponseMessage { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public DateTime? PaidAt { get; set; }

    public Order Order { get; set; } = null!;
}
