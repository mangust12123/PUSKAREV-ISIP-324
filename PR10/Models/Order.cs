using System;
using System.Collections.Generic;

namespace PR10.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Address { get; set; } = "";
        public decimal TotalPrice { get; set; }
        public DateTime OrderDate { get; set; }

        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}