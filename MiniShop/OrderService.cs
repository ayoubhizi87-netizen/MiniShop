

using MiniShop.Interfaces;
using MiniShop.Models;

namespace MiniShop.Services
{
    public class OrderService : IOrderService
    {
        private readonly IProductRepository _productRepository;
        private readonly INotificationService _notificationService;
        private readonly List<Order> _orders = new();
        private int _nextOrderId = 1;

        private const int LowStockThreshold = 3;

        public OrderService(IProductRepository productRepository, INotificationService notificationService)
        {
            _productRepository = productRepository;
            _notificationService = notificationService;
        }

        public Order CreateOrder(string customerName)
        {
            return new Order(_nextOrderId++, customerName);
        }

        public bool AddProductToOrder(Order order, int productId, int quantity)
        {
            var product = _productRepository.GetById(productId);

            if (product == null)
            {
                Console.WriteLine($"  ERROR: Product with ID {productId} not found.");
                return false;
            }

            if (product.Stock < quantity)
            {
                Console.WriteLine($"  ERROR: Not enough stock for '{product.Name}'. Available: {product.Stock}");
                return false;
            }

            product.Stock -= quantity;
            _productRepository.Update(product);

            order.AddItem(new OrderItem(product, quantity));

            if (product.Stock <= LowStockThreshold)
                _notificationService.SendLowStockAlert(product);

            return true;
        }

        public void FinalizeOrder(Order order)
        {
            if (!order.Items.Any())
            {
                Console.WriteLine("  ERROR: Cannot finalize an empty order.");
                return;
            }

            _orders.Add(order);
            _notificationService.SendOrderConfirmation(order);
        }

        public List<Order> GetAllOrders()
        {
            return _orders.ToList();
        }
    }
}
