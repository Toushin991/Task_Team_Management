using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DAL.Domain;

public partial class Task_Team_ManagementContext : DbContext
{
    public Task_Team_ManagementContext(DbContextOptions<Task_Team_ManagementContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Task> Tasks { get; set; }

    public virtual DbSet<Team> Teams { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Task>(entity =>
        {
            entity.ToTable("Task");

            entity.Property(e => e.Status).HasMaxLength(50);

            entity.HasOne(d => d.AssignedToUser).WithMany(p => p.TaskAssignedToUsers)
                .HasForeignKey(d => d.AssignedToUserId)
                .HasConstraintName("FK_Task_User");

            entity.HasOne(d => d.CreatedyUser).WithMany(p => p.TaskCreatedyUsers)
                .HasForeignKey(d => d.CreatedyUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Task_User1");

            entity.HasOne(d => d.Team).WithMany(p => p.Tasks)
                .HasForeignKey(d => d.TeamId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Task_Team");
        });

        modelBuilder.Entity<Team>(entity =>
        {
            entity.ToTable("Team");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("User");

            entity.Property(e => e.Role).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
