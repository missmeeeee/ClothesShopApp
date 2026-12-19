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

    public virtual DbSet<Clothe> Clothes { get; set; }

    public virtual DbSet<ClothesParam> ClothesParams { get; set; }

    public virtual DbSet<DiscountCoupon> DiscountCoupons { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderEntity> OrderEntities { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<WishlistClothe> WishlistClothes { get; set; }

    public virtual DbSet<Worker> Workers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Administrator>(entity =>
        {
            entity.HasIndex(e => e.UserLogin, "UQ_Administrators_UserLogin").IsUnique();

            entity.Property(e => e.UserLogin).HasMaxLength(255);

            entity.HasOne(d => d.UserLoginNavigation).WithOne(p => p.Administrator)
                .HasForeignKey<Administrator>(d => d.UserLogin)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Administrators_User");
        });

        modelBuilder.Entity<BasketsClothe>(entity =>
        {
            entity.HasKey(e => e.BasketId);

            entity.ToTable("Baskets_Clothes");

            entity.Property(e => e.SelectedColor).HasMaxLength(255);
            entity.Property(e => e.SelectedSize).HasMaxLength(255);

            entity.HasOne(d => d.Buyer).WithMany(p => p.BasketsClothes)
                .HasForeignKey(d => d.BuyerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Baskets_Clothes_Buyers");

            entity.HasOne(d => d.Clothes).WithMany(p => p.BasketsClothes)
                .HasForeignKey(d => d.ClothesId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Baskets_Clothes_Clothes");
        });

        modelBuilder.Entity<Buyer>(entity =>
        {
            entity.HasIndex(e => e.UserLogin, "UQ_Buyers_UserLogin").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.UserLogin).HasMaxLength(255);

            entity.HasOne(d => d.UserLoginNavigation).WithOne(p => p.Buyer)
                .HasForeignKey<Buyer>(d => d.UserLogin)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Buyers_User");
        });

        modelBuilder.Entity<Clothe>(entity =>
        {
            entity.HasKey(e => e.ClothesId);

            entity.Property(e => e.Category).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.Photo).HasMaxLength(255);
        });

        modelBuilder.Entity<ClothesParam>(entity =>
        {
            entity.HasKey(e => new { e.ClothesParamsId, e.ClothesId });

            entity.Property(e => e.ClothesParamsId).ValueGeneratedOnAdd();
            entity.Property(e => e.Color).HasMaxLength(255);
            entity.Property(e => e.Price).HasColumnType("decimal(19, 2)");
            entity.Property(e => e.Size).HasMaxLength(255);

            entity.HasOne(d => d.Clothes).WithMany(p => p.ClothesParams)
                .HasForeignKey(d => d.ClothesId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ClothesParams_Clothes");
        });

        modelBuilder.Entity<DiscountCoupon>(entity =>
        {
            entity.HasKey(e => e.DiscountCoupons);

            entity.Property(e => e.Category).HasMaxLength(255);

            entity.HasOne(d => d.Order).WithMany(p => p.DiscountCoupons)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DiscountCoupons_Order");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("Order");

            entity.Property(e => e.ShippingAddres).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(255);
            entity.Property(e => e.TotalPrice).HasColumnType("decimal(19, 2)");

            entity.HasOne(d => d.Buyer).WithMany(p => p.Orders)
                .HasForeignKey(d => d.BuyerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Order_Buyers");
        });

        modelBuilder.Entity<OrderEntity>(entity =>
        {
            entity.ToTable("Order_Entity");

            entity.Property(e => e.OrderEntityId).HasColumnName("Order_EntityId");
            entity.Property(e => e.PriceAtPurchase).HasColumnType("decimal(19, 2)");
            entity.Property(e => e.SelectedColor).HasMaxLength(255);
            entity.Property(e => e.SelectedSize).HasMaxLength(255);

            entity.HasOne(d => d.Clothes).WithMany(p => p.OrderEntities)
                .HasForeignKey(d => d.ClothesId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Order_Entity_Clothes");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderEntities)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Order_Entity_Order");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Login);

            entity.ToTable("User");

            entity.Property(e => e.Login).HasMaxLength(255);
            entity.Property(e => e.Password).HasMaxLength(255);
        });

        modelBuilder.Entity<WishlistClothe>(entity =>
        {
            entity.HasKey(e => e.WishlistClothesId);

            entity.ToTable("Wishlist_Clothes");

            entity.Property(e => e.WishlistClothesId).HasColumnName("Wishlist_ClothesId");
            entity.Property(e => e.SelectedColor).HasMaxLength(255);
            entity.Property(e => e.SelectedSize).HasMaxLength(255);

            entity.HasOne(d => d.Buyer).WithMany(p => p.WishlistClothes)
                .HasForeignKey(d => d.BuyerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Wishlist_Clothes_Buyers");

            entity.HasOne(d => d.Clothes).WithMany(p => p.WishlistClothes)
                .HasForeignKey(d => d.ClothesId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Wishlist_Clothes_Clothes");
        });

        modelBuilder.Entity<Worker>(entity =>
        {
            entity.HasIndex(e => e.UserLogin, "UQ_Workers_UserLogin").IsUnique();

            entity.Property(e => e.UserLogin).HasMaxLength(255);

            entity.HasOne(d => d.UserLoginNavigation).WithOne(p => p.Worker)
                .HasForeignKey<Worker>(d => d.UserLogin)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Workers_User");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
