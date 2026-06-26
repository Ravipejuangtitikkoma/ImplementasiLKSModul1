using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Ekspedisi.Models;

public partial class EkspedisiProvinsiDbContext : DbContext
{
    public EkspedisiProvinsiDbContext()
    {
    }

    public EkspedisiProvinsiDbContext(DbContextOptions<EkspedisiProvinsiDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Courier> Couriers { get; set; }

    public virtual DbSet<Shipment> Shipments { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=EkspedisiProvinsiDb;Integrated Security=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Courier>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.NoHp).HasColumnName("No_Hp");
        });

        modelBuilder.Entity<Shipment>(entity =>
        {
            entity.HasIndex(e => e.CourierId, "IX_Shipments_Courier_ID");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CourierId).HasColumnName("Courier_ID");
            entity.Property(e => e.NamaPenerima).HasColumnName("Nama_Penerima");

            entity.HasOne(d => d.Courier).WithMany(p => p.Shipments).HasForeignKey(d => d.CourierId);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(e => e.UserId).HasColumnName("User_ID");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
