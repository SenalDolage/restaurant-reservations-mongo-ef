using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;
using MongoDB.Bson;
using RestaurantReservations.Models;

namespace RestaurantReservations.Services
{
    public class RestaurantService : IRestaurantService
    {
        // Dependency Injection of DbContext
        private readonly RestaurantReservationsDbContext _restaurantDbContext;

        // Constructor
        /// Initializes a new instance of the RestaurantService class with the specified DbContext.
        public RestaurantService(RestaurantReservationsDbContext restaurantDbContext)
        {
            _restaurantDbContext = restaurantDbContext;
        }

        // Add a new restaurant to the database
        public void AddRestaurant(Restaurant newRestaurant)
        {
            _restaurantDbContext.Restaurants.Add(newRestaurant);
            _restaurantDbContext.SaveChanges();
        }

        // Get 20 restaurants from the database
        public IEnumerable<Restaurant> GetAllRestaurants()
        {
            return _restaurantDbContext.Restaurants.OrderByDescending(r => r.Name).Take(20).AsEnumerable<Restaurant>();

        }

        // Get a restaurant by its ID
        public Restaurant? GetRestaurantById(ObjectId id)
        {
            return _restaurantDbContext.Restaurants
                .FirstOrDefault(r => r.Id == id);
        }

        // Remove a restaurant from the database
        public void RemoveRestaurant(Restaurant restaurantToDelete)
        {
            var existingRestaurant = _restaurantDbContext.Restaurants
                .FirstOrDefault(r => r.Id == restaurantToDelete.Id);
            if (existingRestaurant != null)
            {
                _restaurantDbContext.Restaurants.Remove(existingRestaurant);
                _restaurantDbContext.SaveChanges();
            }
            else
            {
                throw new ArgumentException("Restaurant not found in the database.");
            }
        }

        // Update an existing restaurant in the database
        public void UpdateRestaurant(Restaurant updatedRestaurant)
        {
            var existingRestaurant = _restaurantDbContext.Restaurants
                            .FirstOrDefault(r => r.Id == updatedRestaurant.Id);
            if (existingRestaurant != null)
            {
                existingRestaurant.Name = updatedRestaurant.Name;
                existingRestaurant.Cuisine = updatedRestaurant.Cuisine;
                existingRestaurant.Borough = updatedRestaurant.Borough;

                _restaurantDbContext.Restaurants.Update(existingRestaurant);

                _restaurantDbContext.SaveChanges();
            }
            else
            {
                throw new ArgumentException("Restaurant not found in the database.");
            }
        }
    }


}