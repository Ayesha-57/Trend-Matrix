using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyfirstWebApp.Models;
using MyfirstWebApp.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MyfirstWebApp.Controllers
{
    [Route("Cart")]
    public class CartController : Controller
    {
        private const string CartSessionKey = "ECommerceCartIndex";

        // 🌟 UPDATED MATRIX: Added Stock values directly into your existing catalog list configuration
        // 🌟 PERFECTLY SYNCHRONIZED REPOSITORY MATRIX (Matches HomeController exactly now!)
        private static readonly List<Product> _catalog = new List<Product>
        {
            new Product { Id = 1, Name = "Classic Navy Tailored Blazer", Category = "Apparel", Price = 185.00m, Description = "Structured procedural cut jacket with premium internal satin lining parameters.", ImageUrl = "https://images.unsplash.com/photo-1594938298603-c8148c4dae35?auto=format&fit=crop&w=500&q=80", Stock = 15 },
            new Product { Id = 2, Name = "Alabaster Knit Merino Sweater", Category = "Apparel", Price = 120.00m, Description = "High-density natural fiber insulation matrix engineered for thermal stability.", ImageUrl = "https://images.unsplash.com/photo-1620799140408-edc6dcb6d633?auto=format&fit=crop&w=500&q=80", Stock = 20 },
            new Product { Id = 3, Name = "Rich Espresso Leather Satchel", Category = "Accessories", Price = 245.00m, Description = "Hand-burnished hide material shell with multi-compartment file storage handles.", ImageUrl = "https://images.unsplash.com/photo-1548036328-c9fa89d128fa?auto=format&fit=crop&w=500&q=80", Stock = 8 },
            new Product { Id = 4, Name = "Minimalist Chronograph Navy Dial", Category = "Accessories", Price = 310.00m, Description = "Precision quartz movement module enclosed in low-distortion sapphire casing structural glass.", ImageUrl = "https://images.unsplash.com/photo-1524592094714-0f0654e20314?auto=format&fit=crop&w=500&q=80", Stock = 12 },
            new Product { Id = 5, Name = "Premium Beige Trench Overcoat", Category = "Apparel", Price = 290.00m, Description = "Waterproof weave configuration incorporating adjustable belt parameters.", ImageUrl = "https://images.unsplash.com/photo-1591047139829-d91aecb6caea?auto=format&fit=crop&w=500&q=80", Stock = 5 },
            new Product { Id = 6, Name = "Charcoal Suede Chelsea Boots", Category = "Footwear", Price = 175.00m, Description = "Reinforced structural foundation with elastic ankle insert interface channels.", ImageUrl = "https://images.unsplash.com/photo-1638247025967-b4e38f787b76?auto=format&fit=crop&w=500&q=80", Stock = 10 },
            
            // 💎 JEWELRY METRIC ALIGNMENT FIXED
            new Product { Id = 7, Name = "Solid 18K Gold Cuban Chain", Category = "Jewelry", Price = 580.00m, Description = "Ultra-polished solid link design crafted for premium weight and timeless aesthetic presence.", ImageUrl = "https://images.unsplash.com/photo-1599643478518-a784e5dc4c8f?auto=format&fit=crop&w=500&q=80", Stock = 4 },
            new Product { Id = 8, Name = "Minimalist Diamond Band Ring", Category = "Jewelry", Price = 420.00m, Description = "Sleek platinum framework set with micro-pave ethical diamonds along the curvature axis.", ImageUrl = "https://images.unsplash.com/photo-1605100804763-247f67b3557e?auto=format&fit=crop&w=500&q=80", Stock = 6 },
            new Product { Id = 9, Name = "Sterling Silver Bangle Bracelet", Category = "Jewelry", Price = 195.00m, Description = "Handcrafted brushed silver hardware element featuring an open-cuff minimalist structural profile.", ImageUrl = "https://images.unsplash.com/photo-1611591437281-460bfbe1220a?auto=format&fit=crop&w=500&q=80", Stock = 0 },
            new Product { Id = 10, Name = "Natural Baroque Pearl Pendant", Category = "Jewelry", Price = 260.00m, Description = "Irregular organic freshwater pearl linked to a delicate whisper-weight gold rope chain matrix.", ImageUrl = "https://images.unsplash.com/photo-1535632066927-ab7c9ab60908?auto=format&fit=crop&w=500&q=80", Stock = 9 }
        };

        // 🧾 TRANSACTION HISTORY LEDGER: Global persistent tracker for processed order tickets
        public static List<OrderReceipt> OrderHistoryLedger = new List<OrderReceipt>();

        [HttpGet("")]
        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();
            return View(cart);
        }

        [HttpPost("Add")]
        [ValidateAntiForgeryToken]
        public IActionResult Add(int productId)
        {
            var product = _catalog.FirstOrDefault(p => p.Id == productId);
            if (product == null)
            {
                TempData["Notification"] = "Target product node not found within execution catalog.";
                return RedirectToAction("Index", "Home");
            }

            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();
            var existingItem = cart.FirstOrDefault(item => item.ProductId == productId);

            int currentRequestedQty = (existingItem?.Quantity ?? 0) + 1;

            // 🛑 CRITICAL CHECK: Block addition if request exceeds available stock boundary parameters
            if (currentRequestedQty > product.Stock)
            {
                TempData["Notification"] = $"TRANSACTION_ABORTED // Requested quantity exceeds available stock levels ({product.Stock} remain).";
                return RedirectToAction("Index", "Home");
            }

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Price = product.Price,
                    Quantity = 1,
                    ImageUrl = product.ImageUrl
                });
            }

            HttpContext.Session.SetObjectAsJson(CartSessionKey, cart);
            TempData["Notification"] = $"SUCCESS // {product.Name} allocated to system cart cache matrix.";
            return RedirectToAction("Index");
        }

        [HttpPost("Update")]
        [ValidateAntiForgeryToken]
        public IActionResult Update(int productId, int quantity)
        {
            var product = _catalog.FirstOrDefault(p => p.Id == productId);
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();
            var targetItem = cart.FirstOrDefault(item => item.ProductId == productId);

            if (targetItem != null && product != null)
            {
                // 🛑 CHECK BOUNDARY: Validate quantity amendment capacity metrics
                if (quantity > product.Stock)
                {
                    TempData["Notification"] = $"ABORTED // Cannot adjust allocation state. Max warehouse tier limits allow up to {product.Stock} units.";
                    return RedirectToAction("Index");
                }

                if (quantity <= 0) cart.Remove(targetItem);
                else targetItem.Quantity = quantity;

                HttpContext.Session.SetObjectAsJson(CartSessionKey, cart);
            }
            return RedirectToAction("Index");
        }

        [HttpPost("Remove")]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int productId)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();
            var targetItem = cart.FirstOrDefault(item => item.ProductId == productId);
            if (targetItem != null)
            {
                cart.Remove(targetItem);
                HttpContext.Session.SetObjectAsJson(CartSessionKey, cart);
                TempData["Notification"] = "ALERT // Item instance cleared from allocation state.";
            }
            return RedirectToAction("Index");
        }

        [HttpGet("Checkout")]
        public IActionResult Checkout()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();
            if (!cart.Any())
            {
                TempData["Notification"] = "TRANSACTION_DENIED // Cannot initialize checkout matrix on an empty manifest allocation loop.";
                return RedirectToAction("Index");
            }
            return View(cart);
        }

        // 🌟 UPDATED PROCESSORDER: Integrates Coupon verification markdown processing and Stock Reduction rules
        [HttpPost("ProcessOrder")]
        [ValidateAntiForgeryToken]
        public IActionResult ProcessOrder(string cardholderName, string trackingAddress, string appliedPromoCode)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();
            if (!cart.Any()) return RedirectToAction("Index", "Home");

            decimal netSettlementTotal = cart.Sum(i => i.LineTotal);

            // 🎫 PROMO COUPON RECOGNITION ENGINE
            if (!string.IsNullOrEmpty(appliedPromoCode) && appliedPromoCode.Trim().ToUpper() == "TREND20")
            {
                netSettlementTotal = netSettlementTotal * 0.80m; // Knock off 20% from total financial obligation
            }

            // 📉 DECREMENT WAREHOUSE PARAMETERS & COMPILE LOG HISTORY SUMMARY
            List<string> historySummary = new List<string>();
            foreach (var item in cart)
            {
                var targetInventoryNode = _catalog.FirstOrDefault(p => p.Id == item.ProductId);
                if (targetInventoryNode != null)
                {
                    targetInventoryNode.Stock -= item.Quantity; // Subtract processed quantities from execution storage units
                }
                historySummary.Add($"{item.ProductName} (QTY: {item.Quantity})");
            }

            // Create outbound verification structural receipt block
            var receiptNode = new OrderReceipt
            {
                OrderId = "TRM-" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper(),
                Timestamp = DateTime.Now,
                CustomerName = cardholderName,
                ShippingAddress = trackingAddress,
                TotalPaid = netSettlementTotal,
                ItemsSummary = historySummary
            };

            // Secure log sequence injection index position 0
            OrderHistoryLedger.Insert(0, receiptNode);

            // Flush temporary runtime states completely
            HttpContext.Session.Remove(CartSessionKey);

            TempData["Notification"] = $"SUCCESS // Transaction cleared for {cardholderName}. Outbound order ticket record node generated: {receiptNode.OrderId}.";
            return RedirectToAction("Index", "Home");
        }
    }
}