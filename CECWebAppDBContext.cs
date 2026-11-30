using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using CECWebApp.Domain.Entities;

namespace CECWebApp.Infrastructure.Data
{
    public partial class CECWebAppDBContext : DbContext
    {
        public CECWebAppDBContext()
        {
        }

        public CECWebAppDBContext(DbContextOptions<CECWebAppDBContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Attendee> Attendees { get; set; } = null!;
        public virtual DbSet<Event> Events { get; set; } = null!;
        public virtual DbSet<UserRole> UserRoles { get; set; } = null!;
        public virtual DbSet<WebAppUser> WebAppUsers { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Attendee>(entity =>
            {
                entity.Property(e => e.AttendeeName).HasMaxLength(150);

                entity.Property(e => e.Phone).HasMaxLength(15);

                entity.HasOne(d => d.Event)
                    .WithMany(p => p.Attendees)
                    .HasForeignKey(d => d.EventId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Attendees_EventId");
            });

            modelBuilder.Entity<Event>(entity =>
            {
                entity.Property(e => e.EventDate).HasColumnType("datetime");

                entity.Property(e => e.EventLocation).HasMaxLength(150);

                entity.Property(e => e.Title).HasMaxLength(200);
            });

            modelBuilder.Entity<UserRole>(entity =>
            {
                entity.Property(e => e.UserRoleName).HasMaxLength(150);
            });

            modelBuilder.Entity<WebAppUser>(entity =>
            {
                entity.HasIndex(e => e.WebAppUserName, "UQ_WebAppUsers_WebAppUserName")
                    .IsUnique();

                entity.Property(e => e.UserPasswordHash).HasMaxLength(512);

                entity.Property(e => e.WebAppUserFullName).HasMaxLength(150);

                entity.Property(e => e.WebAppUserName).HasMaxLength(150);

                entity.HasOne(d => d.WebAppUserRole)
                    .WithMany(p => p.WebAppUsers)
                    .HasForeignKey(d => d.WebAppUserRoleId)
                    .HasConstraintName("FK_WebAppUsers_WebAppUserRoleId");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
