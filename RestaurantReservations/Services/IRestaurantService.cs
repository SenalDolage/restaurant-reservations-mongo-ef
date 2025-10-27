using MongoDB.Bson;
using MongoDB.Driver;
using RestaurantReservations.Models;

namespace RestaurantReservations.Services
{
    public interface IRestaurantService
    {
        IEnumerable<Restaurant> GetAllRestaurants();
        Restaurant? GetRestaurantById(ObjectId id);
        void AddRestaurant(Restaurant newRestaurant);
        void UpdateRestaurant(Restaurant updatedRestaurant);
        void RemoveRestaurant(Restaurant restaurantToDelete);
    }
}