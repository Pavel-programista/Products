using System.Collections.Generic;
namespace StoreInventory
{
    public class Inventory
    {
        private List<Product> products = new List<Product>();
        public int Count
        {
            get { return products.Count; }
        }
        public List<Product> GetAll()
        {
            return products;
        }
        public Product? Find(string name)
        {
            return products.Find(p => p.Name == name);
        }
        public void Add(Product product)
        {
            Product? existing = Find(product.Name);
            if (existing != null)
            {
                existing.Quantity += product.Quantity;
            }
            else
            {
                products.Add(product);
            }
        }
        public bool Remove(string name)
        {
            Product? product = Find(name);
            if (product != null)
            {
                products.Remove(product);
                return true;
            }
            return false;
        }
    }
}
