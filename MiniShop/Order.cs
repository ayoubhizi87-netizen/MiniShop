
namespace MiniShop.Models
{
    public class OrderItem
    {
        public Product Product { get; set; }
        public int Quantity { get; set; }

        public decimal Subtotal => Product.Price * Quantity;

        public OrderItem(Product product, int quantity)
        {
            Product = product;
            Quantity = quantity;
        }

        public override string ToString()
        {
            return $"  - {Product.Name} x{Quantity} = {Subtotal:C}";
        }
    }

    public class Order
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public DateTime CreatedAt { get; set; }

        public List<OrderItem> Items { get; set; }

        public decimal Total => Items.Sum(item => item.Subtotal);

        public Order(int id, string customerName)
        {
            Id = id;
            CustomerName = customerName;
            CreatedAt = DateTime.Now;
            Items = new List<OrderItem>();
        }

        public void AddItem(OrderItem item)
        {
            Items.Add(item);
        }

        public override string ToString()
        {
            var lines = new List<string>
            {
                $"Order #{Id} | Customer: {CustomerName} | Date: {CreatedAt:dd/MM/yyyy HH:mm}"
            };
            foreach (var item in Items)
                lines.Add(item.ToString());
            lines.Add($"  TOTAL: {Total:C}");
            return string.Join("\n", lines);
        }
    }
}
