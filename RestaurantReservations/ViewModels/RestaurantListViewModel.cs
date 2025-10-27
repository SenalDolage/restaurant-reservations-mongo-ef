using RestaurantReservations.Models;

namespace RestaurantReservations.ViewModels
{
    public class RestaurantListViewModel
    {
        public IEnumerable<Restaurant>? Restaurants { get; set; }

    }
}