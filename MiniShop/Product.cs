
namespace MiniShop.Models
{
    public class Product
    {


        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }   
        public int Stock { get; set; }
        public string Category { get; set; }


        public Product(int id, string name, decimal price, int stock, string category)
        {
            Id = id;
            Name = name;
            Price = price;
            Stock = stock;
            Category = category;
        }

        public override string ToString()
        {
            return $"[{Id}] {Name} | Price: {Price:C} | Stock: {Stock} | Category: {Category}";
        }
    }
}
