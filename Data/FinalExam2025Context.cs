using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StudentAttendanceSystem.Models;

namespace StudentAttendanceSystem.Data;

public partial class FinalExam2025Context : IdentityDbContext<ApplicationUser>
{
    public FinalExam2025Context()
    {
    }

    public FinalExam2025Context(DbContextOptions<FinalExam2025Context> options)
        : base(options)
    {
    }

    // DbSets for our models
    public DbSet<Teacher> Teachers { get; set; }
    public DbSet<Student> Students { get; set; }
    public DbSet<Group> Groups { get; set; }
    public DbSet<Subject> Subjects { get; set; }
    public DbSet<AttendanceSession> AttendanceSessions { get; set; }
    public DbSet<AttendanceRecord> AttendanceRecords { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure relationships
        
        // Teacher -> ApplicationUser (One-to-One)
        modelBuilder.Entity<Teacher>()
            .HasOne(t => t.User)
            .WithMany()
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Student -> ApplicationUser (One-to-One)
        modelBuilder.Entity<Student>()
            .HasOne(s => s.User)
            .WithMany()
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Student -> Group (Many-to-One)
        modelBuilder.Entity<Student>()
            .HasOne(s => s.Group)
            .WithMany(g => g.Students)
            .HasForeignKey(s => s.GroupId)
            .OnDelete(DeleteBehavior.SetNull);

        // Group -> Teacher (Many-to-One)
        modelBuilder.Entity<Group>()
            .HasOne(g => g.Teacher)
            .WithMany(t => t.Groups)
            .HasForeignKey(g => g.TeacherId)
            .OnDelete(DeleteBehavior.SetNull);

        // AttendanceSession -> Group (Many-to-One)
        modelBuilder.Entity<AttendanceSession>()
            .HasOne(a => a.Group)
            .WithMany(g => g.AttendanceSessions)
            .HasForeignKey(a => a.GroupId)
            .OnDelete(DeleteBehavior.Cascade);

        // AttendanceSession -> Teacher (Many-to-One)
        modelBuilder.Entity<AttendanceSession>()
            .HasOne(a => a.Teacher)
            .WithMany(t => t.AttendanceSessions)
            .HasForeignKey(a => a.TeacherId)
            .OnDelete(DeleteBehavior.SetNull);

        // Subject -> Teacher (Many-to-One)
        modelBuilder.Entity<Subject>()
            .HasOne(s => s.Teacher)
            .WithMany()
            .HasForeignKey(s => s.TeacherId)
            .OnDelete(DeleteBehavior.SetNull);

        // AttendanceSession -> Subject (Many-to-One)
        modelBuilder.Entity<AttendanceSession>()
            .HasOne(a => a.Subject)
            .WithMany(s => s.AttendanceSessions)
            .HasForeignKey(a => a.SubjectId)
            .OnDelete(DeleteBehavior.SetNull);

        // AttendanceRecord -> Student (Many-to-One)
        modelBuilder.Entity<AttendanceRecord>()
            .HasOne(ar => ar.Student)
            .WithMany(s => s.AttendanceRecords)
            .HasForeignKey(ar => ar.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        // AttendanceRecord -> AttendanceSession (Many-to-One)
        modelBuilder.Entity<AttendanceRecord>()
            .HasOne(ar => ar.AttendanceSession)
            .WithMany(a => a.AttendanceRecords)
            .HasForeignKey(ar => ar.AttendanceSessionId)
            .OnDelete(DeleteBehavior.Cascade);

        // AttendanceRecord -> ApplicationUser (RecordedBy)
        modelBuilder.Entity<AttendanceRecord>()
            .HasOne(ar => ar.RecordedBy)
            .WithMany()
            .HasForeignKey(ar => ar.RecordedById)
            .OnDelete(DeleteBehavior.Restrict);

        // Unique constraints
        modelBuilder.Entity<Student>()
            .HasIndex(s => s.StudentNumber)
            .IsUnique();

        // Composite unique constraint for attendance records (one record per student per session)
        modelBuilder.Entity<AttendanceRecord>()
            .HasIndex(ar => new { ar.StudentId, ar.AttendanceSessionId })
            .IsUnique();

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
