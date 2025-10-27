using Microsoft.EntityFrameworkCore;
using RestaurantReservations.Models;

namespace RestaurantReservations.Services
{
    public class RestaurantReservationsDbContext : DbContext
    {
        // Constructor
        /// Initializes a new instance of the RestaurantReservationsDbContext class with the specified options.
        public RestaurantReservationsDbContext(DbContextOptions<RestaurantReservationsDbContext> options)
            : base(options)
        {
        }

        // DbSets for the collections in the database 
        public DbSet<Restaurant> Restaurants { get; set; }
        public DbSet<Reservation> Reservations { get; set; }

        // OnModelCreating method
        /// Configures the model that was discovered by convention from the entity types
        /// exposed in DbSet properties on your derived context.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure the Restaurant and Reservation entities
            modelBuilder.Entity<Restaurant>();
            modelBuilder.Entity<Reservation>();
        }
    }
}