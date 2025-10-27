using MongoDB.Bson;
using RestaurantReservations.Models;

namespace RestaurantReservations.Services
{
    public interface IReservationService
    {
        IEnumerable<Reservation> GetAllReservations();
        Reservation? GetReservationById(ObjectId id);
        void AddReservation(Reservation newReservation);
        void UpdateReservation(Reservation updatedReservation);
        void RemoveReservation(Reservation reservationToDelete);
    }
}