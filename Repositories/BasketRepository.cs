using hmWevAPI.Data;
using hmWevAPI.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using static hmWevAPI.DTO.ProudctsDto;

namespace hmWevAPI.Repositories
{
    public class BasketRepository : IBasketRepository
    {
        //BigByteContext context = ContextFactory.CreateContext();
        private readonly BigByteContext _context;
        public BasketRepository(BigByteContext context)
        {
            _context = context;
        }





        #region  crud
        //getALL
        public List<Basket> GetOrders()
        {
            var orders = _context.Basket.Include(o =>
             o.proudcts).Include(u => u.user).ToList();
            return orders;
        }
        //get 
        public List<Basket> GetMyBasket(int IdUser)
        {
            var orders = _context.Basket.Include(o =>
             o.proudcts).Include(u => u.user).Where(u => u.user.Id == IdUser).ToList();
            return orders;
        }

        //getbyid
        public Basket? GetProudctById(int id)
        {
            var order = _context.Basket.FirstOrDefault(p => p.Id == id);

            return order;


        }
        //post
        public bool CreateOrder(Basket basket)
        {
            var order = _context.Basket.Add(basket);
            if (order != null)
            {

                _context.SaveChanges();
                return true;
            }
            return false;


        }

        ////delete
        ///לא עשינו מחיקה





        #endregion

    }
}
