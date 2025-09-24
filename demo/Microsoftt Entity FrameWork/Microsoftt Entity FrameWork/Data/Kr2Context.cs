using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoftt_Entity_FrameWork.Models;

namespace Microsoftt_Entity_FrameWork.Data;

public partial class Kr2Context : DbContext
{
    public Kr2Context()
    {
    }

    public Kr2Context(DbContextOptions<Kr2Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Bid> Bids { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=Santiago;Database=KR2;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true;encrypt=false");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Bid>(entity =>
        {
            entity.HasIndex(e => e.UserId, "IX_Bids_UserId");

            entity.HasOne(d => d.User).WithMany(p => p.Bids).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(e => e.Fio).HasColumnName("FIO");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
