using System;
using System.Collections.Generic;

namespace MyfirstWebApp.Models
{
    public class OrderReceipt
    {
        public string OrderId { get; set; }
        public DateTime Timestamp { get; set; }
        public string CustomerName { get; set; }
        public string ShippingAddress { get; set; }
        public decimal TotalPaid { get; set; }
        public List<string> ItemsSummary { get; set; }
    }
}