using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineFoodDelivery
{
    internal class MenuItem
    {
        public string MenuItemID { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }
        public bool IsAvailable { get; set; }

        public MenuItem(string name, decimal price, string category)
        {
            MenuItemID = Guid.NewGuid().ToString();
            Name = name;
            Price = price;
            Category = category;
            IsAvailable = true;
        }

        public override string ToString()
        {
            return $"{Name} - ${Price:F2} ({Category}) - {(IsAvailable ? "Available" : "Unavailable")}";
        }
    }
}
