using RestaurantReservations.Models;

namespace RestaurantReservations.ViewModels
{
    public class ReservationListViewModel
    {
        public IEnumerable<Reservation>? Reservations { get; set; }
    }
}