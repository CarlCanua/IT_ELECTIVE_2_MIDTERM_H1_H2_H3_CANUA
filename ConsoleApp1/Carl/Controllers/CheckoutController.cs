using Microsoft.AspNetCore.Mvc;
using Carl.DTOs;
using Carl.Models;
using Carl.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Carl.Controllers
{
    public class CheckoutController : Controller
    {
        public IActionResult Index()
        {
            var cart = CartRepository.GetCart();
            if (!cart.Items.Any())
            {
                TempData["ErrorMessage"] = "Your cart is empty.";
                return RedirectToAction("Index", "Shop");
            }

            return View(new CheckoutFormDTO());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ProcessCheckout(CheckoutFormDTO dto)
        {
            var cart = CartRepository.GetCart();
            if (!cart.Items.Any())
            {
                ModelState.AddModelError("", "Cannot process checkout: Cart is empty.");
            }

            foreach (var item in cart.Items)
            {
                var product = ProductRepository.GetById(item.ProductId);
                if (product == null || item.Quantity > product.StockQuantity)
                {
                    ModelState.AddModelError("", $"Stock insufficient for item: {item.ProductName}.");
                }
            }

            if (!ModelState.IsValid)
            {
                return View("Index", dto);
            }

            var transaction = new Transaction
            {
                CustomerName = dto.CustomerName,
                CustomerEmail = dto.CustomerEmail,
                TotalAmount = cart.GrandTotal,
                PurchasedItems = new List<CartItem>(cart.Items)
            };

            foreach (var item in cart.Items)
            {
                ProductRepository.DeductStock(item.ProductId, item.Quantity);
            }

            TransactionRepository.Add(transaction);
            CartRepository.Clear();

            return RedirectToAction(nameof(Confirmation), new { id = transaction.TransactionId });
        }

        public IActionResult Confirmation(Guid id)
        {
            var transaction = TransactionRepository.GetById(id);
            if (transaction == null)
            {
                return NotFound();
            }
            return View(transaction);
        }

        public IActionResult History()
        {
            var transactions = TransactionRepository.GetAll();
            return View(transactions);
        }

        public IActionResult Details(Guid id)
        {
            var transaction = TransactionRepository.GetById(id);
            if (transaction == null)
            {
                return NotFound();
            }
            return View(transaction);
        }
    }
}