using Microsoft.AspNetCore.Mvc;
using Carl.DTOs;
using Carl.Repositories;
using System.Linq;

namespace Carl.Controllers
{
    public class ShopController : Controller
    {
        // US-01: Product Catalog Browsing
        public IActionResult Index()
        {
            var products = ProductRepository.GetAll();
            return View(products);
        }

        // US-02: Add Product to Cart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddToCart(AddToCartDTO dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Invalid quantity submitted.";
                return RedirectToAction(nameof(Index));
            }

            var product = ProductRepository.GetById(dto.ProductId);
            if (product == null)
            {
                return NotFound();
            }

            var cart = CartRepository.GetCart();
            var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == dto.ProductId);
            int currentInCart = existingItem?.Quantity ?? 0;

            if (dto.Quantity + currentInCart > product.StockQuantity)
            {
                TempData["ErrorMessage"] = $"Cannot add {dto.Quantity} unit(s). Exceeds stock (Available: {product.StockQuantity - currentInCart}).";
                return RedirectToAction(nameof(Index));
            }

            CartRepository.AddOrUpdateItem(product, dto.Quantity);
            TempData["SuccessMessage"] = $"Added {product.Name} to cart.";
            return RedirectToAction(nameof(Index));
        }

        // US-03: View Cart
        public IActionResult Cart()
        {
            var cart = CartRepository.GetCart();
            return View(cart);
        }

        // US-03: Update Quantity in Cart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateCart(UpdateCartDTO dto)
        {
            var product = ProductRepository.GetById(dto.ProductId);
            if (product == null)
            {
                return NotFound();
            }

            if (dto.Quantity > product.StockQuantity)
            {
                TempData["ErrorMessage"] = $"Requested quantity exceeds available stock ({product.StockQuantity}).";
                return RedirectToAction(nameof(Cart));
            }

            CartRepository.UpdateQuantity(dto.ProductId, dto.Quantity);
            TempData["SuccessMessage"] = "Cart updated successfully.";
            return RedirectToAction(nameof(Cart));
        }

        // US-04: Remove Item from Cart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveFromCart(int productId)
        {
            CartRepository.RemoveItem(productId);
            TempData["SuccessMessage"] = "Item removed from cart.";
            return RedirectToAction(nameof(Cart));
        }
    }
}