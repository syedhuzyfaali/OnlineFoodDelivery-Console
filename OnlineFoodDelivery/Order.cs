using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineFoodDelivery
{
    internal class Order
    {
        public string OrderID { get; set; }
        public Customer Customer { get; set; }
        public Restaurant Restaurant { get; set; }
        public List<OrderItem> Items { get; set; }
        public OrderStatus Status { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? DeliveredAt { get; set; }

        public Order(Customer customer, Restaurant restaurant)
        {
            OrderID = Guid.NewGuid().ToString();
            Customer = customer;
            Restaurant = restaurant;
            Items = new List<OrderItem>();
            Status = OrderStatus.Placed;
            TotalAmount = 0;
            CreatedAt = DateTime.Now;
        }

        public void AddItem(MenuItem menuItem, int quantity)
        {
            if (!menuItem.IsAvailable)
            {
                Console.WriteLine($"[ERROR] MenuItem '{menuItem.Name}' is not available");
                return;
            }

            var existingItem = Items.FirstOrDefault(i => i.MenuItem.MenuItemID == menuItem.MenuItemID);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
                existingItem.Subtotal = existingItem.MenuItem.Price * existingItem.Quantity;
            }
            else
            {
                Items.Add(new OrderItem(menuItem, quantity));
            }

            CalculateTotal();
            Console.WriteLine($"[ORDER] Added {quantity}x '{menuItem.Name}' to order {OrderID}");
        }

        public void RemoveItem(string menuItemID)
        {
            var item = Items.FirstOrDefault(i => i.MenuItem.MenuItemID == menuItemID);
            if (item != null)
            {
                Items.Remove(item);
                CalculateTotal();
                Console.WriteLine($"[ORDER] Removed '{item.MenuItem.Name}' from order");
            }
        }

        public void CalculateTotal()
        {
            TotalAmount = Items.Sum(i => i.Subtotal);
        }

        public void PlaceOrder()
        {
            if (Items.Count == 0)
            {
                Console.WriteLine("[ERROR] Cannot place order with no items");
                return;
            }

            Status = OrderStatus.Confirmed;
            Console.WriteLine($"[ORDER PLACED] Order {OrderID} confirmed. Total: ${TotalAmount:F2}");
        }

        public void ProcessPayment(decimal amount)
        {
            if (Status != OrderStatus.Confirmed)
            {
                Console.WriteLine("[PAYMENT ERROR] Order must be confirmed before payment");
                return;
            }

            if (Math.Abs(amount - TotalAmount) < 0.01m)
            {
                Status = OrderStatus.Preparing;
                Console.WriteLine($"[PAYMENT SUCCESS] Order {OrderID} payment processed. Amount: ${amount:F2}");
            }
            else
            {
                Console.WriteLine($"[PAYMENT ERROR] Amount mismatch. Expected: ${TotalAmount:F2}, Received: ${amount:F2}");
            }
        }

        public void UpdateStatus(OrderStatus newStatus)
        {
            Status = newStatus;

            if (newStatus == OrderStatus.Delivered)
            {
                DeliveredAt = DateTime.Now;
                Customer.OrderHistory.Add(this);
            }

            Console.WriteLine($"[ORDER UPDATE] Order {OrderID} status changed to {newStatus}");
        }

        public void DisplayOrderDetails()
        {
            Console.WriteLine($"\n========== ORDER DETAILS ==========");
            Console.WriteLine($"Order ID: {OrderID}");
            Console.WriteLine($"Customer: {Customer.Email}");
            Console.WriteLine($"Restaurant: {Restaurant.Name}");
            Console.WriteLine($"Status: {Status}");
            Console.WriteLine($"Created: {CreatedAt:g}");
            Console.WriteLine($"\n--- Items ---");

            foreach (var item in Items)
            {
                Console.WriteLine($"  {item}");
            }

            Console.WriteLine($"\nTotal: ${TotalAmount:F2}");

            if (DeliveredAt.HasValue)
            {
                Console.WriteLine($"Delivered: {DeliveredAt:g}");
            }
            Console.WriteLine($"===================================\n");
        }

        public void TrackOrder()
        {
            Console.WriteLine($"\n========== ORDER TRACKING ==========");
            Console.WriteLine($"Order ID: {OrderID}");
            Console.WriteLine($"Current Status: {Status}");

            var statusProgression = new List<OrderStatus>
        {
            OrderStatus.Placed, OrderStatus.Confirmed, OrderStatus.Preparing,
            OrderStatus.Ready, OrderStatus.Dispatched, OrderStatus.InTransit, OrderStatus.Delivered
        };

            var currentIndex = statusProgression.IndexOf(Status);

            Console.WriteLine("\nStatus Progress:");
            for (int i = 0; i < statusProgression.Count; i++)
            {
                var symbol = i <= currentIndex ? "✓" : "○";
                Console.WriteLine($"  {symbol} {statusProgression[i]}");
            }

            if (Status == OrderStatus.InTransit)
            {
                Console.WriteLine($"\nEstimated Delivery Time: {DateTime.Now.AddMinutes(15):g}");
                Console.WriteLine($"Delivery Location: {Customer.Address}");
            }
            else if (Status == OrderStatus.Delivered)
            {
                Console.WriteLine($"\nDelivered at: {DeliveredAt:g}");
            }

            Console.WriteLine($"===================================\n");
        }
    }
}
