using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineFoodDelivery
{
    internal class OrderItem
    {
        public string OrderItemID { get; set; }
        public MenuItem MenuItem { get; set; }
        public int Quantity { get; set; }
        public decimal Subtotal { get; set; }

        public OrderItem(MenuItem menuItem, int quantity)
        {
            OrderItemID = Guid.NewGuid().ToString();
            MenuItem = menuItem;
            Quantity = quantity;
            Subtotal = menuItem.Price * quantity;
        }

        public override string ToString()
        {
            return $"{Quantity}x {MenuItem.Name} = ${Subtotal:F2}";
        }
    }
}
