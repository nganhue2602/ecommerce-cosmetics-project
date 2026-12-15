
using Microsoft.EntityFrameworkCore;
using Washup.Web.Models;

namespace Washup.Web.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<CustomerAddress> CustomerAddresses => Set<CustomerAddress>();

    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();

    public DbSet<MembershipSubscription> MembershipSubscriptions => Set<MembershipSubscription>();

    // User and store
    public DbSet<User> Users => Set<User>();
    public DbSet<Shop> Shops => Set<Shop>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<ServiceCategory> ServiceCategories => Set<ServiceCategory>();

    // Order
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    // Shipping
    public DbSet<ShippingDetail> ShippingDetails => Set<ShippingDetail>();

    // Promotion and payment
    public DbSet<Promotion> Promotions => Set<Promotion>();
    public DbSet<Voucher> Vouchers => Set<Voucher>();
    public DbSet<Payment> Payments => Set<Payment>();

    // Review
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<ReviewImage> ReviewImages => Set<ReviewImage>();
    public DbSet<HelpfulVote> HelpfulVotes => Set<HelpfulVote>();
    public DbSet<ReviewReport> ReviewReports => Set<ReviewReport>();
    public DbSet<AdminReply> AdminReplies => Set<AdminReply>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ChatMessage>()
            .HasOne(x => x.Customer)
            .WithMany()
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ChatMessage>()
            .HasIndex(x => new
            {
                x.CustomerId,
                x.ShopId,
                x.ChatMessageId
            });

        // Table names
        modelBuilder.Entity<User>().ToTable("User");
        modelBuilder.Entity<Shop>().ToTable("Shop");
        modelBuilder.Entity<Service>().ToTable("Service");
        modelBuilder.Entity<ServiceCategory>().ToTable("ServiceCategory");
        modelBuilder.Entity<Order>().ToTable("Order");
        modelBuilder.Entity<OrderItem>().ToTable("OrderItem");
        modelBuilder.Entity<ShippingDetail>().ToTable("ShippingDetails");
        modelBuilder.Entity<Promotion>().ToTable("Promotion");
        modelBuilder.Entity<Voucher>().ToTable("Voucher");
        modelBuilder.Entity<Payment>().ToTable("Payment");
        modelBuilder.Entity<Review>().ToTable("Review");
        modelBuilder.Entity<ReviewImage>().ToTable("ReviewImage");
        modelBuilder.Entity<HelpfulVote>().ToTable("HelpfulVote");
        modelBuilder.Entity<ReviewReport>().ToTable("ReviewReport");
        modelBuilder.Entity<AdminReply>().ToTable("AdminReply");

        // Default values
        modelBuilder.Entity<User>()
            .Property(x => x.IsActive)
            .HasDefaultValue(true);

        modelBuilder.Entity<Shop>()
            .Property(x => x.IsActive)
            .HasDefaultValue(true);
        modelBuilder.Entity<ServiceCategory>()
            .Property(x => x.IsActive)
            .HasDefaultValue(true);

        modelBuilder.Entity<Service>()
            .Property(x => x.IsActive)
            .HasDefaultValue(true);

        // User - Shop: 1-N
        modelBuilder.Entity<Shop>()
            .HasOne(x => x.Owner)
            .WithMany()
            .HasForeignKey(x => x.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);
        // ServiceCategory - Service: 1-N
        modelBuilder.Entity<Service>()
            .HasOne(x => x.ServiceCategory)
            .WithMany(x => x.Services)
            .HasForeignKey(x => x.ServiceCategoryId)
            .OnDelete(DeleteBehavior.Restrict);
        // Order - User: N-1
        modelBuilder.Entity<Order>()
            .HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Order - Shop: N-1
        modelBuilder.Entity<Order>()
            .HasOne(x => x.Shop)
            .WithMany()
            .HasForeignKey(x => x.ShopId)
            .OnDelete(DeleteBehavior.Restrict);

        // Order - Voucher: N-1
        modelBuilder.Entity<Order>()
            .HasOne(x => x.Voucher)
            .WithMany(x => x.Orders)
            .HasForeignKey(x => x.VoucherId)
            .OnDelete(DeleteBehavior.Restrict);

        // Order - OrderItem: 1-N
        modelBuilder.Entity<OrderItem>()
            .HasOne(x => x.Order)
            .WithMany(x => x.OrderItems)
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        // Order - ShippingDetails: 1-1 (optional)
        modelBuilder.Entity<ShippingDetail>()
            .HasOne(x => x.Order)
            .WithOne(x => x.ShippingDetail)
            .HasForeignKey<ShippingDetail>(x => x.OrderId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        // Promotion - Voucher: 1-N
        modelBuilder.Entity<Voucher>()
            .HasOne(x => x.Promotion)
            .WithMany(x => x.Vouchers)
            .HasForeignKey(x => x.PromotionId)
            .OnDelete(DeleteBehavior.Restrict);

        // Order - Payment: 1-N
        modelBuilder.Entity<Payment>()
            .HasOne(x => x.Order)
            .WithMany(x => x.Payments)
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        // Unique indexes
        modelBuilder.Entity<Order>()
            .HasIndex(x => new
            {
                x.UserId,
                x.CheckoutToken,
                x.ShopId
            })
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasIndex(x => x.Email)
            .IsUnique();

        modelBuilder.Entity<Voucher>()
            .HasIndex(x => x.Code)
            .IsUnique();

        // Review - OrderItem: 1-1
        modelBuilder.Entity<Review>()
            .HasOne(x => x.OrderItem)
            .WithOne()
            .HasForeignKey<Review>(x => x.OrderItemId)
            .OnDelete(DeleteBehavior.Restrict);

        // HelpfulVote unique index
        modelBuilder.Entity<HelpfulVote>()
            .HasIndex(x => new { x.ReviewId, x.UserId })
            .IsUnique();

        // AdminReply - Review: 1-1
        modelBuilder.Entity<AdminReply>()
            .HasOne(x => x.Review)
            .WithOne()
            .HasForeignKey<AdminReply>(x => x.ReviewId)
            .OnDelete(DeleteBehavior.Restrict);

        // ReviewReport - Processor
        modelBuilder.Entity<ReviewReport>()
            .HasOne(x => x.Processor)
            .WithMany()
            .HasForeignKey(x => x.ProcessedBy)
            .OnDelete(DeleteBehavior.Restrict);

        // Review constraints
        modelBuilder.Entity<Review>()
            .ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Review_Rating",
                    "Rating BETWEEN 1 AND 5");

                t.HasCheckConstraint(
                    "CK_Review_Status",
                    "Status IN ('Pending','Approved','Rejected','Hidden')");
            });

        // Ensure all foreign keys use Restrict
        foreach (var foreignKey in modelBuilder.Model
                     .GetEntityTypes()
                     .SelectMany(x => x.GetForeignKeys()))
        {
            foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
        }
    }
}
