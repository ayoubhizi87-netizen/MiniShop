
using MiniShop.Services;
using MiniShop.Models;

namespace MiniShop.UI
{
    public class ShopMenu
    {
        private readonly ProductService _productService;
        private readonly OrderService _orderService;

        public ShopMenu(ProductService productService, OrderService orderService)
        {
            _productService = productService;
            _orderService = orderService;
        }

        public void Run()
        {
            Console.WriteLine("==============================");
            Console.WriteLine("   Welcome to MiniShop C#   ");
            Console.WriteLine("==============================\n");

            bool running = true;
            while (running)
            {
                ShowMainMenu();
                var choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1": ShowAllProducts(); break;
                    case "2": AddProductMenu(); break;
                    case "3": RemoveProductMenu(); break;
                    case "4": FilterByCategoryMenu(); break;
                    case "5": CreateOrderMenu(); break;
                    case "6": ShowAllOrders(); break;
                    case "0":
                        Console.WriteLine("\nGoodbye! See you next time.\n");
                        running = false;
                        break;
                    default:
                        Console.WriteLine("  Invalid option. Please try again.");
                        break;
                }
            }
        }

        private void ShowMainMenu()
        {
            Console.WriteLine("\n--- MAIN MENU ---");
            Console.WriteLine("1. View all products");
            Console.WriteLine("2. Add a product");
            Console.WriteLine("3. Remove a product");
            Console.WriteLine("4. Filter by category");
            Console.WriteLine("5. Create an order");
            Console.WriteLine("6. View all orders");
            Console.WriteLine("0. Exit");
            Console.Write("\nYour choice: ");
        }

        private void ShowAllProducts()
        {
            _productService.DisplayAllProducts();
        }

        private void AddProductMenu()
        {
            Console.WriteLine("\n--- ADD PRODUCT ---");

            Console.Write("Name: ");
            var name = Console.ReadLine() ?? "";

            Console.Write("Price (e.g. 9.99): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal price))
            {
                Console.WriteLine("  Invalid price.");
                return;
            }

            Console.Write("Stock quantity: ");
            if (!int.TryParse(Console.ReadLine(), out int stock))
            {
                Console.WriteLine("  Invalid stock.");
                return;
            }

            Console.Write("Category (e.g. Electronics, Food, Clothing): ");
            var category = Console.ReadLine() ?? "General";

            try
            {
                _productService.AddProduct(name, price, stock, category);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"  ERROR: {ex.Message}");
            }
        }

        private void RemoveProductMenu()
        {
            Console.WriteLine("\n--- REMOVE PRODUCT ---");
            _productService.DisplayAllProducts();

            Console.Write("Enter product ID to remove: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("  Invalid ID.");
                return;
            }
            _productService.RemoveProduct(id);
        }

        private void FilterByCategoryMenu()
        {
            Console.Write("\nEnter category to filter: ");
            var category = Console.ReadLine() ?? "";
            _productService.DisplayByCategory(category);
        }


        private void CreateOrderMenu()
        {
            Console.WriteLine("\n--- CREATE ORDER ---");

            Console.Write("Customer name: ");
            var name = Console.ReadLine() ?? "Guest";

            var order = _orderService.CreateOrder(name);

            bool addingItems = true;
            while (addingItems)
            {
                _productService.DisplayAllProducts();
                Console.Write("Enter product ID to add (or 0 to finish): ");

                if (!int.TryParse(Console.ReadLine(), out int productId) || productId == 0)
                {
                    addingItems = false;
                    continue;
                }

                Console.Write("Quantity: ");
                if (!int.TryParse(Console.ReadLine(), out int qty) || qty <= 0)
                {
                    Console.WriteLine("  Invalid quantity.");
                    continue;
                }

                _orderService.AddProductToOrder(order, productId, qty);
            }

            _orderService.FinalizeOrder(order);

            Console.WriteLine("\n" + order);
        }

        private void ShowAllOrders()
        {
            var orders = _orderService.GetAllOrders();
            Console.WriteLine("\n--- ALL ORDERS ---");
            if (!orders.Any())
            {
                Console.WriteLine("  No orders yet.");
                return;
            }
            foreach (var order in orders)
            {
                Console.WriteLine(order);
                Console.WriteLine("  --------------------");
            }
        }
    }
}
