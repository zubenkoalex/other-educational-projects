using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using paul_4_enn.Models;

namespace paul_4_enn.Data;

public partial class Paul4Context : DbContext
{
    public Paul4Context()
    {
    }

    public Paul4Context(DbContextOptions<Paul4Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Bid> Bids { get; set; }

    public virtual DbSet<Client> Clients { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=Santiago;Database=paul4;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true;encrypt=false");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Bid>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bid__3214EC070A29EBB1");

            entity.ToTable("Bid");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ClientId).HasColumnName("ClientID");
            entity.Property(e => e.Descriptions).HasMaxLength(100);
            entity.Property(e => e.ModelAuto).HasMaxLength(100);
            entity.Property(e => e.Status).HasMaxLength(100);
            entity.Property(e => e.TypeAuto).HasMaxLength(100);

            entity.HasOne(d => d.Client).WithMany(p => p.Bids)
                .HasForeignKey(d => d.ClientId)
                .HasConstraintName("FK__Bid__ClientID__3B75D760");
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Clients__3214EC27ACBE8097");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.Fio).HasMaxLength(100);
            entity.Property(e => e.NumberPhone).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
