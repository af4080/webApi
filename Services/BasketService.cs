using hmWevAPI.Models;
using hmWevAPI.Repositories;

namespace hmWevAPI.Services
{
    public class BasketService : IBasketService
    {
        private readonly IBasketRepository _repository;
        public BasketService(IBasketRepository repository)
        {
            _repository = repository;
        }
        #region crud
        //getALL
        public List<Basket> GetOrders()
        {
            return _repository.GetOrders();
        }

        //post
        public bool CreateOrder(Basket basket)
        {
            return _repository.CreateOrder(basket);

        }
        //get 
        public List<Basket> GetMyBasket(int IdUser)
        {
            return _repository.GetMyBasket(IdUser);
        }

        //getbyid
        public Basket? GetProudctById(int id)
        {
            return _repository.GetProudctById(id);


        }
        #endregion

    }
}
