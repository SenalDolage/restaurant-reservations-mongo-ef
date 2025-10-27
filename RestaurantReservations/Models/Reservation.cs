using MongoDB.Bson;
using MongoDB.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace RestaurantReservations.Models
{
    [Collection("reservations")]
    public class Reservation
    {
        [Key]
        public ObjectId Id { get; set; }

        [Required]
        public ObjectId RestaurantId { get; set; }

        public string? RestaurantName { get; set; }

        [Required(ErrorMessage = "Reservation date is required.")]
        public DateTime Date { get; set; }

    }
}