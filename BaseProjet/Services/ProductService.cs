
using BaseProjet.Interfaces;
using BaseProjet.Models;

namespace BaseProjet.Services
{
    public class ProductService:IBaceService<Product>
    {
        List<Product> products = new List<Product>();
            public void Add(Product product)
        {
            products.Add(product);
        }
        public List<Product> GetAll()
        {
            return products;
        }
    }
}
