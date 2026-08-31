
using MiniShop.Interfaces;
using MiniShop.Models;

namespace MiniShop.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly List<Product> _products = new();
        private int _nextId = 1;

        public void Add(Product product)
        {
            product.Id = _nextId++;     
            _products.Add(product);
        }

        public void Remove(int productId)
        {
            var product = GetById(productId);
            if (product != null)
                _products.Remove(product);
        }

        public void Update(Product product)
        {
            var index = _products.FindIndex(p => p.Id == product.Id);
            if (index >= 0)
                _products[index] = product;
        }

        public Product? GetById(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }

        public List<Product> GetAll()
        {
            return _products.ToList(); 
        }

        public List<Product> GetByCategory(string category)
        {
            return _products
                .Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }
}
