
using MiniShop.Interfaces;
using MiniShop.Repositories;
using MiniShop.Services;
using MiniShop.UI;

IProductRepository productRepository = new ProductRepository();

INotificationService notificationService = new ConsoleNotificationService();
var productService = new ProductService(productRepository);
var orderService = new OrderService(productRepository, notificationService);


var menu = new ShopMenu(productService, orderService);

menu.Run();