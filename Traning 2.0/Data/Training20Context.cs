using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;
using Traning_2._0.Models;
using Type = Traning_2._0.Models.Type;

namespace Traning_2._0.Data;

public partial class Training20Context : DbContext
{
    public Training20Context()
    {
    }

    public Training20Context(DbContextOptions<Training20Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Athlete> Athletes { get; set; }

    public virtual DbSet<Attendance> Attendances { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<SkillLevel> SkillLevels { get; set; }

    public virtual DbSet<Traning> Tranings { get; set; }

    public virtual DbSet<Type> Types { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=192.168.200.13;database=\"Training 2.0\";user=student;password=student", Microsoft.EntityFrameworkCore.ServerVersion.Parse("10.3.39-mariadb"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_general_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Athlete>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.HasIndex(e => e.CategoryId, "FK_Athletes_CategoryId");

            entity.HasIndex(e => e.SkillLevelId, "FK_Athletes_SkillLevelId");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.CategoryId).HasColumnType("int(11)");
            entity.Property(e => e.FirstName).HasMaxLength(255);
            entity.Property(e => e.LastName).HasMaxLength(255);
            entity.Property(e => e.SkillLevelId).HasColumnType("int(11)");

            entity.HasOne(d => d.Category).WithMany(p => p.Athletes)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Athletes_CategoryId");

            entity.HasOne(d => d.SkillLevel).WithMany(p => p.Athletes)
                .HasForeignKey(d => d.SkillLevelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Athletes_SkillLevelId");
        });

        modelBuilder.Entity<Attendance>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.HasIndex(e => e.AthleteId, "FK_Attendances_AthleteId");

            entity.HasIndex(e => e.TraningId, "FK_Attendances_TraningId");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.AthleteId).HasColumnType("int(11)");
            entity.Property(e => e.Comment).HasMaxLength(255);
            entity.Property(e => e.Grade).HasColumnType("int(11)");
            entity.Property(e => e.TraningId).HasColumnType("int(11)");

            entity.HasOne(d => d.Athlete).WithMany(p => p.Attendances)
                .HasForeignKey(d => d.AthleteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Attendances_AthleteId");

            entity.HasOne(d => d.Traning).WithMany(p => p.Attendances)
                .HasForeignKey(d => d.TraningId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Attendances_TraningId");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("Category");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<SkillLevel>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("SkillLevel");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.Skill).HasMaxLength(255);
        });

        modelBuilder.Entity<Traning>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("Traning");

            entity.HasIndex(e => e.TypeId, "FK_Traning_TypeId");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.Date).HasColumnType("datetime");
            entity.Property(e => e.Duration).HasColumnType("int(11)");
            entity.Property(e => e.Title).HasMaxLength(255);
            entity.Property(e => e.TypeId).HasColumnType("int(11)");

            entity.HasOne(d => d.Type).WithMany(p => p.Tranings)
                .HasForeignKey(d => d.TypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Traning_TypeId");
        });

        modelBuilder.Entity<Type>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("Type");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.Type1)
                .HasMaxLength(255)
                .HasColumnName("Type");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
