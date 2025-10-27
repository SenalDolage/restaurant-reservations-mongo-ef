using MongoDB.Bson;
using MongoDB.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace RestaurantReservations.Models
{
    [Collection("restaurants")]
    public class Restaurant
    {
        [Key]
        public ObjectId Id { get; set; }

        [Required(ErrorMessage = "Restaurant name is required.")]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Restaurant cuisine is required.")]
        [MaxLength(200)]
        public string Cuisine { get; set; }

        [Required(ErrorMessage = "Restaurant borough is required.")]
        
        public string Borough { get; set; }
    }
}