using System;
using System.Collections.Generic;
using System.Linq;

namespace StoreInventory
{
    public static class Reports
    {
        public static decimal TotalValue(List<Product> products)
        {
            decimal total = 0;

            foreach (Product product in products)
            {
                total += product.TotalPrice();
            }

            return total;
        }

        public static List<Product> LowStock(List<Product> products, int limit)
        {
            List<Product> result = new List<Product>();

            foreach (Product product in products)
            {
                if (product.Quantity < limit)
                {
                    result.Add(product);
                }
            }

            return result;
        }

        public static List<Product> ByCategory(List<Product> products, string category)
        {
            List<Product> result = new List<Product>();

            foreach (Product product in products)
            {
                if (product.Category.ToLower() == category.ToLower())
                {
                    result.Add(product);
                }
            }

            return result;
        }

        public static Product? MostExpensive(List<Product> products)
        {
            if (products.Count == 0)
            {
                return null;
            }

            Product mostExpensive = products[0];

            foreach (Product product in products)
            {
                if (product.Price > mostExpensive.Price)
                {
                    mostExpensive = product;
                }
            }

            return mostExpensive;
        }
    }
}
