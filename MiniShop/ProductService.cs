

using MiniShop.Interfaces;
using MiniShop.Models;

namespace MiniShop.Services
{
    public class ProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public void AddProduct(string name, decimal price, int stock, string category)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name cannot be empty.");
            if (price <= 0)
                throw new ArgumentException("Price must be greater than zero.");
            if (stock < 0)
                throw new ArgumentException("Stock cannot be negative.");

            var product = new Product(0, name, price, stock, category);
            _repository.Add(product);
            Console.WriteLine($"  Product '{name}' added successfully.");
        }

        public void RemoveProduct(int id)
        {
            var product = _repository.GetById(id);
            if (product == null)
            {
                Console.WriteLine($"  ERROR: Product #{id} not found.");
                return;
            }
            _repository.Remove(id);
            Console.WriteLine($"  Product '{product.Name}' removed.");
        }

        public void DisplayAllProducts()
        {
            var products = _repository.GetAll();
            if (!products.Any())
            {
                Console.WriteLine("  No products in inventory.");
                return;
            }

            Console.WriteLine("\n  --- INVENTORY ---");
            foreach (var product in products)
                Console.WriteLine("  " + product);
            Console.WriteLine($"  Total: {products.Count} product(s)\n");
        }

        public void DisplayByCategory(string category)
        {
            var products = _repository.GetByCategory(category);
            Console.WriteLine($"\n  --- Category: {category.ToUpper()} ---");
            if (!products.Any())
                Console.WriteLine("  No products in this category.");
            else
                foreach (var p in products)
                    Console.WriteLine("  " + p);
        }

        public List<Product> GetAllProducts() => _repository.GetAll();

        public Product? GetProduct(int id) => _repository.GetById(id);
    }
}
