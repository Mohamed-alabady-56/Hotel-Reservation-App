using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.DAL
{
    public class HotelReservationContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionBuilder)
        {
            optionBuilder.UseSqlServer("Server=.;Database=HotelReservationDb;Trusted_Connection=True;TrustServerCertificate=True;");
            base.OnConfiguring(optionBuilder);
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Hotel> Hotels {  get; set; }
        public DbSet<Room> Rooms {  get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<CustomerPhoneNumbers> CustomerPhoneNumbers {  get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<CustomerPhoneNumbers>()
                .HasKey(cp => new { cp.CustomerID, cp.phoneNumber });

            modelBuilder.Entity<Reservation>()
                .Property(r => r.Status)
                .HasConversion<int>();

            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.Room)
                .WithMany(rm => rm.Reservations)
                .HasForeignKey(r => r.RoomId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
