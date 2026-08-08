using System.Collections.Generic;
using System.Linq;
using Carl.Models;

namespace Carl.Repositories
{
    public static class ProductRepository
    {
        private static readonly List<Product> _products = new List<Product>
        {
            new Product { Id = 1, Name = "Super Mario World (SNES)", Price = 49.99m, StockQuantity = 10 },
            new Product { Id = 2, Name = "The Legend of Zelda (NES)", Price = 59.99m, StockQuantity = 5 },
            new Product { Id = 3, Name = "Sonic the Hedgehog (Genesis)", Price = 29.99m, StockQuantity = 8 },
            new Product { Id = 4, Name = "Pokemon Red (Game Boy)", Price = 89.99m, StockQuantity = 3 },
            new Product { Id = 5, Name = "Castlevania: Symphony of the Night (PS1)", Price = 120.00m, StockQuantity = 2 },
            new Product { Id = 6, Name = "Chrono Trigger (SNES)", Price = 199.99m, StockQuantity = 1 },
            new Product { Id = 7, Name = "Halo: Combat Evolved (Xbox)", Price = 19.99m, StockQuantity = 0 },
            new Product { Id = 8, Name = "Metroid Prime (GameCube)", Price = 39.99m, StockQuantity = 4 }
        };

        public static List<Product> GetAll() => _products;

        public static Product? GetById(int id) => _products.FirstOrDefault(p => p.Id == id);

        public static void DeductStock(int productId, int quantity)
        {
            var product = GetById(productId);
            if (product != null && product.StockQuantity >= quantity)
            {
                product.StockQuantity -= quantity;
            }
        }
    }
}