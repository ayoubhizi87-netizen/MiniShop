

using MiniShop.Interfaces;
using MiniShop.Models;

namespace MiniShop.Services
{
    public class ConsoleNotificationService : INotificationService
    {
        public void SendOrderConfirmation(Order order)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n  [NOTIFICATION] Order #{order.Id} confirmed for {order.CustomerName}! Total: {order.Total:C}");
            Console.ResetColor();
        }

        public void SendLowStockAlert(Product product)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n  [WARNING] Low stock alert: '{product.Name}' only has {product.Stock} left!");
            Console.ResetColor();
        }
    }

}
