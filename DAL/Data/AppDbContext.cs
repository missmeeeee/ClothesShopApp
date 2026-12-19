using System;
using System.Collections.Generic;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DAL.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Administrator> Administrators { get; set; }

    public virtual DbSet<BasketsClothe> BasketsClothes { get; set; }

    public virtual DbSet<Buyer> Buyers { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Clothe> Clothes { get; set; }

    public virtual DbSet<ClothesParam> ClothesParams { get; set; }

    public virtual DbSet<DiscountCoupon> DiscountCoupons { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderItem> OrderItems { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<WishlistClothe> WishlistClothes { get; set; }

    public virtual DbSet<Worker> Workers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Administrator>(entity =>
        {
            entity.HasIndex(e => e.UserId, "UQ_Administrators_UserId").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Surname).HasMaxLength(100);

            entity.HasOne(d => d.User).WithOne(p => p.Administrator)
                .HasForeignKey<Administrator>(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Administrators_Users");
        });

        modelBuilder.Entity<BasketsClothe>(entity =>
        {
            entity.HasKey(e => e.BasketId);

            entity.ToTable("Baskets_Clothes");

            entity.HasIndex(e => e.ClothesParamsId, "IX_Baskets_Clothes_ClothesParamsId");

            entity.HasIndex(e => new { e.BuyerId, e.ClothesParamsId }, "UQ_Baskets_Clothes").IsUnique();

            entity.Property(e => e.AddedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_Baskets_Clothes_AddedAt");
            entity.Property(e => e.Quantity).HasDefaultValue(1, "DF_Baskets_Clothes_Quantity");

            entity.HasOne(d => d.Buyer).WithMany(p => p.BasketsClothes)
                .HasForeignKey(d => d.BuyerId)
                .HasConstraintName("FK_Baskets_Clothes_Buyers");

            entity.HasOne(d => d.ClothesParams).WithMany(p => p.BasketsClothes)
                .HasForeignKey(d => d.ClothesParamsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Baskets_Clothes_Params");
        });

        modelBuilder.Entity<Buyer>(entity =>
        {
            entity.HasIndex(e => e.UserId, "UQ_Buyers_UserId").IsUnique();

            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Phone).HasMaxLength(30);
            entity.Property(e => e.Surname).HasMaxLength(100);

            entity.HasOne(d => d.User).WithOne(p => p.Buyer)
                .HasForeignKey<Buyer>(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Buyers_Users");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasIndex(e => new { e.ParentCategoryId, e.Name }, "UQ_Categories_Name").IsUnique();

            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Categories_IsActive");
            entity.Property(e => e.Name).HasMaxLength(100);

            entity.HasOne(d => d.ParentCategory).WithMany(p => p.InverseParentCategory)
                .HasForeignKey(d => d.ParentCategoryId)
                .HasConstraintName("FK_Categories_Parent");
        });

        modelBuilder.Entity<Clothe>(entity =>
        {
            entity.HasKey(e => e.ClothesId);

            entity.HasIndex(e => e.Brand, "IX_Clothes_Brand");

            entity.HasIndex(e => new { e.CategoryId, e.Gender }, "IX_Clothes_CategoryId_Gender");

            entity.HasIndex(e => e.CreatedAt, "IX_Clothes_CreatedAt").IsDescending();

            entity.Property(e => e.Brand).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_Clothes_CreatedAt");
            entity.Property(e => e.Gender).HasMaxLength(20);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Clothes_IsActive");
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.Photo).HasMaxLength(500);

            entity.HasOne(d => d.Category).WithMany(p => p.Clothes)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Clothes_Categories");
        });

        modelBuilder.Entity<ClothesParam>(entity =>
        {
            entity.HasKey(e => e.ClothesParamsId);

            entity.HasIndex(e => e.Price, "IX_ClothesParams_Price");

            entity.HasIndex(e => new { e.ClothesId, e.Size, e.Color }, "UQ_ClothesParams_Variant").IsUnique();

            entity.Property(e => e.Color).HasMaxLength(50);
            entity.Property(e => e.Price).HasColumnType("decimal(19, 2)");
            entity.Property(e => e.Size).HasMaxLength(30);

            entity.HasOne(d => d.Clothes).WithMany(p => p.ClothesParams)
                .HasForeignKey(d => d.ClothesId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ClothesParams_Clothes");
        });

        modelBuilder.Entity<DiscountCoupon>(entity =>
        {
            entity.HasIndex(e => e.CategoryId, "IX_DiscountCoupons_CategoryId");

            entity.HasIndex(e => e.Code, "UQ_DiscountCoupons_Code").IsUnique();

            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_DiscountCoupons_IsActive");
            entity.Property(e => e.MinOrderAmount).HasColumnType("decimal(19, 2)");
            entity.Property(e => e.StartDate).HasDefaultValueSql("(sysutcdatetime())", "DF_DiscountCoupons_StartDate");

            entity.HasOne(d => d.Category).WithMany(p => p.DiscountCoupons)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("FK_DiscountCoupons_Categories");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasIndex(e => new { e.BuyerId, e.OrderDate }, "IX_Orders_BuyerId_OrderDate").IsDescending(false, true);

            entity.HasIndex(e => e.DiscountCouponId, "IX_Orders_DiscountCouponId");

            entity.HasIndex(e => e.Status, "IX_Orders_Status");

            entity.Property(e => e.DiscountAmount).HasColumnType("decimal(19, 2)");
            entity.Property(e => e.OrderDate).HasDefaultValueSql("(sysutcdatetime())", "DF_Orders_OrderDate");
            entity.Property(e => e.ShippingAddress).HasMaxLength(500);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Создан", "DF_Orders_Status");
            entity.Property(e => e.Subtotal).HasColumnType("decimal(19, 2)");
            entity.Property(e => e.TotalPrice)
                .HasComputedColumnSql("([Subtotal]-[DiscountAmount])", true)
                .HasColumnType("decimal(20, 2)");

            entity.HasOne(d => d.Buyer).WithMany(p => p.Orders)
                .HasForeignKey(d => d.BuyerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orders_Buyers");

            entity.HasOne(d => d.DiscountCoupon).WithMany(p => p.Orders)
                .HasForeignKey(d => d.DiscountCouponId)
                .HasConstraintName("FK_Orders_DiscountCoupons");
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasIndex(e => e.ClothesParamsId, "IX_OrderItems_ClothesParamsId");

            entity.HasIndex(e => new { e.OrderId, e.ClothesParamsId }, "UQ_OrderItems_Variant").IsUnique();

            entity.Property(e => e.PriceAtPurchase).HasColumnType("decimal(19, 2)");
            entity.Property(e => e.ProductName).HasMaxLength(255);
            entity.Property(e => e.SelectedColor).HasMaxLength(50);
            entity.Property(e => e.SelectedSize).HasMaxLength(30);
            entity.Property(e => e.TotalPrice)
                .HasComputedColumnSql("([PriceAtPurchase]*[Quantity])", true)
                .HasColumnType("decimal(30, 2)");

            entity.HasOne(d => d.ClothesParams).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.ClothesParamsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderItems_ClothesParams");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderItems_Orders");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.Login, "UQ_Users_Login").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_Users_CreatedAt");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Users_IsActive");
            entity.Property(e => e.Login).HasMaxLength(100);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
        });

        modelBuilder.Entity<WishlistClothe>(entity =>
        {
            entity.HasKey(e => e.WishlistId);

            entity.ToTable("Wishlist_Clothes");

            entity.HasIndex(e => e.ClothesId, "IX_Wishlist_Clothes_ClothesId");

            entity.HasIndex(e => new { e.BuyerId, e.ClothesId }, "UQ_Wishlist_Clothes").IsUnique();

            entity.Property(e => e.AddedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_Wishlist_Clothes_AddedAt");

            entity.HasOne(d => d.Buyer).WithMany(p => p.WishlistClothes)
                .HasForeignKey(d => d.BuyerId)
                .HasConstraintName("FK_Wishlist_Clothes_Buyers");

            entity.HasOne(d => d.Clothes).WithMany(p => p.WishlistClothes)
                .HasForeignKey(d => d.ClothesId)
                .HasConstraintName("FK_Wishlist_Clothes_Clothes");
        });

        modelBuilder.Entity<Worker>(entity =>
        {
            entity.HasIndex(e => e.UserId, "UQ_Workers_UserId").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Surname).HasMaxLength(100);

            entity.HasOne(d => d.User).WithOne(p => p.Worker)
                .HasForeignKey<Worker>(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Workers_Users");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
