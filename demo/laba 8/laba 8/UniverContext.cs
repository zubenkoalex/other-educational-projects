using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace laba_8;

public partial class UniverContext : DbContext
{
    public UniverContext()
    {
    }

    public UniverContext(DbContextOptions<UniverContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Facultet> Facultets { get; set; }

    public virtual DbSet<Grooup> Grooups { get; set; }

    public virtual DbSet<Predmet> Predmets { get; set; }

    public virtual DbSet<Prepod> Prepods { get; set; }

    public virtual DbSet<Special> Specials { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<Univer> Univers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=Santiago;Database=Univer;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true;encrypt=false");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Facultet>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Facultet__3214EC2709A53394");

            entity.ToTable("Facultet");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.DescriptionFacult)
                .HasMaxLength(238)
                .HasColumnName("description_facult");
            entity.Property(e => e.SpecialId).HasColumnName("special_id");
            entity.Property(e => e.TitleFacult)
                .HasMaxLength(40)
                .HasColumnName("Title_facult");

            entity.HasOne(d => d.Special).WithMany(p => p.Facultets)
                .HasForeignKey(d => d.SpecialId)
                .HasConstraintName("FK__Facultet__specia__44FF419A");
        });

        modelBuilder.Entity<Grooup>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Grooup__3214EC2798D0CFAD");

            entity.ToTable("Grooup");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.NumberGroup)
                .HasMaxLength(33)
                .HasColumnName("Number_group");
            entity.Property(e => e.StudentId).HasColumnName("Student_id");

            entity.HasOne(d => d.Student).WithMany(p => p.Grooups)
                .HasForeignKey(d => d.StudentId)
                .HasConstraintName("FK__Grooup__Student___3E52440B");
        });

        modelBuilder.Entity<Predmet>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Predmet__3214EC273ECDE84A");

            entity.ToTable("Predmet");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.CountHours).HasColumnName("count_hours");
            entity.Property(e => e.DescriptionPredm)
                .HasMaxLength(10)
                .HasColumnName("description_predm");
            entity.Property(e => e.PrepodId).HasColumnName("prepod_id");
            entity.Property(e => e.TitlePred)
                .HasMaxLength(55)
                .HasColumnName("title_pred");

            entity.HasOne(d => d.Prepod).WithMany(p => p.Predmets)
                .HasForeignKey(d => d.PrepodId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Predmet__prepod___398D8EEE");
        });

        modelBuilder.Entity<Prepod>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Prepod__3214EC2701F4C819");

            entity.ToTable("Prepod");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.Auditoria)
                .HasMaxLength(10)
                .HasColumnName("auditoria");
            entity.Property(e => e.Fio).HasMaxLength(55);
        });

        modelBuilder.Entity<Special>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Special__3214EC27F270B81D");

            entity.ToTable("Special");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.DescriptionSpecial)
                .HasMaxLength(238)
                .HasColumnName("description_special");
            entity.Property(e => e.GrooupId).HasColumnName("grooup_id");
            entity.Property(e => e.PredmetId).HasColumnName("predmet_id");
            entity.Property(e => e.TitleSpecial)
                .HasMaxLength(40)
                .HasColumnName("Title_special");

            entity.HasOne(d => d.Grooup).WithMany(p => p.Specials)
                .HasForeignKey(d => d.GrooupId)
                .HasConstraintName("FK__Special__grooup___412EB0B6");

            entity.HasOne(d => d.Predmet).WithMany(p => p.Specials)
                .HasForeignKey(d => d.PredmetId)
                .HasConstraintName("FK__Special__predmet__4222D4EF");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Student__3214EC27399BF38E");

            entity.ToTable("Student");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.Fio).HasMaxLength(50);
            entity.Property(e => e.NumberTicket)
                .HasMaxLength(233)
                .HasColumnName("Number_ticket");
        });

        modelBuilder.Entity<Univer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Univer__3214EC276444410C");

            entity.ToTable("Univer");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.City).HasMaxLength(40);
            entity.Property(e => e.FacultId).HasColumnName("facult_id");
            entity.Property(e => e.NameUniver)
                .HasMaxLength(40)
                .HasColumnName("Name_univer");

            entity.HasOne(d => d.Facult).WithMany(p => p.Univers)
                .HasForeignKey(d => d.FacultId)
                .HasConstraintName("FK__Univer__facult_i__47DBAE45");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
