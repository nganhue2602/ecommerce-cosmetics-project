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

    public DbSet<User> Users => Set<User>();
    public DbSet<Shop> Shops => Set<Shop>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Voucher> Vouchers => Set<Voucher>();
    public DbSet<Promotion> Promotions => Set<Promotion>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<ReviewImage> ReviewImages => Set<ReviewImage>();
    public DbSet<HelpfulVote> HelpfulVotes => Set<HelpfulVote>();
    public DbSet<ReviewReport> ReviewReports => Set<ReviewReport>();
    public DbSet<AdminReply> AdminReplies => Set<AdminReply>();
    public DbSet<ShippingDetail> ShippingDetails => Set<ShippingDetail>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>().ToTable("User");
        modelBuilder.Entity<Shop>().ToTable("Shop");
        modelBuilder.Entity<Service>().ToTable("Service");
        modelBuilder.Entity<Order>().ToTable("Order");
        modelBuilder.Entity<Promotion>().ToTable("Promotion");
        modelBuilder.Entity<Voucher>().ToTable("Voucher");
        modelBuilder.Entity<Voucher>().HasIndex(x => x.Code).IsUnique();
        modelBuilder.Entity<OrderItem>().ToTable("OrderItem");
        modelBuilder.Entity<Review>().ToTable("Review");
        modelBuilder.Entity<ReviewImage>().ToTable("ReviewImage");
        modelBuilder.Entity<HelpfulVote>().ToTable("HelpfulVote");
        modelBuilder.Entity<ReviewReport>().ToTable("ReviewReport");
        modelBuilder.Entity<AdminReply>().ToTable("AdminReply");
        modelBuilder.Entity<ShippingDetail>().ToTable("ShippingDetails");
    
        modelBuilder.Entity<User>()
            .HasIndex(x => x.Email)
            .IsUnique();

        modelBuilder.Entity<Review>()
            .HasOne(x => x.OrderItem)
            .WithOne()
            .HasForeignKey<Review>(x => x.OrderItemId);

        modelBuilder.Entity<HelpfulVote>()
            .HasIndex(x => new { x.ReviewId, x.UserId })
            .IsUnique();

        modelBuilder.Entity<AdminReply>()
            .HasOne(x => x.Review)
            .WithOne()
            .HasForeignKey<AdminReply>(x => x.ReviewId);

        modelBuilder.Entity<ReviewReport>()
            .HasOne(x => x.Processor)
            .WithMany()
            .HasForeignKey(x => x.ProcessedBy)
            .OnDelete(DeleteBehavior.Restrict);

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

        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var foreignKey in entity.GetForeignKeys())
            {
                foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }
    }
}
