using Microsoft.AspNetCore.Mvc;
using MyfirstWebApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MyfirstWebApp.Controllers
{
    public class HomeController : Controller
    {
        // 🌟 REPOSITORY MATRIX: Initialized with explicit stock quantities and brand new luxury jewelry nodes!
        private static readonly List<Product> _storefrontProducts = new List<Product>
        {
            new Product { Id = 1, Name = "Classic Navy Tailored Blazer", Category = "Apparel", Price = 185.00m, Description = "Structured procedural cut jacket with premium internal satin lining parameters.", ImageUrl = "https://images.unsplash.com/photo-1594938298603-c8148c4dae35?auto=format&fit=crop&w=500&q=80", Stock = 15 },
            new Product { Id = 2, Name = "Alabaster Knit Merino Sweater", Category = "Apparel", Price = 120.00m, Description = "High-density natural fiber insulation matrix engineered for thermal stability.", ImageUrl = "https://images.unsplash.com/photo-1620799140408-edc6dcb6d633?auto=format&fit=crop&w=500&q=80", Stock = 20 },
            new Product { Id = 3, Name = "Rich Espresso Leather Satchel", Category = "Accessories", Price = 245.00m, Description = "Hand-burnished hide material shell with multi-compartment file storage handles.", ImageUrl = "https://images.unsplash.com/photo-1548036328-c9fa89d128fa?auto=format&fit=crop&w=500&q=80", Stock = 8 },
            new Product { Id = 4, Name = "Minimalist Chronograph Navy Dial", Category = "Accessories", Price = 310.00m, Description = "Precision quartz movement module enclosed in low-distortion sapphire casing structural glass.", ImageUrl = "https://images.unsplash.com/photo-1524592094714-0f0654e20314?auto=format&fit=crop&w=500&q=80", Stock = 12 },
            new Product { Id = 5, Name = "Premium Beige Trench Overcoat", Category = "Apparel", Price = 290.00m, Description = "Waterproof weave configuration incorporating adjustable belt parameters.", ImageUrl = "https://images.unsplash.com/photo-1591047139829-d91aecb6caea?auto=format&fit=crop&w=500&q=80", Stock = 5 },
            new Product { Id = 6, Name = "Charcoal Suede Chelsea Boots", Category = "Footwear", Price = 175.00m, Description = "Reinforced structural foundation with elastic ankle insert interface channels.", ImageUrl = "https://images.unsplash.com/photo-1638247025967-b4e38f787b76?auto=format&fit=crop&w=500&q=80", Stock = 10 },
            
            // 🌟 NEW LAYER: Premium Luxury Jewelry Items (With active warehouse stock numbers)
            new Product { Id = 7, Name = "Solid 18K Gold Cuban Chain", Category = "Jewelry", Price = 580.00m, Description = "Ultra-polished solid link design crafted for premium weight and timeless aesthetic presence.", ImageUrl = "https://images.unsplash.com/photo-1599643478518-a784e5dc4c8f?auto=format&fit=crop&w=500&q=80", Stock = 4 },
            new Product { Id = 8, Name = "Minimalist Diamond Band Ring", Category = "Jewelry", Price = 420.00m, Description = "Sleek platinum framework set with micro-pave ethical diamonds along the curvature axis.", ImageUrl = "https://images.unsplash.com/photo-1605100804763-247f67b3557e?auto=format&fit=crop&w=500&q=80", Stock = 6 },
            new Product { Id = 9, Name = "Sterling Silver Bangle Bracelet", Category = "Jewelry", Price = 195.00m, Description = "Handcrafted brushed silver hardware element featuring an open-cuff minimalist structural profile.", ImageUrl = "https://images.unsplash.com/photo-1611591437281-460bfbe1220a?auto=format&fit=crop&w=500&q=80", Stock = 0 }, // Let's set one to 0 on purpose to test your button hiding rules!
            new Product { Id = 10, Name = "Natural Baroque Pearl Pendant", Category = "Jewelry", Price = 260.00m, Description = "Irregular organic freshwater pearl linked to a delicate whisper-weight gold rope chain matrix.", ImageUrl = "https://images.unsplash.com/photo-1535632066927-ab7c9ab60908?auto=format&fit=crop&w=500&q=80", Stock = 9 }
        };

        public IActionResult Index(string searchString)
        {
            var products = _storefrontProducts;

            if (!string.IsNullOrEmpty(searchString))
            {
                string searchLower = searchString.ToLower().Trim();
                products = products.Where(p => p.Name.ToLower().Contains(searchLower)
                                            || p.Category.ToLower().Contains(searchLower)).ToList();

                ViewData["CurrentFilter"] = searchString;
            }

            ViewBag.OrderHistory = MyfirstWebApp.Controllers.CartController.OrderHistoryLedger;
            return View(products);
        }
    }
}