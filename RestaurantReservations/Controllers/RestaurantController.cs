using Microsoft.AspNetCore.Mvc;
using RestaurantReservations.Models;
using RestaurantReservations.Services;
using MongoDB.Bson;
using MongoDB.Driver;
using RestaurantReservations.ViewModels;

namespace RestaurantReservations.Controllers
{
    public class RestaurantController : Controller
    {
        private readonly IRestaurantService _restaurantService;

        public RestaurantController(IRestaurantService restaurantService)
        {
            _restaurantService = restaurantService;
        }

        // GET: /Restaurant/
        [HttpGet]
        public IActionResult Index()
        {
            // Fetch all restaurants and pass them to the view
            RestaurantListViewModel viewModel = new()
            {
                Restaurants = _restaurantService.GetAllRestaurants()
            };
            return View(viewModel);
        }

        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add(RestaurantAddViewModel restaurantAddViewModel)
        {
            if (ModelState.IsValid)
            {
                Restaurant newRestaurant = new()
                {
                    Name = restaurantAddViewModel.Restaurant.Name,
                    Borough = restaurantAddViewModel.Restaurant.Borough,
                    Cuisine = restaurantAddViewModel.Restaurant.Cuisine
                };

                _restaurantService.AddRestaurant(newRestaurant);
                return RedirectToAction("Index");
            }
            return View(restaurantAddViewModel);
        }

        public IActionResult Edit(ObjectId id)
        {
            var restaurant = _restaurantService.GetRestaurantById(id);
            if (restaurant == null)
            {
                return NotFound();
            }

            return View(restaurant);
        }
        [HttpPost]
        public IActionResult Edit(Restaurant restaurant)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _restaurantService.UpdateRestaurant(restaurant);
                    return RedirectToAction("Index");
                }
                else
                {
                    return BadRequest();
                }
            }
            catch (MongoException ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while updating the restaurant: " + ex.Message);
            }
            return View(restaurant);
        }


        public IActionResult Delete(ObjectId id)
        {
            if (id == null || id == ObjectId.Empty)
            {
                return NotFound();
            }

            var selectedRestaurant = _restaurantService.GetRestaurantById(id);
            return View(selectedRestaurant);
        }

        [HttpPost]
        public IActionResult Delete(Restaurant restaurant)
        {
            if (restaurant.Id == ObjectId.Empty)
            {
                ViewData["ErrorMessage"] = "Deleting the restaurant failed, invalid ID!";
                return View();
            }

            try
            {
                _restaurantService.RemoveRestaurant(restaurant);
                TempData["RestaurantDeleted"] = "Restaurant deleted successfully!";

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewData["ErrorMessage"] = $"Deleting the restaurant failed, please try again! Error: {ex.Message}";
            }

            var selectedRestaurant = _restaurantService.GetRestaurantById(restaurant.Id);
            return View(selectedRestaurant);
        }
    }
}