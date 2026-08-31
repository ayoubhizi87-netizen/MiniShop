
using MiniShop.Models;

namespace MiniShop.Interfaces
{
    public interface IOrderService
    {
        Order CreateOrder(string customerName);
        bool AddProductToOrder(Order order, int productId, int quantity);
        void FinalizeOrder(Order order);
        List<Order> GetAllOrders();
    }


    public interface INotificationService
    {
        void SendOrderConfirmation(Order order);
        void SendLowStockAlert(Product product);
    }
}
