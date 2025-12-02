using hmWevAPI.Models;

namespace hmWevAPI.Services
{
    public interface IBasketService
    {
        bool CreateOrder(Basket basket);
        List<Basket> GetMyBasket(int IdUser);
        List<Basket> GetOrders();
        Basket? GetProudctById(int id);
    }
}