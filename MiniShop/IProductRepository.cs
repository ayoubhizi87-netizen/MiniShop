

using MiniShop.Models;

namespace MiniShop.Interfaces
{
    public interface IProductRepository
    {
       

        void Add(Product product);
        void Remove(int productId);
        void Update(Product product);
        Product? GetById(int id);           
        List<Product> GetAll();
        List<Product> GetByCategory(string category);
    }
}
