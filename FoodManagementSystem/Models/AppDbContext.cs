using Microsoft.EntityFrameworkCore;
using MasterDetailsApp.Models;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace MasterDetailsApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Restaurant> Restaurants { get; set; }
        public DbSet<FoodItem> FoodItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Restaurant>()
                .HasMany(r => r.FoodItems)
                .WithOne(f => f.Restaurant)
                .HasForeignKey(f => f.RestaurantId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed sample Bangladeshi data
            modelBuilder.Entity<Restaurant>().HasData(
                new Restaurant { Id = 1, Name = "Dhaka Dhaba", Address = "Gulshan, Dhaka", CreatedAt = new DateTime(2025, 1, 1) },
                new Restaurant { Id = 2, Name = "Meena'r Ranna Ghor", Address = "Chattogram", CreatedAt = new DateTime(2025, 2, 1) }
            );

            modelBuilder.Entity<FoodItem>().HasData(
                new FoodItem { Id = 1, Name = "Kacchi Biriyani", Price = 350.00M, RestaurantId = 1 },
                new FoodItem { Id = 2, Name = "Hilsa Bhaja", Price = 420.00M, RestaurantId = 1 },
                new FoodItem { Id = 3, Name = "Fuchka", Price = 40.00M, RestaurantId = 2 }
            );
        }
    }
}
