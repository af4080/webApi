using hmWevAPI.Models;

namespace hmWevAPI.Repositories
{
    public interface IBasketRepository
    {
        bool CreateOrder(Basket basket);
        List<Basket> GetMyBasket(int IdUser);
        List<Basket> GetOrders();
        Basket? GetProudctById(int id);
    }
}