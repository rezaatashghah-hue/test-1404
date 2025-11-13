
using BaseProjet.Interfaces;
using BaseProjet.Models;

namespace BaseProjet.Services
{
    public class OrderService:IBaceService<Order>
    {
        List<Order> orders = new List<Order>();
            public void Add(Order order)
        {
            orders.Add(order);
        }
        public List<Order> GetAll()
        {
            return orders;
        }

    }
}
