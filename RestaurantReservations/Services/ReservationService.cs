using MongoDB.Bson;
using Microsoft.EntityFrameworkCore;
using RestaurantReservations.Models;

namespace RestaurantReservations.Services
{
    public class ReservationService : IReservationService
    {
        private readonly RestaurantReservationsDbContext _restaurantDbContext;

        public ReservationService(RestaurantReservationsDbContext restaurantDbContext)
        {
            _restaurantDbContext = restaurantDbContext;
        }

        // Add a new reservation to the database
        void IReservationService.AddReservation(Reservation newReservation)
        {
            var bookedRestaurant = _restaurantDbContext.Restaurants.FirstOrDefault(c => c.Id == newReservation.RestaurantId);
            if (bookedRestaurant == null)
            {
                throw new ArgumentException("Restaurant not found for the reservation.");
            }

            newReservation.RestaurantName = bookedRestaurant.Name;
            _restaurantDbContext.Reservations.Add(newReservation);
            _restaurantDbContext.SaveChanges();
        }

        // Get 20 reservations from the database
        IEnumerable<Reservation> IReservationService.GetAllReservations()
        {
            return _restaurantDbContext.Reservations.OrderByDescending(r => r.Date).Take(20).AsEnumerable<Reservation>();
        }

        // Get a reservation by its ID
        Reservation? IReservationService.GetReservationById(ObjectId id)
        {
            return _restaurantDbContext.Reservations
                .FirstOrDefault(r => r.Id == id);
        }

        // Remove a reservation from the database
        void IReservationService.RemoveReservation(Reservation reservationToDelete)
        {
            var existingReservation = _restaurantDbContext.Reservations.Find(reservationToDelete.Id);
            if (existingReservation == null)
            {
                throw new ArgumentException("Reservation not found.");
            }

            _restaurantDbContext.Reservations.Remove(existingReservation);
            _restaurantDbContext.SaveChanges();
        }

        // Update an existing reservation date in the database
        void IReservationService.UpdateReservation(Reservation updatedReservation)
        {
            var existingReservation = _restaurantDbContext.Reservations.Find(updatedReservation.Id);
            if (existingReservation == null)
            {
                throw new ArgumentException("Reservation not found.");
            }

            existingReservation.Date = updatedReservation.Date;

            _restaurantDbContext.Reservations.Update(existingReservation);
            _restaurantDbContext.SaveChanges();
        }
    }
}