using System;
using System.Collections.Generic;
using System.Linq;

namespace AIReviewDemo.Services
{
    public class OrderService
    {
        public decimal CalculateTotal(Order order)
        {
            return order.Items.Sum(i => i.Price * i.Quantity);
        }

        public bool HasValidOrder(Order order)
        {
            return order.Items.Count > 0;
        }
    }

    public class Order
    {
        public List<OrderItem> Items { get; set; }
    }

    public class OrderItem
    {
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}