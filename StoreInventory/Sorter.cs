using System.Collections.Generic;
using System.Linq;
namespace StoreInventory
{
	public static class Sorter
	{
		public static List<Product> SortByName(List<Product> products)
		{
			List<Product> sortedProducts = new List<Product>(products);
			sortedProducts.Sort((a, b) => string.Compare(a.Name, b.Name));
			return sortedProducts;
		}
		public static List<Product> SortByPrice(List<Product> products)
		{
			List<Product> sortedProducts = new List<Product>(products);
			sortedProducts.Sort((a, b) => a.Price.CompareTo(b.Price));
			return sortedProducts;
		}
	}
}
