using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SchoolPosechenieAPI.Models;

public partial class SchoolDbContext : DbContext
{
    public SchoolDbContext(DbContextOptions<SchoolDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Class> Classes { get; set; }

    public virtual DbSet<Lesson> Lessons { get; set; }

    public virtual DbSet<Posechenie> Posechenies { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<Subject> Subjects { get; set; }

    public virtual DbSet<Teacher> Teachers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Class>(entity =>
        {
            entity.HasKey(e => e.ClassesId).HasName("classes_pkey");

            entity.ToTable("classes");

            entity.HasIndex(e => e.ClassesName, "classes_classes_name_key").IsUnique();

            entity.Property(e => e.ClassesId)
                .UseIdentityAlwaysColumn()
                .HasColumnName("classes_id");
            entity.Property(e => e.ClassesName)
                .HasMaxLength(30)
                .HasColumnName("classes_name");
        });

        modelBuilder.Entity<Lesson>(entity =>
        {
            entity.HasKey(e => e.LessonsId).HasName("lessons_pkey");

            entity.ToTable("lessons");

            entity.Property(e => e.LessonsId)
                .UseIdentityAlwaysColumn()
                .HasColumnName("lessons_id");
            entity.Property(e => e.ClassesId).HasColumnName("classes_id");
            entity.Property(e => e.LessonsDate).HasColumnName("lessons_date");
            entity.Property(e => e.LessonsStartTime).HasColumnName("lessons_start_time");
            entity.Property(e => e.SubjectsId).HasColumnName("subjects_id");
            entity.Property(e => e.TeachersId).HasColumnName("teachers_id");

            entity.HasOne(d => d.Classes).WithMany(p => p.Lessons)
                .HasForeignKey(d => d.ClassesId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("lessons_classes_id_fkey");

            entity.HasOne(d => d.Subjects).WithMany(p => p.Lessons)
                .HasForeignKey(d => d.SubjectsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("lessons_subjects_id_fkey");

            entity.HasOne(d => d.Teachers).WithMany(p => p.Lessons)
                .HasForeignKey(d => d.TeachersId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("lessons_teachers_id_fkey");
        });

        modelBuilder.Entity<Posechenie>(entity =>
        {
            entity.HasKey(e => e.PosechenieId).HasName("posechenie_pkey");

            entity.ToTable("posechenie");

            entity.HasIndex(e => new { e.LessonsId, e.StudentsId }, "posechenie_lessons_id_students_id_key").IsUnique();

            entity.Property(e => e.PosechenieId)
                .UseIdentityAlwaysColumn()
                .HasColumnName("posechenie_id");
            entity.Property(e => e.LessonsId).HasColumnName("lessons_id");
            entity.Property(e => e.Status)
                .HasMaxLength(1)
                .HasColumnName("status");
            entity.Property(e => e.StudentsId).HasColumnName("students_id");

            entity.HasOne(d => d.Lessons).WithMany(p => p.Posechenies)
                .HasForeignKey(d => d.LessonsId)
                .HasConstraintName("posechenie_lessons_id_fkey");

            entity.HasOne(d => d.Students).WithMany(p => p.Posechenies)
                .HasForeignKey(d => d.StudentsId)
                .HasConstraintName("posechenie_students_id_fkey");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RolesId).HasName("roles_pkey");

            entity.ToTable("roles");

            entity.HasIndex(e => e.RolesName, "roles_roles_name_key").IsUnique();

            entity.Property(e => e.RolesId)
                .UseIdentityAlwaysColumn()
                .HasColumnName("roles_id");
            entity.Property(e => e.RolesName)
                .HasMaxLength(20)
                .HasColumnName("roles_name");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.StudentsId).HasName("students_pkey");

            entity.ToTable("students");

            entity.Property(e => e.StudentsId)
                .UseIdentityAlwaysColumn()
                .HasColumnName("students_id");
            entity.Property(e => e.ClassesId).HasColumnName("classes_id");
            entity.Property(e => e.StudentsFirstname)
                .HasMaxLength(100)
                .HasColumnName("students_firstname");
            entity.Property(e => e.StudentsLastname)
                .HasMaxLength(100)
                .HasColumnName("students_lastname");

            entity.HasOne(d => d.Classes).WithMany(p => p.Students)
                .HasForeignKey(d => d.ClassesId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("students_classes_id_fkey");
        });

        modelBuilder.Entity<Subject>(entity =>
        {
            entity.HasKey(e => e.SubjectsId).HasName("subjects_pkey");

            entity.ToTable("subjects");

            entity.HasIndex(e => e.SubjectsTitle, "subjects_subjects_title_key").IsUnique();

            entity.Property(e => e.SubjectsId)
                .UseIdentityAlwaysColumn()
                .HasColumnName("subjects_id");
            entity.Property(e => e.SubjectsTitle)
                .HasMaxLength(100)
                .HasColumnName("subjects_title");
        });

        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.HasKey(e => e.TeachersId).HasName("teachers_pkey");

            entity.ToTable("teachers");

            entity.HasIndex(e => e.TeachersLogin, "teachers_teachers_login_key").IsUnique();

            entity.Property(e => e.TeachersId)
                .UseIdentityAlwaysColumn()
                .HasColumnName("teachers_id");
            entity.Property(e => e.RolesId).HasColumnName("roles_id");
            entity.Property(e => e.TeachersFirstname)
                .HasMaxLength(70)
                .HasColumnName("teachers_firstname");
            entity.Property(e => e.TeachersLastname)
                .HasMaxLength(70)
                .HasColumnName("teachers_lastname");
            entity.Property(e => e.TeachersLogin)
                .HasMaxLength(70)
                .HasColumnName("teachers_login");
            entity.Property(e => e.TeachersPassword)
                .HasMaxLength(100)
                .HasColumnName("teachers_password");

            entity.HasOne(d => d.Roles).WithMany(p => p.Teachers)
                .HasForeignKey(d => d.RolesId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("teachers_roles_id_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
