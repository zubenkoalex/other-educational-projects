using System;
using System.Collections.Generic;
using Fit.Model.Entity;
using Microsoft.EntityFrameworkCore;

namespace Fit;

public partial class FitContext : DbContext
{
    public FitContext()
    {
    }

    public FitContext(DbContextOptions<FitContext> options)
        : base(options)
    {
    }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<АвтоКлиента> АвтоКлиентаs { get; set; }

    public virtual DbSet<Заказ> Заказs { get; set; }

    public virtual DbSet<ЗаказУслуга> ЗаказУслугаs { get; set; }

    public virtual DbSet<Клиент> Клиентs { get; set; }

    public virtual DbSet<МаркаАвтомобиля> МаркаАвтомобиляs { get; set; }

    public virtual DbSet<Механик> Механикs { get; set; }

    public virtual DbSet<МеханикУслуги> МеханикУслугиs { get; set; }

    public virtual DbSet<ОказанныеУслуги> ОказанныеУслугиs { get; set; }

    public virtual DbSet<Услуги> Услугиs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=Santiago;Database=Fit;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true;encrypt=false");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3214EC07CCC6890A");

            entity.HasIndex(e => e.Username, "UQ__Users__536C85E4AAEB0F75").IsUnique();

            entity.Property(e => e.Role).HasMaxLength(10);
            entity.Property(e => e.Username).HasMaxLength(255);
        });

        modelBuilder.Entity<АвтоКлиента>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Авто клиента_id_primary");

            entity.ToTable("Авто клиента");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.IdКлиента).HasColumnName("id клиента");
            entity.Property(e => e.IdМаркиАвтомобиля).HasColumnName("id марки автомобиля");

            entity.HasOne(d => d.IdКлиентаNavigation).WithMany(p => p.АвтоКлиентаs)
                .HasForeignKey(d => d.IdКлиента)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Авто клиента_id клиента_foreign");

            entity.HasOne(d => d.IdМаркиАвтомобиляNavigation).WithMany(p => p.АвтоКлиентаs)
                .HasForeignKey(d => d.IdМаркиАвтомобиля)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Авто клиента_id марки автомобиля_foreign");
        });

        modelBuilder.Entity<Заказ>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Заказ_id_primary");

            entity.ToTable("Заказ");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.IdКлиента).HasColumnName("id клиента");
            entity.Property(e => e.ВремяВыполнения).HasColumnName("Время выполнения");
            entity.Property(e => e.ДатаСоздания)
                .HasColumnType("datetime")
                .HasColumnName("Дата создания");
            entity.Property(e => e.СтатусЗаказа)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Статус заказа");

            entity.HasOne(d => d.IdКлиентаNavigation).WithMany(p => p.Заказs)
                .HasForeignKey(d => d.IdКлиента)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Заказ_id клиента_foreign");
        });

        modelBuilder.Entity<ЗаказУслуга>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Заказ-услуга");

            entity.Property(e => e.IdЗаказа).HasColumnName("id заказа");
            entity.Property(e => e.IdУслуги).HasColumnName("id услуги");
            entity.Property(e => e.СтатусУслуги)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Статус услуги");

            entity.HasOne(d => d.IdЗаказаNavigation).WithMany()
                .HasForeignKey(d => d.IdЗаказа)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Заказ_услуга_id заказа_foreign");

            entity.HasOne(d => d.IdУслугиNavigation).WithMany()
                .HasForeignKey(d => d.IdУслуги)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Заказ_услуга_id услуги_foreign");
        });

        modelBuilder.Entity<Клиент>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Клиент_id_primary");

            entity.ToTable("Клиент");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.IdМаркиАвтомобиля).HasColumnName("id марки автомобиля");
            entity.Property(e => e.ДатаРождения).HasColumnName("Дата рождения");
            entity.Property(e => e.Логин)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("логин");
            entity.Property(e => e.НомерАвтомобиля)
                .HasMaxLength(9)
                .IsUnicode(false)
                .HasColumnName("Номер автомобиля");
            entity.Property(e => e.НомерСтраховогоПолиса).HasColumnName("номер страхового полиса");
            entity.Property(e => e.Пароль)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("пароль");
            entity.Property(e => e.Телефон)
                .HasMaxLength(11)
                .IsUnicode(false);
            entity.Property(e => e.Фио)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ФИО");
        });

        modelBuilder.Entity<МаркаАвтомобиля>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Марка автомобиля_id_primary");

            entity.ToTable("Марка автомобиля");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Адрес)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.НазваниеКомпании)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Название компании");
            entity.Property(e => e.СтранаПроизводителя)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Страна производителя");
        });

        modelBuilder.Entity<Механик>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Механик_id_primary");

            entity.ToTable("Механик");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Логин)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Пароль)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ПоследняяДатаИВремяВхода)
                .HasColumnType("datetime")
                .HasColumnName("Последняя дата и время входа");
            entity.Property(e => e.Фио)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ФИО");
        });

        modelBuilder.Entity<МеханикУслуги>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Механик-услуги");

            entity.Property(e => e.IdМеханика).HasColumnName("id механика");
            entity.Property(e => e.IdУслуги).HasColumnName("id услуги");

            entity.HasOne(d => d.IdМеханикаNavigation).WithMany()
                .HasForeignKey(d => d.IdМеханика)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Механик_услуги_id механика_foreign");

            entity.HasOne(d => d.IdУслугиNavigation).WithMany()
                .HasForeignKey(d => d.IdУслуги)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Механик_услуги_id услуги_foreign");
        });

        modelBuilder.Entity<ОказанныеУслуги>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Оказанные услуги_id_primary");

            entity.ToTable("Оказанные услуги");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.IdМеханика).HasColumnName("id механика");
            entity.Property(e => e.IdУслуги).HasColumnName("id услуги");
            entity.Property(e => e.ДатаВыполнения)
                .HasColumnType("datetime")
                .HasColumnName("Дата выполнения");
            entity.Property(e => e.ДатаПоступления)
                .HasColumnType("datetime")
                .HasColumnName("Дата поступления");

            entity.HasOne(d => d.IdМеханикаNavigation).WithMany(p => p.ОказанныеУслугиs)
                .HasForeignKey(d => d.IdМеханика)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Оказанные услуги_id механика_foreign");

            entity.HasOne(d => d.IdУслугиNavigation).WithMany(p => p.ОказанныеУслугиs)
                .HasForeignKey(d => d.IdУслуги)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Оказанные услуги_id услуги_foreign");
        });

        modelBuilder.Entity<Услуги>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Услуги_id_primary");

            entity.ToTable("Услуги");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Наименование)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Описание)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.СрокВыполнения)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Срок выполнения");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
