using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Syncortex.EdTech.DTOs.Product;

namespace Syncortex.EdTech.Repository.Models;

public partial class SyncortexAcademyContext : DbContext
{
    public SyncortexAcademyContext()
    {
    }

    public SyncortexAcademyContext(DbContextOptions<SyncortexAcademyContext> options)
        : base(options)
    {
    }

    public virtual DbSet<User> Users { get; set; }
    public virtual DbSet<Members> Members { get; set; }
    public virtual DbSet<Category> Categories { get; set; }
    public virtual DbSet<Products> Products { get; set; }
    public virtual DbSet<Orders> Orders { get; set; }
    public virtual DbSet<Rating> Rating { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        //optionsBuilder.UseSqlServer("Server=PRINCE-PC;Database=Mallusmart;Trusted_Connection=True;TrustServerCertificate=True");
        optionsBuilder.UseSqlServer("Server=103.21.58.78;Database=Mallusmart;User Id=mallusmart_user;Password=mallusmart@2026;TrustServerCertificate=True;");
        //optionsBuilder.UseSqlServer("Server=PRINCE-PC;Database=Mallusmart;Trusted_Connection=True;TrustServerCertificate=True");

    }
    // => optionsBuilder.UseSqlServer("Server=PRINCE-PC;Database=SyncortexAcademy;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(e => e.UserId)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("UserID");
            entity.Property(e => e.Address)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.City)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ConfirmationToken)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.ConfirmationTokenExpiration).HasColumnType("datetime");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Gender)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Password)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.State)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Zip)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("Category", "dbo"); // ✅ correct place
            entity.Property(e => e.id)
              .HasMaxLength(100)
              .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime")
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.IsActive)
                .HasMaxLength(100)
                .IsUnicode(false);

        });

        modelBuilder.Entity<Products>(entity =>
        {
            entity.ToTable("Products");
            entity.HasKey(e => e.id);
        });
        modelBuilder.Entity<Rating>(entity =>
        {
            entity.ToTable("Rating");
            entity.HasKey(e => e.ID);
        });
        modelBuilder.Entity<Orders>(entity =>
        {
            entity.ToTable("Orders");
            entity.HasKey(e => e.id);
        });
        //modelBuilder.Entity<Products>(entity =>
        //{
        //    entity.ToTable("Products", "dbo");

        //    // Primary Key
        //    entity.HasKey(e => e.id);

        //    entity.Property(e => e.id)
        //        .ValueGeneratedOnAdd();

        //    // INT fields (NO HasMaxLength ❌)
        //    entity.Property(e => e.MemberID)
        //        .IsRequired();

        //    entity.Property(e => e.CategoryID)
        //        .IsRequired();

        //    entity.Property(e => e.Quantity);

        //    // STRING fields
        //    entity.Property(e => e.ProductName)
        //        .HasMaxLength(100)
        //        .IsUnicode(true) // matches nvarchar
        //        .IsRequired();

        //    entity.Property(e => e.Description)
        //        .HasColumnType("nvarchar(max)");

        //    entity.Property(e => e.Image)
        //        .HasColumnType("nvarchar(max)")
        //        .IsRequired();

        //    // NUMERIC
        //    entity.Property(e => e.Price)
        //        .HasColumnType("numeric(18,0)");

        //    // DATETIME
        //    entity.Property(e => e.CreatedOn)
        //        .HasColumnType("datetime")
        //        .IsRequired();

        //    entity.Property(e => e.ModifiedOn)
        //        .HasColumnType("datetime");

        //    // BIT
        //    entity.Property(e => e.IsActive)
        //        .HasColumnType("bit")
        //        .IsRequired();
        //});

        //modelBuilder.Entity<Members>(entity =>
        //{
        //    entity.ToTable("Members", "dbo"); // ✅ correct place
        //    entity.Property(e => e.id)
        //      .HasMaxLength(100)
        //      .IsUnicode(false);
        //    entity.Property(e => e.Name)
        //        .HasMaxLength(100)
        //        .IsUnicode(false);
        //    entity.Property(e => e.BusinessName)
        //        .HasMaxLength(100)
        //        .IsUnicode(false);
        //    entity.Property(e => e.Place)
        //      .HasMaxLength(100)
        //      .IsUnicode(false);
        //    entity.Property(e => e.District)
        //      .HasMaxLength(100)
        //      .IsUnicode(false);
        //    entity.Property(e => e.Product)
        //      .HasMaxLength(100)
        //      .IsUnicode(false);
        //    entity.Property(e => e.ContactNumber)
        //      .HasMaxLength(100)
        //      .IsUnicode(false);
        //    entity.Property(e => e.LicenceNumber)
        //      .HasMaxLength(100)
        //      .IsUnicode(false);
        //    entity.Property(e => e.OwnProduct).HasColumnType("bit")
        //      .IsUnicode(false);
        //    entity.Property(e => e.CreatedOn).HasColumnType("datetime")
        //        .HasMaxLength(100)
        //        .IsUnicode(false);
        //    entity.Property(e => e.ModifiedOn).HasColumnType("datetime")
        //      .HasMaxLength(100)
        //      .IsUnicode(false);
        //    entity.Property(e => e.IsActive).HasColumnType("bit")
        //        .IsUnicode(false);

        //});

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
