using hmWevAPI.Models;
using hmWevAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace hmWevAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BasketController: ControllerBase

    {
        private readonly IBasketService _basketService;

        public BasketController(IBasketService basketService)
        {
            _basketService = basketService;
        }
        //get
        [HttpGet]
        public IActionResult GetOrders()
        {
            return Ok(_basketService.GetOrders());
        }
        //getById
        [HttpGet]
        [Route("{id}")]
        public IActionResult GetProudctById([FromRoute] int id)
        {
            return Ok(_basketService.GetProudctById(id));
        }
        [HttpGet]
        [Route("userID")]
        //GetMyBasket
        public IActionResult GetMyBasket([FromBody] int userID)
        {
            
            return Ok(_basketService.GetMyBasket(userID));
        }
        //post
        [HttpPost]
        public IActionResult CreateOrder([FromBody] Basket basket)
        {   
          
        
            return Ok(_basketService.CreateOrder(basket));
        }

    }
}
